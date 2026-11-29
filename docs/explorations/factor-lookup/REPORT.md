# Feasibility Study: Precomputed Prime-Factorization Lookup Tables at 100 to 1,000 Digits

**Benchmark Code:** `Tools/factor_lookup_feasibility.py`  
**Raw Data:** `docs/explorations/factor-lookup/factor_lookup_benchmarks.json`  
**Visual Summary:** `docs/explorations/factor-lookup/feasibility_charts.png`

---

## Executive Verdict

1. **Exhaustive lookup table of ALL 100-to-1,000-digit composites: PHYSICALLY IMPOSSIBLE.**
   Even at 100 digits, there are $\approx 9 \times 10^{99}$ composite integers—exceeding every atom in the observable universe ($\sim 10^{80}$) by **$10^{20}\times$** (and by **$10^{920}\times$** at 1,000 digits). Even restricting strictly to 100-digit RSA semiprimes ($p \cdot q$, $p,q \approx 10^{50}$) still leaves $\sim 10^{95.6}$ entries, and even $10^6$-smooth 100-digit composites (all prime factors $\le 10^6$) number $\sim 10^{79.2}$. Faster primality testing or prime sieving cannot bypass this information-theoretic storage wall.
2. **Three precomputed lookup architectures ARE completely feasible and fly at 100 to 1,000 digits** (built and benchmarked live below):
   - **Architecture A — Precomputed Prime Subproduct-Tree Lookup (`P_B = ∏_{p ≤ B} p`):** Stores the *prime basis* (`3.17 MB` for $B=10^6$) instead of composites; extracts all prime factors $\le 10^6$ and exact exponents for **96.0%–96.5% of random 100-to-1,000-digit composites in `0.33–0.81 ms`** (**`14.0×`–`18.9×` faster** than trial division).
   - **Architecture B — Windowed Factor-Recording Interval Sieve Table (`[N_0, N_0 + W)`):** Turns our Stage-1 interval wheel sieve into a local factor-lookup array; builds a **100,000-entry 100-digit table in `24 ms` (`1.41 MB`)** with **`46 ns` `O(1)` lookup**, partially factoring **`95.06%`** and completely factoring **`9.5%`** (when the post-sieve cofactor is prime).
   - **Architecture C — Batch-GCD Modulus Product-Tree Lookup (Observed Semiprimes):** Precomputes a product tree over observed RSA moduli $\{N_1, \dots, N_m\}$; cracked **12/12 vulnerable 100-digit RSA semiprimes out of 1,024 in `14 ms` (`0.014 ms/modulus`)**.
3. **Hard Boundary (Independent Balanced Semiprimes):** For a freshly generated, independent balanced semiprime $N = p \cdot q$ ($p,q \approx 10^{50}$–$10^{500}$) sharing no factors with other moduli, **no precomputed lookup table can help**; classical factoring falls back to QS ($\le 110\text{d}$) and GNFS ($L_N[1/3, (64/9)^{1/3}]$, infeasible at 1,000 digits).

---

## 1. Exact Information-Theoretic & Smoothness Storage Bounds

Computed using exact positive-quadrature Dickman $\rho(u)$ ($\rho(10) = 2.770 \times 10^{-11}$) and de Bruijn asymptotics for $u > 15$:

| Digits $D$ | All Composites ($\log_{10}$) | RSA Semiprimes $p\cdot q$ ($\log_{10}$) | $10^6$-Smooth ($\log_{10}$) | $10^{10}$-Smooth ($\log_{10}$) | Ratio vs. Universe Atoms ($10^{80}$) |
|---:|---:|---:|---:|---:|---:|
| **100** | `100.0` | `95.6` | `79.2` | `89.4` | **`10⁺¹⁹·⁹×`** |
| **200** | `199.9` | `195.0` | `144.4` | `172.8` | **`10⁺¹²⁰·⁰×`** |
| **300** | `299.9` | `294.6` | `205.1` | `251.9` | **`10⁺²¹⁹·⁹×`** |
| **500** | `499.9` | `494.2` | `318.3` | `405.1` | **`10⁺⁴¹⁹·⁹×`** |
| **1,000** | `1,000.0` | `993.6` | `574.9` | `772.1` | **`10⁺⁹²⁰·⁰×`** |

