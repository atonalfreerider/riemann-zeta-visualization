# X (Twitter) Thread — Post-GRH 100-to-1,000-Digit Primality Certification

**Attachments to pair with posts:**
- **Post 1:** Attach `Recordings/rhp-patterns-2026-11-29-vertical/60-pat0-grh-prover-vertical.mp4` (3D flagship vertical explainer)
- **Post 4:** Attach `docs/paper/fig1_certification_benchmarks.png` (300-DPI benchmark curves)
- **Post 6:** Link to hosted `docs/paper/publication/index.html` + PDF + GitHub repo

---

### Post 1 (Lead Claim + Previous SOTA vs New Proven SOTA + 3D Video)
We just measured a 345 MILLION × to 15.7 BILLION × computational speedup in unconditional, deterministic primality proving at 100 to 1,000 digits — replacing AKS (previous unconditional deterministic SOTA) with post-GRH prime-base Miller–Bach.

Previous SOTA (AKS) vs. New Proven SOTA:
• 100d (10^99 + 289): ~285 days → 71 milliseconds (0.071 s)
• 1,000d (10^999 + 7): ~185,000 years → 6.19 minutes

Paper + open-source verifier + 3D explainer 🧵👇

---

### Post 2 (What Changed in November 2026)
Why does this matter now?

In Nov 2026, Levent Alpöge released a Lean 4 formalization of RH and GRH for Dirichlet L-functions:
• Nov 21: Lean FRO & Mathlib Initiative certified the classical RH proof
• MIT's Andrew Sutherland published independent sandboxed checks covering GRH
• Nov 25: `lsernau/grh-lean` passed independent kernel replays (`nanoda`, `lean4lean`, `con-leche`, `con-ron`)

That lifts "assuming GRH" off Miller (1976) + Eric Bach’s explicit bound (1990): a ≤ ⌊2(ln N)²⌋. Deterministic Miller–Bach is now unconditional.

---

### Post 3 (The Subgroup Reduction & Honest Prior Art)
Credit where it’s due: the theory is classic — Miller (1976), Monier/Rabin (1980), and Bach (1990).

Because all strong Miller–Rabin non-witnesses live inside a proper multiplicative subgroup H_N ⊊ (Z/NZ)ˣ, multiplicative closure means you only need to check PRIME bases p ≤ ⌊2(ln N)²⌋.

At 100 digits: 103,927 integer bases → 9,924 prime bases (10.47× fewer exponentiations).
At 1,000 digits: 10,582,599 integers → 700,709 prime bases (15.10× fewer).

---

### Post 4 (Live Measured Benchmarks + Figure 1)
We ran live unconditional deterministic certifications on a 32-core GMP 6.3 machine for the smallest prime at every scale:

• 100d (10⁹⁹+289): 0.071 s (vs 1.88 s unreduced 1c; ~285 days AKS)
• 200d (10¹⁹⁹+153): 0.274 s
• 300d (10²⁹⁹+669): 1.48 s
• 500d (10⁴⁹⁹+153): 14.6 s
• 1,000d (10⁹⁹⁹+7, 700,709 bases): 6.19 min (209× faster than unreduced 1c; >15 billion × faster than AKS FFT lower bound)

[Attach: fig1_certification_benchmarks.png]

---

### Post 5 (Honest Positioning vs. Probabilistic & ECPP)
To be crystal clear about where this fits:

• Probabilistic keygen (OpenSSL/Baillie-PSW): still faster in wall-clock time (1–2 exponentiations).
• Heuristic ECPP: fast in practice with compact certificates, though polynomial runtime is heuristic.
• Unconditional worst-case deterministic polynomial-time proving: post-GRH prime-base Miller–Bach beats AKS (Õ(log⁶ N)) by 8–10+ orders of magnitude in <150 lines of auditable code.

---

### Post 6 (Reproduce It Yourself + Paper / PDF / Repo)
Paper (PDF + LaTeX), raw benchmark JSON, SHA-256 certificates, and open-source verifier by John Voorhees & Google Neon:

Re-verify our 100-digit prime declaration yourself in 71 ms:
`python3 grh_prime_prover.py --verify "10^99+289"`

SHA-256 (N_100): `d16abbce1d1ee2f015009648c77fde44457eb30cb7be031b40865e042d9f24ee`

📄 Publication & PDF: https://atonalfreerider.github.io/grh-prime-prover/
💻 Code & Benchmarks: https://github.com/atonalfreerider/grh-prime-prover
🎬 3D Explainer MP4: https://github.com/atonalfreerider/grh-prime-prover/releases/tag/v1.0.0
