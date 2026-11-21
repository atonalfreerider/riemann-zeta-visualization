#!/usr/bin/env python3
"""Data for the segments on the claimed proof of the Riemann Hypothesis (grh1 … grh6), written to Assets/Tour/GrhData.cs.

1. The note's weighted prime sum (L. Alpöge, "Remark", Nov 2026, step 5 of its timeline):
       S(X) = Σ_{n ≤ X} Λ(n) (X/n − 1) − X log X + (1 + γ) X.
   Its weight (X/n − 1)₊ is the Mellin pair of 1/(s(s − 1)), so moving the contour gives exactly
       S(X) = log 2π + Σ_ρ X^ρ / (ρ(1 − ρ)) − Σ_{k ≥ 1} X^(−2k) / (2k(2k + 1)),
   and on the critical line ρ(1 − ρ) = ¼ + γ², so the zeros' part, divided by √X, is
       R(X) = (S(X) − log 2π + T(X)) / √X = Σ_{γ > 0} 2 cos(γ log X) / (¼ + γ²),   T(X) = Σ_k X^(−2k)/(2k(2k + 1)).
   Every term is at most 2/(¼ + γ²) and those add up to Σ_ρ 1/|ρ|² = 2 + γ − log 4π = 0.046191…, so under the
   Riemann Hypothesis |R(X)| ≤ 0.0462 for every X. Written: R(X) exact from the primes (a sieve to 10⁸) at log-spaced
   X (every prime power below 10⁴, where the curve visibly bends, then log-spaced), the zeros' prediction from the first
   K zeros for several K, and a ghost: the first zero moved to β = ¾ (its mirror at ¼); the first three as hundred-thousandths, the ghost as floats.
2. The curve E: y² = x³ + 1 (j = 0, complex multiplication by Z[ω]) over F_p for 5 ≤ p < 1000: a_p = p + 1 − #E(F_p);
   for p ≡ 1 (mod 3) the Frobenius is the Eisenstein integer u + vω of norm p and trace 2u − v = a_p (the one with v > 0),
   for p ≡ 2 (mod 3) a_p = 0.
3. E8's clock of 30 hours: (π(x; 30, a) − li(x)/8) / (√x/log x) for the eight hours a coprime to 30, at log-spaced x from
   10³ to 10⁸, as thousandths. Under GRH each is O(log² x); the squares 1 and 19 (four square roots each among the eight
   hours) sit about ½ lower: the prime squares that ψ counts are missing from π (Chebyshev's bias).
4. π(x) − li(x) against Schoenfeld's bound √x log x/(8π) (valid for x ≥ 2657 if RH holds), as thousandths of the bound.

Run from the repository root with a Python that has numpy and mpmath:  python Tools/grh_data.py   (about a minute)
"""
import math, os, time
import numpy as np
import mpmath as mp

OUT = os.path.join("Assets", "Tour", "GrhData.cs")
ZEROS = np.array([float(l.split()[1]) for l in open(os.path.join("Assets", "Resources", "zetazeros.txt")) if l.strip()])
N = 10 ** 8
EG = float(mp.euler)
KS = [1, 2, 3, 5, 10, 30, 100, 300, 1000, 3000, 10000]
GHOST_BETA = 0.75
HOURS = [1, 7, 11, 13, 17, 19, 23, 29]


def sieve(n):
    s = np.ones(n + 1, dtype=bool)
    s[:2] = False
    for i in range(2, int(n ** .5) + 1):
        if s[i]:
            s[i * i::i] = False
    return np.nonzero(s)[0]


