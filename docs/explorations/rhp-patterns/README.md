# Patterns, Anti-Patterns, and Double-Elimination in the Consolidated GRH Proof

Exploration of whether the machinery of `/home/john/Desktop/riemann-hypothesis` (`GRH_Proof_EN.md`) reveals novel patterns, anti-patterns, pattern-elimination, or double-elimination mechanisms for producing or predicting primes across the **Sacks Spiral**, **E8 Geometry**, and the **Zeta Curve**.

> **Mathematical boundary (honesty first):** Neither RH nor the consolidated proof yields a deterministic shortcut formula that generates the $n$-th prime faster than sieving or predicts individual prime gaps. What the proof establishes is the global square-root error bound $R_{q_0}(y) \le y^{-1/2+\varepsilon}$ (no conspiratorial prime bias). However, the *internal elimination machinery* of the proof reveals **five concrete, geometrically striking pattern-elimination, double-elimination, and anti-pattern mechanisms** that cleanly separate primes, prime powers, and quadratic-splitting families.

## Reproducing All Graphs & Animations

```bash
Tools/.venv/bin/python Tools/explore_rhp_patterns.py
```

Uses the repository's real zero datasets (`Assets/Resources/zetazeros.txt` and `Assets/Resources/lzeros163.txt`) and exact arithmetic — zero primality tables are used in the zero-wave reconstructions.

## Generated Artifacts

### Graphs (PNG)
1. **`01_sacks_double_elimination.png`** — **Double-Elimination on the Sacks Spiral ($\Lambda_K(n) = \Lambda(n)(1 - \chi_K(n))$)**
   - Computed from 1,039 real $\zeta$-zeros and 2,340 real $L(s, \chi_{-163})$-zeros ($T \le 1400$, pole-corrected Gaussian explicit formula).
   - **Elimination #1 (Euler norm-curve anti-pattern):** Every prime on Euler's prime-rich parabola $k^2 + k + 41$ is a norm in $\mathcal{O}_{\mathbb{Q}(\sqrt{-163})}$, so $\chi_{-163}(p) = +1 \implies 1 - \chi_{-163}(p) = 0$. Subtracting $W_{L_{-163}}$ from $W_\zeta$ erases the entire Euler curve off the Sacks spiral.
   - **Elimination #2 (Prime-square ray anti-pattern):** Because $\chi_K(p^{2m}) = (\pm 1)^{2m} = +1$ for *every* prime $p \neq d$ (split or inert), $1 - \chi_K(p^{2m}) = 0$. Every prime square on the $+x$ ray ($4, 9, 25, 49, 121, 169, \dots$) flatlines to `0.000` while inert primes double to `1.000`.
   - **Pathway (Multi-Twist Square-Free Prime Detector):** Averaging $(1 - \chi_{d_j}(n))$ over 8 proof-admissible primes $d_j \equiv 7 \pmod 8$ (`7, 23, 31, 47, 71, 79, 103, 127`) keeps **100% of prime squares $p^2$ identically at `0.000`** while **99.6% of all primes survive**.

2. **`02_zero_wave_surgical_spectrum.png`** — **Exact Zero-Wave Spectral Verification**
   - Quantitative side-by-side spectrum of $W_\zeta(n)$, $W_{L(\chi_{-163})}(n)$, and $W_\zeta - W_L$ across $2 \le n \le 180$ showing exact cancellation on split primes ($41, 43, 47, 53, 61, 71, 83, 97, 113, 131, 151, 173$) and prime squares ($4, 9, 25, 49, 121, 169$) with pure $2\times$ survival on inert primes.

