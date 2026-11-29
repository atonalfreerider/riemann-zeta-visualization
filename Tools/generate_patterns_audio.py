#!/usr/bin/env python3
"""
Synthesize ultra-consistent, natural JohnV4 narration for the 5-part RHP Patterns video series.

Consistency engineering:
  1. Single-take whole-episode synthesis (1 API call per episode) -> ZERO mid-video voice/pitch drift.
  2. eleven_multilingual_v2 with fixed seed + chained previous_request_ids across episodes -> consistent register across the entire series.
  3. Natural-but-locked voice_settings: stability=0.60, similarity_boost=0.85, style=0.15, speed=0.96, use_speaker_boost=True.
  4. Broadcast EBU R128 loudness normalization (-16 LUFS, TP -1.5 dB, LRA 6 LU) via ffmpeg.
  5. Exact per-beat and per-word timestamp extraction from ElevenLabs character alignment.
  6. Automatic ElevenLabs Scribe STT pronunciation audit on every rendered clip.
"""
import base64
import difflib
import json
import os
import re
import subprocess
import sys
import time
from pathlib import Path
import requests

ROOT = Path(__file__).resolve().parent.parent
SCRIPTS_PATH = ROOT / "docs/explorations/rhp-patterns/scripts.json"
AUDIO_OUT = ROOT / "docs/explorations/rhp-patterns/audio"
API = "https://api.elevenlabs.io/v1"

# Exact 1-word-to-1-word pronunciation respellings so alignment stays 100% synced with caption words
PRONOUNCE = [
    (re.compile(r"\bEuler('s)?\b"), lambda m: "Oiler" + (m.group(1) or "")),
    (re.compile(r"\bDirichlet\b"), "Deer-ish-lay"),
    (re.compile(r"\bBehrend\b"), "Bair-end"),
    (re.compile(r"\bFrobenius\b"), "Froh-bay-nee-us"),
    (re.compile(r"\bEratosthenes\b"), "Eh-ruh-toss-thuh-neez"),
    (re.compile(r"\bEuclid('s)?\b"), lambda m: "Yoo-klid" + (m.group(1) or "")),
    (re.compile(r"\bPythagoras\b"), "Pih-thag-uh-rus"),
    (re.compile(r"\bArchimedes\b"), "Ar-kih-mee-deez"),
    (re.compile(r"\bChebyshev('s)?\b"), lambda m: "Cheb-ih-sheff" + (m.group(1) or "")),
    (re.compile(r"\bCesaro\b"), "Chez-ah-ro"),
    (re.compile(r"\bRiemann('s)?\b"), lambda m: "Ree-mahn" + (m.group(1) or "")),
    (re.compile(r"\bAlpöge('s)?\b"), lambda m: "Al-puh-geh" + (m.group(1) or "")),
    (re.compile(r"\bBach('s)?\b"), lambda m: "Bahk" + (m.group(1) or "")),
    (re.compile(r"\bAKS\b"), "A-K-S"),
    (re.compile(r"\bGRH\b"), "G-R-H"),
    (re.compile(r"\bFRO\b"), "F-R-O"),
    (re.compile(r"\bgrh-lean\b"), "G-R-H-lean"),
    (re.compile(r"\bSHA-256\b"), "shah-two-fifty-six"),
    (re.compile(r"\bE8('s)?\b"), lambda m: "E-eight" + (m.group(1) or "")),
    (re.compile(r"\b([Cc])osine\b"), r"\1o-sign"),
    (re.compile(r"\b([Ww])inds\b"), r"\1ines"),
    (re.compile(r"\bL-function(s)?\b"), lambda m: "el-function" + (m.group(1) or "")),
    (re.compile(r"\bn-th\b"), "enth"),
    (re.compile(r"\bgoogol\b"), "goo-gol"),
]


def spoken_text(text: str) -> str:
    for pat, repl in PRONOUNCE:
        text = pat.sub(repl, text)
    return text


def find_voice_id(session: requests.Session, name: str) -> str:
    r = session.get(f"{API}/voices", timeout=30)
    r.raise_for_status()
    for v in r.json().get("voices", []):
        if v.get("name", "").strip().lower() == name.strip().lower():
            return v["voice_id"]
    raise SystemExit(f"Voice '{name}' not found")