def wobble(P):
    pp, lg = [], []
    for p in P:
        lp, q = math.log(p), int(p)
        while q <= N:
            pp.append(q)
            lg.append(lp)
            q *= int(p)
    pp, lg = np.array(pp, dtype=np.int64), np.array(lg)
    o = np.argsort(pp)
    pp, lg = pp[o], lg[o]
    cum_psi, cum_ln = np.cumsum(lg), np.cumsum(lg / pp)
    # samples: every prime power below 10⁴ (the corners), three points inside each gap below 300, then log-spaced
    small = pp[pp < 10 ** 4].astype(float)
    extra = []
    for a, b in zip(small[:-1], small[1:]):
        if b <= 300:
            extra += [a + (b - a) * f for f in (.25, .5, .75)]
    xs = np.unique(np.concatenate([[2.0], small, extra, np.exp(np.linspace(math.log(10 ** 4), math.log(N), 1500))]))
    idx = np.searchsorted(pp, xs, side="right") - 1
    S = xs * cum_ln[idx] - cum_psi[idx] - xs * np.log(xs) + (1 + EG) * xs
    T = sum(xs ** (-2 * k) / (2 * k * (2 * k + 1)) for k in range(1, 40))
    R = (S - math.log(2 * math.pi) + T) / np.sqrt(xs)
    lx = np.log(xs)
    rows = []
    acc = np.zeros_like(xs)
    k0 = 0
    w = 2 / (0.25 + ZEROS * ZEROS)
    for K in KS:
        for j in range(k0, K):
            acc += w[j] * np.cos(ZEROS[j] * lx)
        k0 = K
        rows.append(acc.copy())
    # the ghost: zero 1 moved to β (and, by the functional equation, its mirror to 1 − β)
    g1 = ZEROS[0]
    rho = complex(GHOST_BETA, g1)
    m = rho * (1 - rho)
    ghost_terms = (2 * (np.exp((GHOST_BETA - .5) * lx) * np.exp(1j * g1 * lx) / m).real
                   + 2 * (np.exp((.5 - GHOST_BETA) * lx) * np.exp(1j * g1 * lx) / np.conj(m)).real)
    ghost = rows[-1] - w[0] * np.cos(g1 * lx) + ghost_terms
    worst = np.max(np.abs(R - rows[-1]))
    print(f"wobble: {len(xs)} samples, |R| max {np.abs(R).max():.4f} (band {2 + EG - math.log(4 * math.pi):.6f}), "
          f"exact vs 10 000 zeros worst {worst:.2e}")
    return lx, R, rows, ghost


def curve():
    out = []
    for p in sieve(1000):
        p = int(p)
        if p < 5:
            continue
        sq = [0] * p
        for y in range(p):
            sq[y * y % p] += 1
        a = p + 1 - (1 + sum(sq[(x * x * x + 1) % p] for x in range(p)))
        u = v = 0
        if p % 3 == 1:
            sols = [(u, v) for v in range(1, 2 * int(p ** .5) + 2) for u in range(-int(p ** .5) - v, int(p ** .5) + v + 1)
                    if u * u - u * v + v * v == p and 2 * u - v == a]
            u, v = sols[0]
        else:
            assert a == 0, (p, a)
        out.append((p, a, u, v))
    print(f"curve: {len(out)} primes, max |a|/2√p {max(abs(a) / (2 * p ** .5) for p, a, u, v in out):.3f}")
    return out


def hours(P):
    xs = np.unique(np.round(np.exp(np.linspace(math.log(1000), math.log(N), 600))).astype(np.int64))
    li8 = np.array([float(mp.li(int(x))) for x in xs]) / 8
    res = []
    for a in HOURS:
        m = (P % 30) == a
        pa = P[m]
        cnt = np.searchsorted(pa, xs, side="right")
        res.append((cnt - li8) / (np.sqrt(xs) / np.log(xs)))
        print(f"hour {a:2}: mean {res[-1].mean():+.3f}  range {res[-1].min():+.3f} … {res[-1].max():+.3f}")
    return np.log(xs.astype(float)), res


def schoenfeld(P):
    xs = np.unique(np.round(np.exp(np.linspace(math.log(2657), math.log(N), 800))).astype(np.int64))
    pi = np.searchsorted(P, xs, side="right")
    r = np.array([(c - float(mp.li(int(x)))) / (math.sqrt(x) * math.log(x) / (8 * math.pi)) for x, c in zip(xs, pi)])
    print(f"schoenfeld: (π − li)/bound from {r.min():+.3f} to {r.max():+.3f}")
    return np.log(xs.astype(float)), r