3. **`03_e8_bias_and_divisor_floor.png`** — **E8 Bias Inversion & Orthogonal Theta-Shell Prime Floor**
   - **Chebyshev bias inversion (§3.1):** In classic E8 8-hour races $\pi(x; 30, a)$, hours `1` and `19` lag permanently ($\approx -0.44\sqrt{x}/\log x$) due to prime squares $p^2 \equiv 1, 19 \pmod{30}$. Under the proof's square-eliminated weight $\psi_K(x; 30, a)$ with proof-admissible $d = 359 \equiv 119 \pmod{240}$ ($2, 3, 5$ all split in $\mathbb{Q}(\sqrt{-359})$), prime squares are zeroed identically, hour `19` escapes the lag (`+0.037` mean bias; for $d=163$ hour `1` surges to `+0.548`), and character-driven resonances dominate (`h=11` at `+1.041`, `h=17` at `+0.859`, `h=1` at `-0.890`).
   - **Orthogonal E8 floor on the Sacks spiral:** E8's theta-shell excess $\Delta_{E_8}(n) = (\sigma_3(n) - 1 - n^3)/n^3$ places every prime at exact floor `0` (multiplicative elimination), while $(1 - \chi_{-163}(n))$ orthogonally slices those floor-0 primes into inert vs. split families.

4. **`04_behrend_antipattern_e8_clock.png`** — **The Proof's Anti-Pattern on E8's Lifted 64-Hour Clock $(\mathbb{Z}/240\mathbb{Z})^\times$**
   - Models the proof's Behrend 3-AP-free embedding subset $\Phi_b$ (Thm 3.1, Prop 5.1–5.2, Thm 7.5) under inert adjoint Frobenius shifts $\tau \mapsto (-p)\tau \pmod{240}$.
   - A structured E8 subset ($|S|=24$, hours `{7, 13, 19}`) suffers **104 red 3-step Frobenius collisions** across the first 20 primes (peaking at `p=11` with 16 and `p=29, 59` with 24 each).
   - A Behrend anti-pattern $\Phi_b$ ($|\Phi_b|=16$) achieves **0 three-step collisions across all 20 primes** while preserving clean outward escape jumps (valuation surplus $S_p \propto 1/p$).

