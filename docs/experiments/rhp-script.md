# Consolidated Proof of the Riemann Hypothesis & Dirichlet GRH (`rhp1` … `rhp6`)

Six vertical explainer shorts (9:16, 1080×1920) walking from first principles through the consolidated natural-language proof in `/home/john/Desktop/riemann-hypothesis` (`GRH_Proof_EN.md`, reconstructed from [`lsernau/grh-lean`](https://github.com/lsernau/grh-lean), derived from the 2026-11-20 Lean 4 formalization by Levent Alpöge & Claude).

## Design Principles

- **First principles first**: `rhp1` builds the zeta curve arrow by arrow from $\zeta(s) = \sum n^{-s}$, closes it onto zero at $\sigma = \tfrac{1}{2}, t = 14.13$, and then visibly drifts $\sigma$ away from $\tfrac{1}{2}$ so the chain unbalances and misses zero (`pw.sigma`, `pw.miss`).
- **Primes on the Sacks spiral**: Every display of prime numbers sits on the Sacks spiral (`SacksGrhSpiral.cs`), including the quadratic-twist weighting $\lambda_{d,q}(n) = \Lambda(n)(1 - \chi_K(n))\mathbf{1}_{n \equiv 1 \pmod q}$ (`gp.twist`, `gp.hour1`).
- **E8 where appropriate**: E8's 30-hour clock and 8 gold hours (`1, 7, 11, 13, 17, 19, 23, 29`) anchor modular residue classes, cyclotomic roots of unity, prime races under Dirichlet GRH, and theta-function lattice shells.
- **Natural narration**: Recorded with ElevenLabs `JohnV4` using `eleven_v3` (Natural mode, `stability=0.5`, `similarity_boost=0.75`) and verified word-by-word with `Tools/check_pronunciation.py`.
- **Transparent verification status**: Reports both independent Lean 4 kernel replays (`con-leche --compare` on 1,468,418 declarations and full from-source `lake build` + `PrintAxioms` + `leanchecker Main` on all 803 files of `lsernau/grh-lean`, strictly `[propext, Classical.choice, Quot.sound]`), alongside the honest disclosure that the natural-language exposition is LLM-generated and human mathematical refereeing is ongoing.

## Episodes

| Id | Title | Proof Sections | Core Visuals |
|---|---|---|---|
| `rhp1` | How Zeta Misses Zero | §1 (Thms 1.1–1.2, Prop 1.3) | Sacks spiral primes, arrow-by-arrow $\zeta(s)$ assembly, live $\sigma \neq \tfrac{1}{2}$ miss vector & 3D curve drift, functional-equation mirror, E8's 8 gold hours |
| `rhp2` | The One-Sided Trap | §2 (Thms 2.1, 2.3, 2.5, Lemma 2.2) | Quadratic twist $\chi_K = (\cdot/d)$ on Sacks spiral (split silenced, inert doubled), E8 hour-1 filter, large-sieve twist separation, Landau one-sided ceiling |
| `rhp3` | The Behrend Sphere & Twisted Lattices | §3 (Thms 3.1, 3.4, Props 3.2–3.3) | E8's 30-hour roots-of-unity clock → cyclotomic CM field $E = K(\zeta_{q_1})$, rotating 3D Behrend sphere (no 3 collinear points), sparse places $\Phi_b$, twisted-lattice product formula |
| `rhp4` | The Seesaw Ceiling & Greedy Cover | §§5–6 (Theorems A & B) | E8 lattice shells as theta functions, $m \approx \sqrt{x}$ unitary lift chain, iterated seesaw identity (Thm 5.3), CM jets & Stepanov–Schur–Pieri divisors, Wolsey greedy mosaic coverage (Thm B) |
| `rhp5` | The Great Cancellation | §§7 & 4 (Theorem C, Thms 4.2–4.3) | Siegel–Weil chain-determinant factorization, comparison filter $U_\vartheta$ killing false lifts, Ribet/Taylor–Wiles + Selmer descent + Kisin modules (Behrend payoff), identical cancellation of $d_T\mathcal{M}$, gap swept shut to $\tfrac{1}{2}$ |
| `rhp6` | Verified by Machine, Read by Humans | README §4 & Payoff | Dual independent Lean 4 verification ledger, 3 standard axioms & ongoing human review disclosure, Schoenfeld band & E8's 8 gold hours to $10^8$, home saddle |

## Regenerating

```bash
python3 Tools/video_series.py
ELEVENLABS_API_KEY=... python3 Tools/generate_narration.py --script experiments --voice JohnV4 --model eleven_v3 --stability 0.5 --similarity 0.75 --only rhp1
python3 Tools/video_series.py
python3 Tools/render_chapters.py --unity ~/Unity/Hub/Editor/6000.6.10f1/Editor/Unity --script experiments --chapters rhp1,rhp2,rhp3,rhp4,rhp5,rhp6 --shapes vertical --out Recordings/rhp-vertical
```
