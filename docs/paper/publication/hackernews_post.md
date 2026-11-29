# Hacker News Submission Package (`Show HN`)

## Title Options (Pick One — All Under 80 Chars, Non-Hype, HN-Native)

1. **(Recommended)** `Show HN: 345M×–15.7B× speedup in deterministic primality proving post-GRH` *(73 chars)*
2. `Show HN: Unconditional 100d (71ms) to 1,000d (6m) prime prover post-GRH` *(71 chars)*
3. `Show HN: Replacing AKS with unconditional deterministic Miller-Bach post-GRH` *(76 chars)*

**Submission URL:** `https://atonalfreerider.github.io/grh-prime-prover/`  
**Direct PDF URL:** `https://atonalfreerider.github.io/grh-prime-prover/unconditional_grh_primality_100_to_1000_digits.pdf`  
**GitHub Repo:** `https://github.com/atonalfreerider/grh-prime-prover`  
**3D Explainer Video (v1.0.0):** `https://github.com/atonalfreerider/grh-prime-prover/releases/download/v1.0.0/60-pat0-grh-prover-vertical.mp4`

---

## Author First Comment (Post Immediately After Submitting)

Hi HN — John Voorhees here (co-authored with Google Neon).

In November 2026, Levent Alpöge released a Lean 4 formalization of the Riemann Hypothesis (RH) and the Generalized Riemann Hypothesis (GRH) for Dirichlet L-functions: the Lean FRO and Mathlib Initiative certified the classical RH statement and proof on Nov 21, MIT mathematician Andrew Sutherland published independent sandboxed rebuilds and verification logs covering GRH for Dirichlet L-functions, and Luke Sernau et al.'s compressed `lsernau/grh-lean` release (Nov 25) passed independent kernel replays (`nanoda`, `lean4lean`, `con-leche`, `con-ron`). One of the cleanest immediate consequences in computational number theory is that **Miller (1976) + Eric Bach’s explicit bound (1990)** is now an **unconditional, deterministic, polynomial-time primality prover**.

We wanted to test what unconditional deterministic Miller–Bach actually looks like in practice today on commodity hardware, from **100 to 1,000 decimal digits**, and publish a clean, reproducible certification report + open-source verifier (`grh_prime_prover.py`).

### Prior Art (Explicitly Crediting the Theory)
None of the underlying theorems are new—we want to be 100% transparent about that:
- **Miller (1976)**: deterministic polynomial-time primality test under GRH.
- **Monier (1980) / Rabin (1980)**: all strong Miller–Rabin non-witnesses $S(N)$ lie inside a proper multiplicative subgroup $H_N \subsetneq (\mathbb{Z}/N\mathbb{Z})^\times$.
- **Bach (1990, Theorem 4)**: explicit bound $B(N) = \lfloor 2(\ln N)^2 \rfloor$ under GRH, plus the classical subgroup-closure corollary that checking *prime bases* $p \le B(N)$ suffices (saving $\Theta(\log\log N)$ exponentiations: `10.47x` at 100 digits, `15.10x` at 1,000 digits).
- **Alpöge (Nov 2026)**: Lean 4 formalization of RH and GRH for Dirichlet L-functions; **Lean FRO & Mathlib Initiative (Nov 21, 2026)**: certification of the classical RH proof; **Andrew Sutherland (MIT)**: independent verification logs covering GRH; **Sernau et al. (Nov 25, 2026)**: compressed `lsernau/grh-lean` replays across independent kernels.

Our contribution is the **first post-GRH open-source operational certification tool, live 100–1,000-digit empirical benchmark, and explicit reproducible certificates** for the smallest 100-, 200-, 300-, 500-, and 1,000-digit primes.

### Live Measured Results (32-Core x86_64, GMP 6.3.0 / `gmpy2`)

- **100 digits (`10^99 + 289`, 329 bits):** `9,924` prime bases ($B = 103{,}928$) — **`0.071 s`** (`71.4 ms`) on 32 cores (`0.180 s` single-core; `1.882 s` unreduced all-integer 1-core; AKS FFT 1-core lower bound `~285.5 days`)
- **200 digits (`10^199 + 153`, 662 bits):** `35,384` prime bases — **`0.274 s`**
- **300 digits (`10^299 + 669`, 994 bits):** `74,765` prime bases — **`1.478 s`**
- **500 digits (`10^499 + 153`, 1,658 bits):** `192,588` prime bases — **`14.64 s`**
- **1,000 digits (`10^999 + 7`, 3,319 bits):** `700,709` prime bases ($B = 10{,}582{,}600$) — **`371.1 s` (`6.19 min`)** (`209.3x` faster than unreduced 1-core Bach; `>1.57×10^10x` faster than AKS FFT lower bound)

### Honest Positioning vs. ECPP and Baillie–PSW
- For **probabilistic key generation** (OpenSSL/RSA), interval wheel sieving + Baillie–PSW is still much faster (1–2 exponentiations instead of $\pi(2(\ln N)^2)$).
- For **compact heuristic certificates**, ECPP (Atkin–Morain) is also very fast in practice, though its polynomial runtime relies on heuristic smoothness assumptions.
- Where post-GRH prime-base Miller–Bach shines is **unconditional, worst-case deterministic polynomial-time certification** ($\tilde{O}((\log N)^4/\log\log N)$) in <150 lines of auditable code—replacing AKS ($\tilde{O}((\log N)^6)$) by 8–10+ orders of magnitude.

### Reproduce in One Command
```bash
git clone https://github.com/atonalfreerider/grh-prime-prover
cd grh-prime-prover
python3 grh_prime_prover.py --verify "10^99+289"   # ~71 ms on 32 cores
python3 grh_prime_prover.py --verify "10^999+7"    # ~6.2 min on 32 cores
```

Publication page: https://atonalfreerider.github.io/grh-prime-prover/  
PDF: https://atonalfreerider.github.io/grh-prime-prover/unconditional_grh_primality_100_to_1000_digits.pdf  
Repo & benchmarks: https://github.com/atonalfreerider/grh-prime-prover  
3D explainer video: https://github.com/atonalfreerider/grh-prime-prover/releases/download/v1.0.0/60-pat0-grh-prover-vertical.mp4

Happy to answer questions about the subgroup proof, GMP scaling, or benchmark methodology!