5. **`05_zeta_curve_double_elimination.png`** — **Double-Elimination on the Zeta Curve & Two-Scale Bandpass Kernel**
   - **First elimination (E8):** $\zeta_{30}(\tfrac{1}{2}+it) = (1-2^{-s})(1-3^{-s})(1-5^{-s})\zeta(s)$ deletes 73.3% of all integers (keeping only E8's 8 gold hours) while preserving every nontrivial zero identically at the origin and collapsing the $t=14.1347$ partial-sum spiral into a tight 30-periodic knot.
   - **Second elimination (Proof's quotient):** $Q_{163}(\tfrac{1}{2}+it) = \zeta(\tfrac{1}{2}+it) / L(\tfrac{1}{2}+it, \chi_{-163})$ cancels 100% of split primes identically in its Euler product, visualizing Lemma 2.2(1)'s alternating zero-vs-pole separation along $\operatorname{Re} s = 1/2$.
   - **Two-scale bandpass (Prop 4.1(2)):** $w_{x,x_1}(n) = (\tfrac{1}{n} - \tfrac{1}{x})_+ - (\tfrac{1}{n} - \tfrac{1}{x_1})_+$ double-eliminates both the $1/n$ singularity on $[1, x]$ (flattening it to a constant mesa) and the additive constant $c_{q_0}$.

### Animations (30 fps H.264 MP4)
1. **`anim1_sacks_double_elimination.mp4`** (12.0s, 960×960) — Builds the plain $\zeta(s)$ zero-wave on the Sacks spiral, smoothly subtracts $L(s, \chi_{-163})$ to dissolve both Euler's curve and the prime-square ray $p^2$, then blends into the 8-twist square-free prime detector where 99.6% of primes return while $p^2$ stays identically zero.
2. **`anim2_behrend_frobenius_clock.mp4`** (9.6s, 1280×720) — Steps prime-by-prime through the adjoint Frobenius shift $\tau \mapsto (-p)\tau$ on E8's lifted 64-hour clock $(\mathbb{Z}/240\mathbb{Z})^\times$, contrasting red 3-step collision cascades in the structured subset against 0-collision clean escape jumps in the Behrend anti-pattern $\Phi_b$.
3. **`anim3_zeta_curve_elimination.mp4`** (11.0s, 1280×720) — Synchronized unfolding along $\operatorname{Re} s = 1/2$ ($t \in [0.5, 42]$) of $\zeta(\tfrac{1}{2}+it)$ vs E8-gold $\zeta_{30}(\tfrac{1}{2}+it)$ on the left and the split-prime-eliminated quotient $\log_{10}|\zeta/L(\chi_{-163})|$ on the right.

---

## 5-Part Narrated Vertical Short Series (`1080×1920`, 30 fps)

Built from first principles with dynamic camera zoom-in/zoom-out onto concrete numbers, live algebraic transformation callouts, word-synced golden highlight captions, single-take chained `JohnV4` narration (`eleven_multilingual_v2`, fixed seed `20261129`, `previous_request_ids` chaining, EBU R128 loudness-normalized within `±0.07 dB` around `-16.95 LUFS`), and verified with **TypeSafe.ai Jev** (framing check, claim-vs-evidence check, and 27/27 keyframe visual check with 0 flags).

### Finished Vertical Shorts (`Recordings/rhp-patterns-2026-11-29-vertical/`)
1. **`61-pat1-vertical.mp4`** (`84.1s`, `-17.03 LUFS`) — *First Principles: Primes on the Sacks Spiral & Elimination Patterns* (number line `1..30` $\to$ Sacks spiral $\to$ zoom onto squares `1, 4, 9, 16, 25, 36, 49` $\to$ mod 2, 3, 5 elimination into E8's 8 gold hours $\to$ zoom onto Euler's curve `41, 43, 47, 53, 61, 71` $\to$ E8 theta-shell divisor floor).
2. **`62-pat2-vertical.mp4`** (`116.7s`, `-16.94 LUFS`) — *Double-Elimination: Erasing Euler's Curve & Prime Squares with Zero-Waves* (983 computed $\zeta$-zeros $\to$ subtract 2,117 $L(s,\chi_{-163})$-zeros $\to$ deep zoom onto `37, 41, 43, 49` live subtraction $\to$ full double-elimination $\to$ 8-twist square-free prime detector).
3. **`63-pat3-vertical.mp4`** (`108.3s`, `-16.90 LUFS`) — *Anti-Patterns on the E8 64-Hour Clock: Breaking Frobenius Collisions* (Chebyshev lag on E8 hours 1 & 19 $\to$ square-eliminated escape for $d=359$ $\to$ lifted 64-hour clock $(\mathbb{Z}/240\mathbb{Z})^\times$ $\to$ zoom onto `7 → 163 → 127` collision at `p=11` $\to$ 104 collisions vs 0 collisions in the Behrend anti-pattern $\Phi_b$).
4. **`64-pat4-vertical.mp4`** (`99.6s`, `-16.90 LUFS`) — *Double-Elimination on the Zeta Curve & Two-Scale Bandpass* (partial-sum arrow spiral at `t=14.13` $\to$ E8 Euler-factor knot $\to$ split-prime Euler-product cancellation on `41, 43, 47, 53` $\to$ critical-line $\zeta/L_{-163}$ troughs vs spikes $\to$ two-scale Cesàro flat mesa at `-0.021`).
5. **`65-pat5-vertical.mp4`** (`136.4s`, `-16.97 LUFS`) — *State-of-the-Art Sieves vs. Class Elimination at One Hundred Digits* (Segmented Eratosthenes & Atkin up to $10^{12}$ $\to$ the $10^{100}$ sieve wall needing $8.7\times 10^{47}$ primes $\to$ live 100×100 tile grid & funnel on `[10^100, 10^100 + 10,000)` dropping `10,000 → 5,000 → 2,668 → 817 → 606 → 28` exact 101-digit primes $\to$ zoom onto `10^100 + 267` [E8 h=7, SPLIT] and `10^100 + 2,809` [E8 h=29, INERT]).

### Reproduction Commands
```bash
# 1. Synthesize consistent single-take JohnV4 narration + word timings + STT check
ELEVENLABS_API_KEY="$(tr -d '\r\n' < ~/.secrets/api-keys/eleven-key.txt)" \
  Tools/.venv/bin/python Tools/generate_patterns_audio.py

# 2. Fast keyframe render + TypeSafe.ai Jev visual check (27 shots)
Tools/.venv/bin/python Tools/render_patterns_videos.py --shots-only

# 3. Render all 5 full 1080x1920 30fps muxed vertical shorts in parallel
for ep in pat1 pat2 pat3 pat4 pat5; do
  Tools/.venv/bin/python Tools/render_patterns_videos.py --only "$ep" &
done; wait
```