def arr(name, values, kind="float", fmt="{:.5f}", per=24, doc=""):
    vals = [fmt.format(v) + ("f" if kind == "float" else "") for v in values]
    lines = [", ".join(vals[i:i + per]) for i in range(0, len(vals), per)]
    head = f"    /// <summary>{doc}</summary>\n" if doc else ""
    return head + f"    public static readonly {kind}[] {name} = {{\n        " + ",\n        ".join(lines) + "\n    };\n"


def main():
    t0 = time.time()
    P = sieve(N)
    print(f"sieve: {len(P)} primes below 10⁸, {time.time() - t0:.1f} s")
    lx, R, rows, ghost = wobble(P)
    cv = curve()
    hlx, hres = hours(P)
    slx, sres = schoenfeld(P)
    band = 2 + EG - math.log(4 * math.pi)
    hk = lambda v: int(round(v * 1e5))
    src = ["// Generated by Tools/grh_data.py for the segments on the claimed proof of the Riemann Hypothesis (grh1 … grh6).",
           "// Do not edit by hand.",
           "public static class GrhData",
           "{",
           f"    /// <summary>Σ_ρ 1/|ρ|² = 2 + γ − log 4π: the radius of the zeros' chain if every zero is on the line.</summary>",
           f"    public const double Band = {band:.12f};",
           f"    public const double GhostBeta = {GHOST_BETA};",
           arr("WobbleLogX", lx, doc="log X of each sample of the note's sum (X from 2 to 10⁸)"),
           arr("WobbleExact", [hk(v) for v in R], "short", "{:d}", 32,
               "R(X) = (S(X) − log 2π + T(X))/√X from the primes, in hundred-thousandths"),
           f"    public static readonly int[] WobbleK = {{ {', '.join(str(k) for k in KS)} }};",
           arr("WobblePred", [hk(v) for row in rows for v in row], "short", "{:d}", 32,
               "the zeros' prediction Σ 2cos(γ log X)/(¼ + γ²) over the first WobbleK[r] zeros, row r after row r − 1"),
           arr("WobbleGhost", ghost, "float", "{:.6g}", 20,
               "the prediction with zero 1 moved to GhostBeta + iγ₁ (and its mirror to 1 − GhostBeta + iγ₁); grows like X^(β − ½)"),
           arr("CurveP", [c[0] for c in cv], "int", "{:d}", 32, "the primes 5 ≤ p < 1000"),
           arr("CurveA", [c[1] for c in cv], "int", "{:d}", 32, "a_p = p + 1 − #E(F_p) for E: y² = x³ + 1"),
           arr("CurveU", [c[2] for c in cv], "int", "{:d}", 32, "Frobenius u + vω (norm p, trace a_p, v > 0) for p ≡ 1 mod 3; 0 otherwise"),
           arr("CurveV", [c[3] for c in cv], "int", "{:d}", 32, ""),
           f"    public static readonly int[] Hours = {{ {', '.join(str(h) for h in HOURS)} }};",
           arr("HourLogX", hlx, doc="log x of each sample of E8's hours (x from 10³ to 10⁸)"),
           arr("HourE", [int(round(v * 1000)) for row in hres for v in row], "short", "{:d}", 32,
               "(π(x; 30, a) − li(x)/8)/(√x/log x) in thousandths, hour after hour in the order of Hours"),
           arr("SchoenLogX", slx, doc="log x of each sample of π(x) − li(x) (x from 2657 to 10⁸)"),
           arr("SchoenR", [int(round(v * 1000)) for v in sres], "short", "{:d}", 32,
               "(π(x) − li(x)) / (√x log x / 8π), in thousandths: within ±1000 if the Riemann Hypothesis holds"),
           "}"]
    with open(OUT, "w", encoding="utf-8") as f:
        f.write("\n".join(src) + "\n")
    print(f"wrote {OUT} ({os.path.getsize(OUT) / 1e3:.0f} kB) in {time.time() - t0:.0f} s")


if __name__ == "__main__":
    main()