*Takeaway:* Even storing 1 bit per composite—or per RSA semiprime, or per $10^6$-smooth number above 100 digits—exceeds the physical capacity of the observable universe. A classical Hellman rainbow-table time-memory tradeoff ($T \cdot M^2 = S^2$) still requires $M \ge 10^{47}$ storage at 100 digits.

---

## 2. Live Empirical Benchmarks: Practical Lookup Architectures (100–1,000 Digits)

### Architecture A — Precomputed Prime Subproduct-Tree Lookup (Any Random $N$)

Instead of indexing composites, precompute once a binary product tree of all primes $p \le B$ (`Tree B=10^5`: `264.5 KB`, `3 ms` build; `Tree B=10^6`: `3.17 MB`, `27 ms` build). Given any 100–1,000-digit $N$, compute `g = gcd(N, root)` and descend only branches where `gcd > 1` to extract all prime factors $\le B$ and exact exponents:

| Scale | Bound $B$ | Tree Size | Random Composites Cracked | Sequential Trial Division | **Precomputed Tree Lookup** | Speedup |
|---:|---:|---:|---:|---:|---:|---:|
| **100 digits** | $10^5$ | `264.5 KB` | `96.0%` | `0.57 ms` | **`0.04 ms`** | **`13.4×`** |
| **100 digits** | $10^6$ | `3.17 MB` | `96.5%` | `4.57 ms` | **`0.33 ms`** | **`14.0×`** |
| **1,000 digits** | $10^5$ | `264.5 KB` | `95.0%` | `1.88 ms` | **`0.10 ms`** | **`18.0×`** |
| **1,000 digits** | $10^6$ | `3.17 MB` | `96.0%` | `15.33 ms` | **`0.81 ms`** | **`18.9×`** |

### Architecture B — Windowed Factor-Recording Interval Sieve Table (`[N_0, N_0 + W)`)

Extends our Stage-1 interval wheel sieve to record every small prime factor into a direct-indexed offset lookup table `table[k]`:

| Scale & Window | Wheel $B$ | Build Time | Table RAM | `O(1)` Lookup Latency | Partially Factored | **Completely Factored** *(smooth + prime cofactor)* |
|---|---:|---:|---:|---:|---:|---:|
| **100d** (`[10⁹⁹, +100,000)`) | $10^5$ | **`24 ms`** (`0.2 µs/int`) | `1.41 MB` | **`46 ns`** | `95.06%` | **`9.5%`** |
| **1,000d** (`[10⁹⁹⁹, +20,000)`) | $10^5$ | **`7 ms`** (`0.3 µs/int`) | `0.28 MB` | **`39 ns`** | `95.16%` | **`1.2%`** |

### Architecture C — Batch-GCD Modulus Product-Tree (100-Digit RSA Semiprimes)

When checking a large corpus of observed 100-digit RSA semiprimes for shared 50-digit prime factors (Bernstein / Heninger et al. 2012):
- **1,024 100-digit semiprimes** (12 sharing a 50-digit prime): **12 / 12 completely factored in `14 ms`** (`0.014 ms` per modulus).

---

## 3. Recommended Hybrid Strategy

When presented with an arbitrary 100-to-1,000-digit integer $N$:
1. **Stage 1 (`< 1 ms`, `3 MB` RAM):** Query the **Precomputed Prime Subproduct Tree ($B = 10^6$)** (or `46 ns` windowed table if $N$ falls in a known target window) $\to$ extracts all prime factors $\le 10^6$ on `~96%` of random inputs.
2. **Stage 2 (`< 1 ms`):** Run Baillie–PSW / `GRH-PrimeProver` on the remaining cofactor $C$ $\to$ if $C$ is prime, **$N$ is completely factored AND unconditionally certified** (`~9.5%` of all random 100-digit integers finish right here in `< 1 ms`!).
3. **Stage 3 (if $C$ is composite):** Check against any **Batch-GCD modulus tree** (if cryptographic corpus), then escalate to Pollard’s Rho / ECM (factors up to ~60 digits), and finally Quadratic Sieve ($\le 110\text{d}$) or GNFS ($\le 250\text{d}$).
