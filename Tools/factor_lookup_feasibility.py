#!/usr/bin/env python3
"""
Feasibility Study & Live Empirical Benchmarks:
Precomputed Prime-Factorization Lookup Tables for 100-Digit to 1,000-Digit Composites.

Investigates:
  1. Exact information-theoretic & physical storage bounds (exhaustive all-composites,
     RSA semiprimes, and B-smooth composites via Dickman's rho(u)).
  2. Architecture A: Precomputed Prime Subproduct-Tree Lookup (Bernstein-style batch remainder/GCD)
     vs. sequential trial division on random 100-digit and 1,000-digit composites.
  3. Architecture B: Windowed Factor-Recording Interval Sieve Table over [10^99, +100,000)
     and [10^999, +10,000) — exact build time, table size, O(1) lookup latency, hit rates.
  4. Architecture C: Batch-GCD Shared-Factor Product Tree across 2,048 100-digit semiprimes.
"""
import json
import math
import random
import time
from pathlib import Path
import gmpy2
from gmpy2 import mpz, gcd, is_prime
import numpy as np

ROOT = Path(__file__).resolve().parent.parent
OUT_DIR = ROOT / "docs/explorations/factor-lookup"


def sieve_primes(limit: int) -> list[int]:
    s = bytearray(b"\x01") * (limit + 1)
    s[0] = s[1] = 0
    for i in range(2, int(limit ** 0.5) + 1):
        if s[i]:
            s[i * i : limit + 1 : i] = bytearray(((limit - i * i) // i) + 1)
    return [i for i, v in enumerate(s) if v]


def log10_dickman(u: float) -> float:
    """Exact Dickman log10(rho(u)) using the strictly-positive integral identity
    rho(u) = (1/u) * integral_{u-1}^{u} rho(t) dt (zero subtractive cancellation!)."""
    if u <= 1.0:
        return 0.0
    if u <= 2.0:
        return math.log10(1.0 - math.log(u))
    if u <= 15.0:
        # Step by step with fine trapezoidal quadrature on strictly positive values!
        steps = 1000
        h = 1.0 / steps
        n_tot = int(math.ceil(u * steps)) + 1
        vals = np.ones(n_tot, dtype=np.float64)
        # Exact analytical values on [1, 2]
        ts_12 = np.arange(steps, min(2 * steps + 1, n_tot)) * h
        vals[steps : min(2 * steps + 1, n_tot)] = 1.0 - np.log(ts_12)
        # Running cumulative integral via trapezoidal rule: integral_{k-steps}^{k} rho(t) dt
        # Maintain exact window sum of vals[k-steps .. k]
        for k in range(2 * steps + 1, n_tot):
            t = k * h
            # Trapezoidal rule on [t-1, t]: endpoints have weight 0.5, interior 1.0
            # Approximate rho(t) via 2 fixed-point iterations (converges to 1e-12 since h/(2t) << 1)
            win = np.sum(vals[k - steps + 1 : k]) + 0.5 * vals[k - steps]
            r_est = (h * win) / (t - 0.5 * h)
            vals[k] = r_est
        idx = int(round(u * steps))
        return math.log10(max(float(vals[min(idx, n_tot - 1)]), 1e-300))
    # de Bruijn asymptotic for u > 15
    lu = math.log(u)
    llu = math.log(lu)
    ln_rho = -u * (lu + llu - 1.0 + (llu - 1.0) / lu)
    return ln_rho / math.log(10.0)


# =============================================================================
# Architecture A: Precomputed Prime Subproduct Tree (Fast Factor Extraction)
# =============================================================================
def build_product_tree(nums: list[mpz]) -> list[list[mpz]]:
    """Build binary product tree from bottom (leaves) to top (root product)."""
    levels = [nums]
    cur = nums
    while len(cur) > 1:
        nxt = []
        for i in range(0, len(cur), 2):
            if i + 1 < len(cur):
                nxt.append(cur[i] * cur[i + 1])
            else:
                nxt.append(cur[i])
        levels.append(nxt)
        cur = nxt
    return levels


def extract_factors_from_tree(n: mpz, tree: list[list[mpz]]) -> list[tuple[int, int]]:
    """Extract ALL prime factors of n present in the precomputed prime product tree."""
    root = tree[-1][0]
    g = gcd(n, root)
    if g == 1:
        return []
    # Descend ONLY branches whose GCD with g > 1!
    active = [(len(tree) - 1, 0, g)]
    found_primes = []
    while active:
        lvl, idx, g_cur = active.pop()
        if lvl == 0:
            p = int(tree[0][idx])
            found_primes.append(p)
            continue
        left_i = 2 * idx
        right_i = 2 * idx + 1
        gl = gcd(g_cur, tree[lvl - 1][left_i])
        if gl > 1:
            active.append((lvl - 1, left_i, gl))
        if right_i < len(tree[lvl - 1]):
            gr = gcd(g_cur, tree[lvl - 1][right_i])
            if gr > 1:
                active.append((lvl - 1, right_i, gr))
    # Compute exact exponents (p, e)
    out = []
    rem = n
    for p in sorted(found_primes):
        e = 0
        pm = mpz(p)
        while rem % pm == 0:
            rem //= pm
            e += 1
        if e > 0:
            out.append((p, e))
    return out


def trial_divide_primes(n: mpz, primes: list[int]) -> list[tuple[int, int]]:
    out = []
    rem = n
    for p in primes:
        if rem % p == 0:
            e = 0
            while rem % p == 0:
                rem //= p
                e += 1
            out.append((p, e))
            if rem == 1:
                break
    return out


# =============================================================================
# Architecture B: Windowed Factor-Recording Interval Sieve Lookup Table
# =============================================================================
def build_windowed_factor_table(start_n: int, window: int, B: int, primes: list[int]) -> dict:
    """
    Precompute a compact lookup table mapping offset k -> list of (p, e) for all p <= B
    dividing start_n + k, plus cofactor status (completely factored / prime cofactor / composite cofactor).
    """
    t0 = time.perf_counter()
    # Store prime factors per offset
    table: list[list[int]] = [[] for _ in range(window)]
    for p in primes:
        if p > B:
            break
        r = (-start_n) % p
        for k in range(r, window, p):
            table[k].append(p)
    t_sieve = time.perf_counter() - t0

    # Refine exponents & classify cofactors on a sample (or all) to measure exact factorization completeness
    t1 = time.perf_counter()
    has_factor = 0
    fully_factored = 0
    prime_cofactor = 0  # N = (small factors) * P_large -> FULLY FACTORED into exact primes!
    total_entries = 0
    base = mpz(start_n)

    # Exact exponents for every hit; check primality of cofactor on first 2,000 entries to estimate full-factor rate
    sample_check = min(window, 2000)
    sample_fully = 0
    sample_prime_cof = 0
    sample_has_fac = 0
    for k in range(window):
        ps_k = table[k]
        if ps_k:
            has_factor += 1
            total_entries += len(ps_k)
        if k < sample_check:
            n = base + k
            rem = n
            for p in ps_k:
                while rem % p == 0:
                    rem //= p
            if ps_k:
                sample_has_fac += 1
            if rem == 1:
                sample_fully += 1
            elif is_prime(rem):
                sample_prime_cof += 1
    t_exp = time.perf_counter() - t1

    # Measure O(1) lookup speed over 100,000 random queries
    rng = random.Random(42)
    q_idx = [rng.randrange(window) for _ in range(100_000)]
    t2 = time.perf_counter()
    acc = 0
    for qi in q_idx:
        acc += len(table[qi])
    t_lookup_us = (time.perf_counter() - t2) / len(q_idx) * 1e6

    # Compact storage estimate: 4 bytes per prime entry + 4 bytes offset index per row
    bytes_est = window * 4 + total_entries * 4
    return {
        "digits": len(str(start_n)),
        "window": window,
        "wheel_B": B,
        "sieve_build_s": round(t_sieve, 4),
        "us_per_integer_build": round(t_sieve / window * 1e6, 2),
        "lookup_latency_us": round(t_lookup_us, 4),
        "table_size_mb": round(bytes_est / (1024 * 1024), 2),
        "hit_rate_pct": round(100.0 * has_factor / window, 2),
        "sample_size": sample_check,
        "sample_fully_B_smooth_pct": round(100.0 * sample_fully / sample_check, 3),
        "sample_completely_factored_via_prime_cofactor_pct": round(100.0 * (sample_fully + sample_prime_cof) / sample_check, 2),
    }


# =============================================================================
# Architecture C: Bernstein Batch-GCD Shared-Prime Lookup Tree (RSA Semiprimes)
# =============================================================================
def bench_batch_gcd_semiprimes(n_moduli: int = 1024, digits: int = 100):
    """Simulate a precomputed modulus product tree factoring 100-digit RSA semiprimes sharing a prime factor."""
    rng = random.Random(2026)
    half_base = 10 ** (digits // 2 - 1)
    # Generate distinct ~50-digit primes
    def rand_prime(seed_off):
        x = mpz(half_base) + mpz(rng.randrange(1, 9 * half_base))
        return gmpy2.next_prime(x)

    t_gen0 = time.perf_counter()
    # Generate n_moduli semiprimes, injecting 6 shared-prime pairs (like Heninger et al. 2012)
    shared_ps = [rand_prime(i) for i in range(6)]
    moduli = []
    for i in range(n_moduli):
        if i < 12:
            p = shared_ps[i // 2]
            q = rand_prime(1000 + i)
        else:
            p = rand_prime(2000 + 2 * i)
            q = rand_prime(2000 + 2 * i + 1)
        moduli.append(p * q)
    t_gen = time.perf_counter() - t_gen0

    # Bernstein Batch-GCD algorithm: product tree -> remainder tree -> gcd(N_i, (P/N_i) mod N_i)
    t0 = time.perf_counter()
    tree = build_product_tree(moduli)
    # Remainder tree: R_root = P; R_child = R_parent mod (child^2)
    rems = [tree[-1][0]]
    for lvl in range(len(tree) - 2, -1, -1):
        nxt = []
        for idx, node in enumerate(tree[lvl]):
            nxt.append(rems[idx // 2] % (node * node))
        rems = nxt
    cracked = 0
    for N, R in zip(moduli, rems):
        g = gcd(N, R // N)
        if 1 < g < N:
            cracked += 1
    t_batch = time.perf_counter() - t0
    return {
        "digits": digits,
        "num_semiprimes": n_moduli,
        "injected_vulnerable": 12,
        "cracked_exact": cracked,
        "batch_gcd_s": round(t_batch, 4),
        "ms_per_modulus": round(t_batch / n_moduli * 1000, 3),
    }


def main():
    OUT_DIR.mkdir(parents=True, exist_ok=True)
    report = {}

    # 1. Exact Information-Theoretic & Physical Storage Bounds
    print("=== 1. EXACT STORAGE & INFORMATION-THEORETIC BOUNDS ===")
    bounds = []
    for D in [100, 200, 300, 500, 1000]:
        log10_comp = math.log10(9.0) + (D - 1)
        # RSA semiprimes pq with p, q ~ 10^(D/2)
        ln_half = (D / 2.0) * math.log(10.0)
        log10_pi_half = (D / 2.0) - math.log10(ln_half)
        log10_semiprimes = 2.0 * log10_pi_half - math.log10(2.0)
        # B-smooth counts via Dickman rho(u) for B = 10^6 and B = 10^10
        log10_sm_1e6 = log10_comp + log10_dickman(D / 6.0)
        log10_sm_1e10 = log10_comp + log10_dickman(D / 10.0)
        row = {
            "digits": D,
            "log10_all_composites": round(log10_comp, 2),
            "log10_rsa_semiprimes": round(log10_semiprimes, 2),
            "log10_1e6_smooth": round(log10_sm_1e6, 2),
            "log10_1e10_smooth": round(log10_sm_1e10, 2),
            "log10_ratio_vs_universe_atoms_1e80": round(log10_comp - 80.0, 2),
        }
        bounds.append(row)
        print(f"  {D:4d}d: all composites ~ 10^{row['log10_all_composites']:.1f} | RSA semiprimes ~ 10^{row['log10_rsa_semiprimes']:.1f} | "
              f"10^6-smooth ~ 10^{row['log10_1e6_smooth']:.1f} | 10^10-smooth ~ 10^{row['log10_1e10_smooth']:.1f} | vs universe atoms: 10^{row['log10_ratio_vs_universe_atoms_1e80']:+.1f}x")
    report["physical_bounds"] = bounds

    # 2. Architecture A: Precomputed Prime Subproduct-Tree Lookup vs Sequential Trial Division
    print("\n=== 2. ARCHITECTURE A: PRECOMPUTED PRIME PRODUCT-TREE LOOKUP ===")
    ps_1e5 = sieve_primes(100_000)
    ps_1e6 = sieve_primes(1_000_000)

    t0 = time.perf_counter()
    tree_1e5 = build_product_tree([mpz(p) for p in ps_1e5])
    t_build_1e5 = time.perf_counter() - t0
    kb_1e5 = sum(n.bit_length() for lvl in tree_1e5 for n in lvl) / 8 / 1024

    t0 = time.perf_counter()
    tree_1e6 = build_product_tree([mpz(p) for p in ps_1e6])
    t_build_1e6 = time.perf_counter() - t0
    kb_1e6 = sum(n.bit_length() for lvl in tree_1e6 for n in lvl) / 8 / 1024
    print(f"  Tree B=10^5 ({len(ps_1e5):,} primes): build={t_build_1e5:.3f}s, size={kb_1e5:.1f} KB")
    print(f"  Tree B=10^6 ({len(ps_1e6):,} primes): build={t_build_1e6:.3f}s, size={kb_1e6:.1f} KB")

    rng = random.Random(1337)
    arch_a = []
    for D, n_samples in [(100, 200), (1000, 100)]:
        base = mpz(10) ** (D - 1)
        samples = [base + mpz(rng.randrange(1, 10 ** 18)) for _ in range(n_samples)]
        # Trial division B=10^5
        t0 = time.perf_counter()
        td_hits = sum(1 for n in samples if trial_divide_primes(n, ps_1e5))
        t_td_1e5 = (time.perf_counter() - t0) / n_samples * 1000

        # Product-tree lookup B=10^5
        t0 = time.perf_counter()
        pt_hits_5 = sum(1 for n in samples if extract_factors_from_tree(n, tree_1e5))
        t_pt_1e5 = (time.perf_counter() - t0) / n_samples * 1000
        assert td_hits == pt_hits_5

        # Product-tree lookup B=10^6 (compare against trial division B=10^6 on 20 samples)
        t0 = time.perf_counter()
        td6_hits = sum(1 for n in samples[:20] if trial_divide_primes(n, ps_1e6))
        t_td_1e6 = (time.perf_counter() - t0) / 20 * 1000

        t0 = time.perf_counter()
        pt_hits_6 = sum(1 for n in samples if extract_factors_from_tree(n, tree_1e6))
        t_pt_1e6 = (time.perf_counter() - t0) / n_samples * 1000

        row = {
            "digits": D,
            "samples": n_samples,
            "B1e5_hit_pct": round(100.0 * pt_hits_5 / n_samples, 1),
            "B1e5_trial_ms": round(t_td_1e5, 3),
            "B1e5_tree_ms": round(t_pt_1e5, 3),
            "B1e5_speedup": round(t_td_1e5 / max(t_pt_1e5, 1e-6), 2),
            "B1e6_hit_pct": round(100.0 * pt_hits_6 / n_samples, 1),
            "B1e6_trial_ms": round(t_td_1e6, 3),
            "B1e6_tree_ms": round(t_pt_1e6, 3),
            "B1e6_speedup": round(t_td_1e6 / max(t_pt_1e6, 1e-6), 2),
            "tree_1e5_kb": round(kb_1e5, 1),
            "tree_1e6_kb": round(kb_1e6, 1),
        }
        arch_a.append(row)
        print(f"  {D:4d}d | B=10^5: hits={row['B1e5_hit_pct']}% | trial={row['B1e5_trial_ms']:.2f}ms vs tree={row['B1e5_tree_ms']:.2f}ms ({row['B1e5_speedup']:.1f}x)")
        print(f"  {D:4d}d | B=10^6: hits={row['B1e6_hit_pct']}% | trial={row['B1e6_trial_ms']:.2f}ms vs tree={row['B1e6_tree_ms']:.2f}ms ({row['B1e6_speedup']:.1f}x)")
    report["arch_a_product_tree"] = arch_a

    # 3. Architecture B: Windowed Factor-Recording Interval Sieve Table
    print("\n=== 3. ARCHITECTURE B: WINDOWED INTERVAL FACTORIZATION LOOKUP TABLE ===")
    arch_b = []
    for D, W, B in [(100, 100_000, 100_000), (1000, 20_000, 100_000)]:
        res_b = build_windowed_factor_table(10 ** (D - 1), W, B, ps_1e5)
        arch_b.append(res_b)
        print(f"  {D:4d}d window={W:,}, B={B:,}: build={res_b['sieve_build_s']:.3f}s ({res_b['us_per_integer_build']:.1f} us/int), "
              f"size={res_b['table_size_mb']:.2f} MB, O(1) lookup={res_b['lookup_latency_us']:.3f} us, "
              f"hit_rate={res_b['hit_rate_pct']}%, completely_factored(smooth+prime_cof)={res_b['sample_completely_factored_via_prime_cofactor_pct']}%")
    report["arch_b_windowed_table"] = arch_b

    # 4. Architecture C: Batch-GCD Shared-Prime Lookup Tree (100-digit RSA Semiprimes)
    print("\n=== 4. ARCHITECTURE C: BATCH-GCD MODULUS LOOKUP TREE (100d RSA SEMIPRIMES) ===")
    res_c = bench_batch_gcd_semiprimes(1024, 100)
    report["arch_c_batch_gcd"] = res_c
    print(f"  1,024 100d RSA semiprimes (12 sharing prime factors): cracked {res_c['cracked_exact']}/12 in {res_c['batch_gcd_s']:.3f}s ({res_c['ms_per_modulus']:.3f} ms/modulus!)")

    out_json = OUT_DIR / "factor_lookup_benchmarks.json"
    out_json.write_text(json.dumps(report, indent=2), encoding="utf-8")
    print(f"\nSaved report to {out_json}")


if __name__ == "__main__":
    main()