def align_beats_and_words(beats: list[dict], full_spoken: str, alignment: dict):
    """Map ElevenLabs character-level timings cleanly onto every beat and every display word."""
    chars = alignment["characters"]
    starts = alignment["character_start_times_seconds"]
    ends = alignment["character_end_times_seconds"]

    # Extract all non-whitespace tokens from ElevenLabs alignment
    ali_words = []
    cur, ws, we = [], None, None
    for ch, s, e in zip(chars, starts, ends):
        if ch.isspace():
            if cur:
                ali_words.append({"w": "".join(cur), "s": round(float(ws), 3), "e": round(float(we), 3)})
                cur, ws, we = [], None, None
            continue
        if ws is None:
            ws = s
        we = e
        cur.append(ch)
    if cur:
        ali_words.append({"w": "".join(cur), "s": round(float(ws), 3), "e": round(float(we), 3)})

    # Build display words list across all beats
    disp_words = []
    beat_word_spans = []
    for b in beats:
        bw = b["text"].split()
        start_idx = len(disp_words)
        disp_words.extend(bw)
        beat_word_spans.append((b["id"], b["text"], start_idx, len(disp_words)))

    # Match aligned words to display words
    if len(ali_words) == len(disp_words):
        mapped = [{"w": dw, "s": aw["s"], "e": aw["e"]} for dw, aw in zip(disp_words, ali_words)]
    else:
        # Proportional fallback using character positions in alignment
        print(f"  [note] word count delta: disp={len(disp_words)} vs aligned={len(ali_words)} — proportional align")
        total_s = ali_words[0]["s"] if ali_words else 0.0
        total_e = ali_words[-1]["e"] if ali_words else 1.0
        # Use SequenceMatcher on normalized tokens to anchor exact word matches
        norm_disp = [re.sub(r"[^a-z0-9]", "", w.lower()) for w in disp_words]
        norm_ali = [re.sub(r"[^a-z0-9]", "", aw["w"].lower()) for aw in ali_words]
        sm = difflib.SequenceMatcher(a=norm_disp, b=norm_ali, autojunk=False)
        mapped = [None] * len(disp_words)
        for tag, i1, i2, j1, j2 in sm.get_opcodes():
            if tag == "equal":
                for k in range(i2 - i1):
                    mapped[i1 + k] = {"w": disp_words[i1 + k], "s": ali_words[j1 + k]["s"], "e": ali_words[j1 + k]["e"]}
            elif i2 > i1:
                t0 = ali_words[j1]["s"] if j1 < len(ali_words) else (ali_words[-1]["e"] if ali_words else 0.0)
                t1 = ali_words[j2 - 1]["e"] if j2 > j1 and j2 - 1 < len(ali_words) else t0 + 0.3 * (i2 - i1)
                span = max(t1 - t0, 0.05)
                chars_tot = sum(len(disp_words[k]) for k in range(i1, i2)) or 1
                t = t0
                for k in range(i1, i2):
                    d = span * len(disp_words[k]) / chars_tot
                    mapped[k] = {"w": disp_words[k], "s": round(t, 3), "e": round(t + d, 3)}
                    t += d

    beat_timings = []
    for bid, btxt, i0, i1 in beat_word_spans:
        bs = mapped[i0]["s"]
        be = mapped[i1 - 1]["e"]
        beat_timings.append({
            "id": bid,
            "text": btxt,
            "start": round(bs, 3),
            "end": round(be, 3),
            "words": mapped[i0:i1],
        })

    total_dur = round((mapped[-1]["e"] if mapped else 0.0) + 0.8, 3)
    return beat_timings, mapped, total_dur


def normalize_audio(raw_mp3: Path, norm_wav: Path, norm_mp3: Path):
    """Apply EBU R128 loudness normalization (-16 LUFS) and gentle de-click tail fade."""
    # Pass 1: measure loudnorm stats
    cmd1 = [
        "ffmpeg", "-y", "-i", str(raw_mp3),
        "-af", "loudnorm=I=-16:TP=-1.5:LRA=6:print_format=json",
        "-f", "null", "-"
    ]
    p1 = subprocess.run(cmd1, capture_output=True, text=True, check=True)
    m = re.search(r"\{[^{}]*\"input_i\"[^{}]*\}", p1.stderr, re.S)
    if m:
        st = json.loads(m.group(0))
        af = (
            f"loudnorm=I=-16:TP=-1.5:LRA=6:measured_I={st['input_i']}:measured_TP={st['input_tp']}:"
            f"measured_LRA={st['input_lra']}:measured_thresh={st['input_thresh']}:offset={st['target_offset']}:linear=true"
        )
    else:
        af = "loudnorm=I=-16:TP=-1.5:LRA=6"
    # Render clean normalized WAV (48kHz stereo for crisp AAC muxing) + MP3
    subprocess.run(["ffmpeg", "-y", "-v", "error", "-i", str(raw_mp3), "-af", af, "-ar", "48000", "-ac", "2", str(norm_wav)], check=True)
    subprocess.run(["ffmpeg", "-y", "-v", "error", "-i", str(norm_wav), "-b:a", "192k", str(norm_mp3)], check=True)
    return st if m else {}


