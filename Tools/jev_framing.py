#!/usr/bin/env python3
"""How each narrated line treats a claimed proof, judged by TypeSafe's System One model Jev (https://docs.typesafe.ai):
a first pass over a whole series before a person reads it, in the confidence page's three-tier pattern.

For every line of the chosen chapters Jev answers two narrow questions over the same state (the line, the line before it,
and a one-sentence description of the series), asked together:
* stance       (Choice)  does the line state that the proof is established, present it as a claim, state what would
                         follow if the hypothesis holds, or not speak about the proof at all?
* attributes   (Noul)    does the line attribute a specific statement, method or number to the note or its author?
Code keeps the policy: a line is flagged when "established" is more than 0.2 likely (a status the series must never give
an unverified proof), and every line that attributes something to the note is listed, so a person can check each of
those against the note itself (Tools/jev_claims.py does that against the note's text).

Run from the repository root, with the key in the environment (never on the command line):
    TYPESAFE_API_KEY=… python3 Tools/jev_framing.py grh            (a chapter id prefix of experiments.json)
"""
import json, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from jev_check import ask

SERIES = ("Short narrated videos about a proof of the Riemann Hypothesis and the Generalized Riemann Hypothesis that its "
          "author announced in a four-page note with a Lean formalization, and that nobody outside his circle had checked "
          "when the videos were made. Most lines explain established mathematics.")
STANCE = {
    "established": "The line states or implies that the Riemann Hypothesis (or the generalized one) has been proved, "
                   "verified or confirmed, or speaks of the claimed proof as settled fact",
    "claim": "The line speaks of the proof as a claim, a belief, an announcement, or as what the note says or does, "
             "without saying it is correct",
    "conditional": "The line says what would follow if the hypothesis is true or if the proof holds",
    "not_about_it": "The line explains mathematics or history and does not speak about the claimed proof's status at all",
}
FLAG_ESTABLISHED = 0.2


def main():
    prefix = sys.argv[1] if len(sys.argv) > 1 else "grh"
    script = json.load(open(os.path.join("Assets", "Resources", "Narration", "experiments.json"), encoding="utf-8"))
    rows, flagged = [], 0
    for ch in script["chapters"]:
        if not ch["id"].startswith(prefix):
            continue
        prev = ""
        for ln in ch["lines"]:
            text = ln.get("caption", ln["text"])
            state = {"series": SERIES, "previous_line": prev, "line": text}
            questions = {
                "stance": {"type": "choice", "instructions": "How does `line` treat the claimed proof described in `series`? "
                                                             "Read `previous_line` only for context.", "criteria": STANCE},
                "attributes": {"type": "noul", "instructions": "Does `line` attribute a specific statement, method, number or "
                                                               "choice to the note or to its author?"},
            }
            res = ask(state, questions)
            st, at = res["answers"]["stance"], res["answers"]["attributes"]
            p_est = st["probabilities"].get("established", 0.0)
            flag = p_est > FLAG_ESTABLISHED
            flagged += flag
            rows.append({"id": ln["id"], "stance": st["choice"], "confidence": round(st["confidence"], 2),
                         "p_established": round(p_est, 3), "attributes": round(at["noul"], 2), "flag": flag})
            print(f"{'FLAG  ' if flag else 'ok    '}{ln['id']:8} {st['choice']:13} {st['confidence']:.2f}  "
                  f"established {p_est:.3f}  attributes {at['noul']:.2f}   {text[:70]}", flush=True)
            prev = text
    print(f"{len(rows)} lines, {flagged} flagged; lines attributing something to the note: "
          f"{', '.join(r['id'] for r in rows if r['attributes'] > .5) or 'none'}")
    json.dump(rows, open(os.environ.get("JEV_REPORT", os.devnull), "w"), indent=1)


if __name__ == "__main__":
    main()