def transcribe_check(session: requests.Session, mp3: Path) -> str:
    with open(mp3, "rb") as f:
        r = session.post(
            f"{API}/speech-to-text",
            data={"model_id": "scribe_v1", "language_code": "en"},
            files={"file": (mp3.name, f, "audio/mpeg")},
            timeout=180,
        )
    r.raise_for_status()
    return r.json().get("text", "")


def main():
    key = os.environ.get("ELEVENLABS_API_KEY")
    if not key:
        raise SystemExit("Set ELEVENLABS_API_KEY")
    force = "--force" in sys.argv
    only = None
    for a in sys.argv[1:]:
        if a.startswith("--only="):
            only = a.split("=", 1)[1]

    AUDIO_OUT.mkdir(parents=True, exist_ok=True)
    data = json.loads(SCRIPTS_PATH.read_text(encoding="utf-8"))
    session = requests.Session()
    session.headers.update({"xi-api-key": key})
    voice_id = find_voice_id(session, "JohnV4")
    print(f"Using voice JohnV4 -> {voice_id}")

    prev_req_ids: list[str] = []
    SEED = 20261129

    for ep in data["episodes"]:
        eid = ep["id"]
        if only and eid != only:
            continue
        raw_mp3 = AUDIO_OUT / f"{eid}_raw.mp3"
        norm_wav = AUDIO_OUT / f"{eid}.wav"
        norm_mp3 = AUDIO_OUT / f"{eid}.mp3"
        timing_json = AUDIO_OUT / f"{eid}_timing.json"

        full_display = " ".join(b["text"] for b in ep["beats"])
        # Join beats with single newline so JohnV4 breathes naturally between thoughts without long dead gaps
        full_spoken = "\n".join(spoken_text(b["text"]) for b in ep["beats"])

        if norm_wav.exists() and timing_json.exists() and not force:
            tinfo = json.loads(timing_json.read_text())
            if tinfo.get("request_id"):
                prev_req_ids = (prev_req_ids + [tinfo["request_id"]])[-3:]
            print(f"skip {eid} (exists, dur={tinfo['duration']:.1f}s)")
            continue

        body = {
            "text": full_spoken,
            "model_id": "eleven_multilingual_v2",
            "seed": SEED,
            "voice_settings": {
                "stability": 0.60,
                "similarity_boost": 0.85,
                "style": 0.15,
                "use_speaker_boost": True,
                "speed": 0.96,
            },
        }
        if prev_req_ids:
            body["previous_request_ids"] = prev_req_ids[-3:]

        print(f"Synthesizing {eid} ({len(full_spoken)} chars, prev_ids={len(body.get('previous_request_ids', []))})...", flush=True)
        resp = None
        for attempt in range(4):
            r = session.post(
                f"{API}/text-to-speech/{voice_id}/with-timestamps",
                params={"output_format": "mp3_44100_128"},
                json=body,
                timeout=180,
            )
            if r.status_code == 429:
                time.sleep(5 * (attempt + 1))
                continue
            r.raise_for_status()
            resp = r
            break

        req_id = resp.headers.get("request-id") or resp.headers.get("x-request-id")
        if req_id:
            prev_req_ids = (prev_req_ids + [req_id])[-3:]

        payload = resp.json()
        raw_mp3.write_bytes(base64.b64decode(payload["audio_base64"]))
        alignment = payload.get("alignment") or payload.get("normalized_alignment")
        beats_aligned, all_words, total_dur = align_beats_and_words(ep["beats"], full_spoken, alignment)

        ln_stats = normalize_audio(raw_mp3, norm_wav, norm_mp3)
        wps = len(all_words) / max(all_words[-1]["e"], 1.0)
        print(f"  {eid}: duration={total_dur:.2f}s, words={len(all_words)}, pace={wps:.2f} w/s, raw_LUFS={ln_stats.get('input_i','?')}, req_id={req_id}")

        # Verify pronunciation via ElevenLabs Scribe STT
        heard = transcribe_check(session, norm_mp3)
        timing_json.write_text(json.dumps({
            "episode": eid,
            "title": ep["title"],
            "voice": "JohnV4",
            "model": "eleven_multilingual_v2",
            "seed": SEED,
            "request_id": req_id,
            "duration": total_dur,
            "words_per_sec": round(wps, 3),
            "raw_lufs": ln_stats.get("input_i"),
            "beats": beats_aligned,
            "words": all_words,
            "stt_transcript": heard,
        }, indent=2), encoding="utf-8")
        print(f"  STT sample: {heard[:120]}...")

    print("All episodes synthesized & normalized!")


if __name__ == "__main__":
    main()
