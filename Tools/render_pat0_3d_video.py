#!/usr/bin/env python3
"""
Flagship 3D Vertical Explainer Renderer (1080x1920, 30 fps) for:
  Episode 0 (60-pat0-grh-prover-vertical.mp4):
  "Proving 100-to-1,000-Digit Primes in Milliseconds Post-GRH"

Features genuine 3D animated geometry (mplot3d with smooth orbital camera & drop-away elimination):
  - Scene 1: 3D Critical-Line Zero Landscape (GRH Lean 4 verification unlock)
  - Scene 2: Exact 100-Digit Declaration (N_100 = 10^99 + 289) vs Eratosthenes & AKS wall
  - Scene 3: 3D 10x10x10 Integer Elimination Cube at 10^99 (evens, mod-30, wheel drop away in 3D!)
  - Scene 4: 3D Prime-Base Subgroup Reduction Helix (composite bases drop to z=0, prime bases rise to z=1!)
  - Scene 5: 3D Rotating Compute-Time Skyscrapers (AKS vs Unreduced Bach vs 32-Core Prime-Base Prover, 100-1,000d)
  - Scene 6: Official Reproducible Unconditional Primality Certificate Card (N_100 & N_1000)

Supports --shots-only for instant TypeSafe.ai Jev visual verification before full 30 fps render.
"""
import argparse
import json
import math
import subprocess
import sys
from pathlib import Path

import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
import matplotlib.patches as patches
from mpl_toolkits.mplot3d import Axes3D  # noqa: F401
import numpy as np
from PIL import Image

ROOT = Path(__file__).resolve().parent.parent
sys.path.insert(0, str(Path(__file__).resolve().parent))
import explore_rhp_patterns as exp
import render_patterns_videos as rpv

PAPER_DIR = ROOT / "docs/paper"
AUDIO_DIR = PAPER_DIR / "audio"
SHOTS_DIR = PAPER_DIR / "jev_shots"
REC_DIR = ROOT / "Recordings/rhp-patterns-2026-11-29-vertical"

W, H, FPS = rpv.W, rpv.H, rpv.FPS


def style_3d_ax(ax, elev=22, azim=-48):
    ax.set_facecolor(rpv.BG_HEX)
    ax.view_init(elev=elev, azim=azim)
    for axis in (ax.xaxis, ax.yaxis, ax.zaxis):
        axis.set_pane_color((0.055, 0.082, 0.149, 0.85))
        axis._axinfo["grid"]["color"] = (0.14, 0.20, 0.34, 0.45)
        axis._axinfo["grid"]["linewidth"] = 0.6
    ax.tick_params(colors=rpv.MUTED_HEX, labelsize=10)


class Episode0:
    id = "pat0"
    num = 60
    badge = "PRIMARY VIDEO  •  POST-GRH PRIMALITY PROVER"
    title_lines = ["Proving 100-to-1,000-Digit", "Primes in Milliseconds"]

    def __init__(self, timing, bench, z_zeros, l163):
        self.beats = timing["beats"]
        self.bench = bench
        self.certs = bench["certifications"]
        self.z_zeros = z_zeros[:18]
        self.l163 = l163[:26]

        # Real 10x10x10 = 1,000 100-digit integers: [10^99, 10^99 + 1000)
        base = 10 ** 99
        ps_raw, _ = exp.sieve(50_000)
        ps50k = [int(p) for p in ps_raw]
        self.N3D = 1000
        # Stage code: 0=even, 1=mult of 3 or 5, 2=mult of 7..50000, 3=wheel survivor, 4=EXACT PRIME (10^99+289, etc.)
        rem = np.full(self.N3D, 3, dtype=np.int8)
        for p in ps50k:
            first = (-base) % p
            if p == 2:
                rem[first::p] = np.minimum(rem[first::p], 0)
            elif p in (3, 5):
                rem[first::p] = np.minimum(rem[first::p], 1)
            else:
                rem[first::p] = np.minimum(rem[first::p], 2)
        # Check exact primality on the ~55 survivors!
        import gmpy2
        for k in np.where(rem == 3)[0]:
            if gmpy2.is_prime(gmpy2.mpz(base + int(k))):
                rem[k] = 4
        self.cube_code = rem
        idx = np.arange(self.N3D)
        self.cx = idx % 10
        self.cy = (idx // 10) % 10
        self.cz = idx // 100
        self.prime_offsets_1k = [int(k) for k in np.where(rem == 4)[0]]

        # 3D Prime-Base Subgroup Helix: bases 2..900 on Sacks spiral
        self.b_ns = np.arange(2, 901)
        self.bx, self.by = exp.sacks_xy(self.b_ns)
        _, is_p900 = exp.sieve(900)
        self.b_is_prime = np.array([bool(is_p900[n]) for n in self.b_ns])

    def shots(self):
        b = self.beats
        return [
            (0.60 * b[1]["end"] + 0.40 * b[1]["start"], "3D critical-line landscape showing zeta and Dirichlet L-function zeros aligned on Re s = 1/2 with Lean 4 GRH verification badge"),
            (0.65 * b[4]["end"] + 0.35 * b[4]["start"], "Declaration card displaying the exact 100-digit prime 10^99 + 289 contrasted against Eratosthenes and AKS 285-day wall"),
            (0.65 * b[6]["end"] + 0.35 * b[6]["start"], "3D 10x10x10 integer cube at 10^99 showing eliminated multiples of 2, 3, and 5 dropping away in red/orange while E8 gold hours float"),
            (0.75 * b[7]["end"] + 0.25 * b[7]["start"], "3D integer cube after interval wheel elimination (94.5% gone) showing sparse cyan candidates and glowing gold 10^99 + 289"),
            (0.70 * b[9]["end"] + 0.30 * b[9]["start"], "3D Sacks helix showing prime-base subgroup reduction where composite bases drop to bottom plane z=0 and prime bases rise to top plane z=1"),
            (0.65 * b[12]["end"] + 0.35 * b[12]["start"], "3D compute-time skyscrapers comparing AKS, unreduced Bach, and 32-core Prime-Base Prover across 100 to 1,000 digits with exact times table"),
            (0.65 * b[14]["end"] + 0.35 * b[14]["start"], "Final unconditional primality certificate card declaring N_100 = 10^99 + 289 and N_1000 = 10^999 + 7 prime with SHA-256 hashes"),
        ]

    def render_stage(self, t):
        b = self.beats
        bi = rpv.active_beat_idx(t, b)
        fig = rpv.new_stage_fig()

        # =====================================================================
        # SCENE 1 (Beats 0..2): 3D Critical-Line Zero Landscape (GRH Verified!)
        # =====================================================================
        if bi <= 2:
            ax = fig.add_axes([0.02, 0.24, 0.96, 0.72], projection="3d")
            p_all = rpv.beat_progress(t, b[0]["start"], b[2]["end"])
            az = -52 + 28 * p_all
            style_3d_ax(ax, elev=24, azim=az)

            # 3D mesh of critical strip 0 <= sigma <= 1, 0 <= t <= 42 with glowing Re s = 1/2 plane
            sig_g = np.linspace(0.05, 0.95, 28)
            t_g = np.linspace(2.0, 42.0, 70)
            SG, TG = np.meshgrid(sig_g, t_g)
            # Smooth stylized potential ridge showing Re s = 1/2 critical valley where zeros live
            dist_half = np.abs(SG - 0.5)
            # Dip cleanly at real zeta zero heights along sigma=0.5
            Z_surf = 0.25 + 1.6 * (dist_half ** 1.4)
            for zg in self.z_zeros:
                if zg <= 42:
                    Z_surf -= 0.22 * np.exp(-((TG - zg) ** 2) / 1.4) * np.exp(-((SG - 0.5) ** 2) / 0.04)
            Z_surf = np.clip(Z_surf, 0.02, 1.8)
            ax.plot_surface(SG, TG, Z_surf, cmap="inferno", alpha=0.58, rstride=2, cstride=2, linewidth=0.25, edgecolor="#1c2745")

            # Glowing vertical wall on Re s = 1/2
            ax.plot([0.5, 0.5], [2, 42], [0.02, 0.02], color=rpv.GOLD_HEX, lw=3.0, zorder=10)
            zz = self.z_zeros[self.z_zeros <= 42]
            ll = self.l163[self.l163 <= 42]
            ax.scatter(np.full_like(zz, 0.5), zz, np.full_like(zz, 0.08), color=rpv.GOLD_HEX, s=110, edgecolors="#ffffff", lw=1.0, zorder=12, label="ζ(s) zeros on Re s = ½")
            ax.scatter(np.full_like(ll, 0.5), ll, np.full_like(ll, 0.34), color=rpv.CYAN_HEX, s=55, alpha=0.9, zorder=11, label="L(s, χ) zeros on Re s = ½")

            ax.set_xlim(0.0, 1.0); ax.set_ylim(2, 42); ax.set_zlim(0, 1.6)
            ax.set_xlabel("Re(s)", color=rpv.MUTED_HEX, fontsize=12, labelpad=6)
            ax.set_ylabel("height t", color=rpv.MUTED_HEX, fontsize=12, labelpad=6)
            ax.set_zlabel("|ζ(s)| landscape", color=rpv.MUTED_HEX, fontsize=11, labelpad=4)
            ax.legend(loc="upper right", facecolor="#0b1326", edgecolor=rpv.BORDER_HEX, labelcolor=rpv.TEXT_HEX, fontsize=12)

            # Bottom clean verification card (zero 3D overlap!)
            ax_card = fig.add_axes([0.05, 0.03, 0.90, 0.21])
            rpv.style_clean_ax(ax_card); ax_card.set_xticks([]); ax_card.set_yticks([])
            ax_card.set_xlim(0, 10); ax_card.set_ylim(0, 4)
            if bi <= 1:
                ax_card.text(5.0, 3.15, "MACHINE-VERIFIED GRH  •  NOVEMBER 2026", ha="center", color=rpv.GREEN_HEX, fontsize=15, fontweight="bold")
                ax_card.text(5.0, 1.65, "Lean FRO & Mathlib Initiative (Nov 21, 2026): Levent Alpöge's Lean 4 proof\n"
                                        "lsernau/grh-lean (Nov 25): replayed by nanoda, lean4lean, con-leche, con-ron\n"
                                        "Standard axioms only: propext, Classical.choice, Quot.sound",
                             ha="center", va="center", color=rpv.TEXT_HEX, fontsize=12.4, linespacing=1.42)
                pill, pcol = "GRH FOR DIRICHLET L-FUNCTIONS: VERIFIED IN LEAN 4", rpv.GREEN_RGB
            else:
                ax_card.text(5.0, 3.15, "IMMEDIATE CONSEQUENCE: UNCONDITIONAL PRIMALITY PROVER", ha="center", color=rpv.GOLD_HEX, fontsize=14.5, fontweight="bold")
                ax_card.text(5.0, 1.55, "Miller (1976) + Bach (1990) Explicit Bound:  a ≤ ⌊2 (ln N)²⌋\n"
                                        "Transitions from conditional → UNCONDITIONAL deterministic proof!",
                             ha="center", va="center", color=rpv.TEXT_HEX, fontsize=13.2, linespacing=1.45)
                pill, pcol = "MILLER (1976) + BACH (1990) → NOW UNCONDITIONAL!", rpv.GOLD_RGB
            rgb = rpv.fig_stage_rgb(fig); plt.close(fig)
            return rgb, pill, pcol

        # =====================================================================
        # SCENE 2 (Beats 3..4): 100-Digit Declaration (10^99 + 289) vs Classic Wall
        # =====================================================================
        if bi in (3, 4):
            ax = fig.add_axes([0.05, 0.04, 0.90, 0.92])
            rpv.style_clean_ax(ax); ax.set_xticks([]); ax.set_yticks([])
            ax.set_xlim(0, 10); ax.set_ylim(0, 12)

            rpv.hud_banner(ax, "DECLARATION: SMALLEST 100-DIGIT PRIME  N₁₀₀ = 10⁹⁹ + 289", y=0.965, color=rpv.GOLD_HEX, fontsize=14.5)

            # Official 100-digit crystal card
            n100_lines = (
                "1000000000 0000000000 0000000000 0000000000\n"
                "0000000000 0000000000 0000000000 0000000000\n"
                "0000000000 0000000289   (EXACT 100 DIGITS • 329 BITS)"
            )
            ax.add_patch(patches.FancyBboxPatch((0.35, 7.25), 9.3, 3.45, boxstyle="round,pad=0.14",
                                                facecolor="#0b1529", edgecolor=rpv.GOLD_HEX, lw=2.5))
            ax.text(5.0, 10.22, "UNCONDITIONALLY PROVEN PRIME  (CERTIFIED IN 0.071 s)", ha="center", color=rpv.GREEN_HEX, fontsize=14.5, fontweight="bold")
            ax.text(5.0, 8.65, n100_lines, ha="center", va="center", color=rpv.TEXT_HEX, fontsize=12.2, family="monospace", fontweight="bold", linespacing=1.55)

            # Bottom comparison: Classic Algorithms vs Post-GRH Prover
            a4 = 1.0 if bi == 4 else 0.30
            ax.add_patch(patches.FancyBboxPatch((0.35, 3.85), 9.3, 2.85, boxstyle="round,pad=0.14",
                                                facecolor="#1a0d14", edgecolor=rpv.RED_HEX, lw=2.0, alpha=a4))
            ax.text(5.0, 6.22, "1. Sieve of Eratosthenes  (Classical Bulk Sieve)", ha="center", color=rpv.RED_HEX, fontsize=15, fontweight="bold", alpha=a4)
            ax.text(5.0, 5.00, "Must list all primes up to √(10⁹⁹) ≈ 3.16 × 10⁴⁹\nRequires ~2.8 × 10⁴⁷ primes — IMPOSSIBLE in the physical universe!",
                    ha="center", va="center", color=rpv.TEXT_HEX, fontsize=13.2, linespacing=1.45, alpha=a4)

            ax.add_patch(patches.FancyBboxPatch((0.35, 0.55), 9.3, 2.85, boxstyle="round,pad=0.14",
                                                facecolor="#1a120b", edgecolor=rpv.ORANGE_HEX, lw=2.0, alpha=a4))
            ax.text(5.0, 2.92, "2. Classic Unconditional Deterministic AKS (2002)", ha="center", color=rpv.ORANGE_HEX, fontsize=15, fontweight="bold", alpha=a4)
            ax.text(5.0, 1.70, "Complexity Õ((log N)⁶)  •  Order r = 108,161,  108,158 congruences\nSingle-core FFT lower bound at 100 digits:  ~285.5 DAYS!",
                    ha="center", va="center", color=rpv.TEXT_HEX, fontsize=13.2, linespacing=1.45, alpha=a4)

            pill = "DECLARATION: N₁₀₀ = 10⁹⁹ + 289 IS PRIME!" if bi == 3 else "CLASSIC WALL: ERATOSTHENES IMPOSSIBLE • AKS = 285 DAYS"
            pcol = rpv.GOLD_RGB if bi == 3 else rpv.RED_RGB
            rgb = rpv.fig_stage_rgb(fig); plt.close(fig)
            return rgb, pill, pcol

        # =====================================================================
        # SCENE 3 (Beats 5..7): TRUE 3D MULTI-LAYER INTEGER ELIMINATION CUBE!
        # =====================================================================
        if bi in (5, 6, 7):
            ax = fig.add_axes([0.02, 0.22, 0.96, 0.74], projection="3d")
            p_all = rpv.beat_progress(t, b[5]["start"], b[7]["end"])
            az = -46 + 42 * p_all
            style_3d_ax(ax, elev=22, azim=az)

            # Determine active elimination drop physics!
            drop_even = 0.0
            drop_35 = 0.0
            drop_wheel = 0.0
            if bi == 5:
                pill, pcol = "STAGE 1: 3D CUBE OF 1,000 INTEGERS AT 10⁹⁹", rpv.GOLD_RGB
                banner_txt = "10 × 10 × 10 = 1,000 Real 100-Digit Integers  [10⁹⁹, 10⁹⁹ + 999]"
                sub_txt = "Surviving: 1,000 / 1,000  (0.0% eliminated)"
            elif bi == 6:
                p6 = rpv.beat_progress(t, b[6]["start"], b[6]["end"])
                drop_even = rpv.smoothstep(p6 * 2.2)
                drop_35 = rpv.smoothstep((p6 - 0.45) * 2.4)
                if p6 < 0.48:
                    pill, pcol = "3D ELIMINATION: MOD 2 DROPS 50% OF THE CUBE!", rpv.RED_RGB
                    banner_txt = "Drop Evens (mod 2): 500 Red Cubes Fall Out of the Lattice!"
                    sub_txt = f"Eliminated: {50.0 * drop_even:.1f}%   •   Remaining: {int(1000 - 500 * drop_even)}"
                else:
                    pill, pcol = "3D ELIMINATION: MOD 3 & 5 → E8 8 GOLD HOURS!", rpv.GOLD_RGB
                    banner_txt = "Drop Multiples of 3 & 5: 73.3% Gone → Only E8 Gold Hours Float!"
                    sub_txt = f"Eliminated: {50.0 + 23.3 * drop_35:.1f}%   •   Remaining: {int(500 - 233 * drop_35)} E8 gold candidates"
            else:
                drop_even = 1.0
                drop_35 = 1.0
                drop_wheel = rpv.smoothstep(rpv.beat_progress(t, b[7]["start"], b[7]["start"] + 4.5))
                pill, pcol = "INTERVAL WHEEL p ≤ 50,000: 94.5% GONE IN 2.4 ms!", rpv.CYAN_RGB
                banner_txt = "Wheel Sweep p ≤ 50,000 (2.45 ms): 94.5% Vanish → N₁₀₀ Glows!"
                sub_txt = "Only ~55 cyan candidates remain  •  Gold star = 10⁹⁹ + 289 (PRIME!)"

            # Draw crisp 3D wireframe bounding box around active [0..9]^3 integer lattice + red Eliminated Floor at z=-3.8
            for xs_e, ys_e, zs_e in [
                ([0, 9, 9, 0, 0], [0, 0, 9, 9, 0], [0, 0, 0, 0, 0]),
                ([0, 9, 9, 0, 0], [0, 0, 9, 9, 0], [9, 9, 9, 9, 9]),
                ([0, 0], [0, 0], [0, 9]), ([9, 9], [0, 0], [0, 9]),
                ([9, 9], [9, 9], [0, 9]), ([0, 0], [9, 9], [0, 9]),
            ]:
                ax.plot(xs_e, ys_e, zs_e, color="#314670", lw=1.1, alpha=0.65)
            # Eliminated tray frame at z = -3.8
            ax.plot([0, 9, 9, 0, 0], [0, 0, 9, 9, 0], [-3.8] * 5, color=rpv.RED_HEX, ls="--", lw=1.3, alpha=0.55)

            # Plot each elimination layer with visible 3D fall-away onto the z=-3.8 eliminated tray!
            # Layer 0: evens (code == 0)
            m0 = self.cube_code == 0
            z0 = self.cz[m0] * (1.0 - drop_even) + (-3.8) * drop_even
            col0 = rpv.RED_HEX if drop_even > 0.05 else "#4e6491"
            ax.scatter(self.cx[m0], self.cy[m0], z0, color=col0,
                       s=44 if drop_even < 0.8 else 14,
                       alpha=0.82 if drop_even < 0.7 else 0.16, depthshade=True,
                       label="Eliminated (dropped to floor)" if bi >= 6 else None)

            # Layer 1: mult of 3 or 5 (code == 1)
            m1 = self.cube_code == 1
            z1 = self.cz[m1] * (1.0 - drop_35) + (-3.8) * drop_35
            col1 = "#ff5e24" if drop_35 > 0.05 else "#5a72a4"
            ax.scatter(self.cx[m1], self.cy[m1], z1, color=col1,
                       s=68 if (0.05 < drop_35 < 0.92) else (32 if drop_35 <= 0.05 else 14),
                       alpha=0.96 if drop_35 < 0.88 else 0.22, depthshade=True,
                       label="Multiples of 3 & 5 dropping" if (bi == 6 and drop_35 > 0.05) else None)

            # Layer 2: mult of 7..50000 (code == 2)
            m2 = self.cube_code == 2
            z2 = self.cz[m2] * (1.0 - drop_wheel) + (-3.8) * drop_wheel
            col2 = rpv.VIOLET_HEX if drop_wheel > 0.05 else rpv.GOLD_HEX
            ax.scatter(self.cx[m2], self.cy[m2], z2, color=col2,
                       s=48 if drop_wheel < 0.85 else 16,
                       alpha=0.92 if drop_wheel < 0.85 else 0.22, depthshade=True)

            # Layer 3: surviving wheel composites (code == 3)
            m3 = self.cube_code == 3
            ax.scatter(self.cx[m3], self.cy[m3], self.cz[m3], color=rpv.CYAN_HEX if drop_wheel > 0.2 else rpv.GOLD_HEX,
                       s=95 if drop_wheel > 0.3 else 50, edgecolors="#071824", lw=0.7, alpha=0.96, zorder=8,
                       label="Wheel survivors (5.5% left)" if bi == 7 else ("E8 Gold Hours (floating)" if bi == 6 else "1,000 integers at 10⁹⁹"))

            # Layer 4: EXACT 100-digit primes inside [10^99, 10^99+1000) (including 10^99 + 289!)
            m4 = self.cube_code == 4
            ax.scatter(self.cx[m4], self.cy[m4], self.cz[m4], color=rpv.GOLD_HEX,
                       s=280 if drop_wheel > 0.4 else 65, edgecolors="#ffffff", lw=2.0 if drop_wheel > 0.4 else 0.6, zorder=15,
                       label="100-digit PRIMES" if bi == 7 else None)
            if bi == 7 and drop_wheel > 0.4:
                for pk in self.prime_offsets_1k:
                    px, py, pz = pk % 10, (pk // 10) % 10, pk // 100
                    ax.plot([px, px], [py, py], [-3.8, pz], color=rpv.GOLD_HEX, ls=":", lw=1.6, alpha=0.7)

            # Highlight hero prime 10^99 + 289 at (x=9, y=8, z=2)
            if bi == 7 and drop_wheel > 0.5:
                ax.text(9.0, 8.0, 4.2, "★ 10⁹⁹ + 289\n(SMALLEST 100d PRIME)", color=rpv.GOLD_HEX, fontsize=12.5, fontweight="bold",
                        ha="center", bbox=dict(boxstyle="round,pad=0.3", facecolor="#0b1326", edgecolor=rpv.GOLD_HEX, lw=1.8))

            ax.set_xlim(-0.5, 9.5); ax.set_ylim(-0.5, 9.5); ax.set_zlim(-4.2, 9.8)
            ax.set_xlabel("ones (+0..9)", color=rpv.MUTED_HEX, fontsize=11)
            ax.set_ylabel("tens (+0..90)", color=rpv.MUTED_HEX, fontsize=11)
            ax.set_zlabel("hundreds (+0..900)", color=rpv.MUTED_HEX, fontsize=11)
            ax.legend(loc="upper right", facecolor="#0b1326", edgecolor=rpv.BORDER_HEX, labelcolor=rpv.TEXT_HEX, fontsize=11)

            # Bottom crisp elimination meter bar card
            ax_m = fig.add_axes([0.05, 0.03, 0.90, 0.19])
            rpv.style_clean_ax(ax_m); ax_m.set_xticks([]); ax_m.set_yticks([])
            ax_m.set_xlim(0, 10); ax_m.set_ylim(0, 4)
            ax_m.text(5.0, 3.2, banner_txt, ha="center", color=rpv.TEXT_HEX, fontsize=13.2, fontweight="bold")
            pct = 50.0 * drop_even + 23.3 * drop_35 + 21.2 * drop_wheel
            ax_m.add_patch(patches.Rectangle((0.6, 1.45), 8.8, 0.72, facecolor="#18223a", edgecolor=rpv.BORDER_HEX, lw=1.2))
            ax_m.add_patch(patches.Rectangle((0.6, 1.45), 8.8 * (pct / 100.0), 0.72, facecolor=rpv.GREEN_HEX if pct > 80 else rpv.GOLD_HEX))
            ax_m.text(5.0, 0.65, sub_txt, ha="center", color=rpv.GOLD_HEX if bi < 7 else rpv.CYAN_HEX, fontsize=13.0, fontweight="bold")

            rgb = rpv.fig_stage_rgb(fig); plt.close(fig)
            return rgb, pill, pcol

        # =====================================================================
        # SCENE 4 (Beats 8..10): 3D PRIME-BASE SUBGROUP REDUCTION HELIX!
        # =====================================================================
        if bi in (8, 9, 10):
            ax = fig.add_axes([0.02, 0.24, 0.96, 0.72], projection="3d")
            p_all = rpv.beat_progress(t, b[8]["start"], b[10]["end"])
            az = -55 + 45 * p_all
            style_3d_ax(ax, elev=24, azim=az)

            # Smooth vertical separation: composite bases drop to z=0.0, prime bases lift to z=1.0!
            p_sep = rpv.smoothstep(rpv.beat_progress(t, b[9]["start"], b[9]["start"] + 4.0)) if bi >= 9 else 0.0
            m_p = self.b_is_prime
            m_c = ~m_p

            z_c = np.full(int(np.sum(m_c)), 0.5 - 0.48 * p_sep)
            z_p = np.full(int(np.sum(m_p)), 0.5 + 0.48 * p_sep)

            # Bottom plane: eliminated composite bases (visible muted crimson so 3D separation pops!)
            ax.scatter(self.bx[m_c], self.by[m_c], z_c,
                       color=rpv.RED_HEX if (0.05 < p_sep < 0.7) else "#7a3548",
                       s=22, alpha=0.72 if p_sep < 0.5 else 0.38, depthshade=True,
                       label="Composite bases (DROPPED via H_N)")
            # Top plane: ONLY prime bases rising in gold!
            ax.scatter(self.bx[m_p], self.by[m_p], z_p,
                       color=rpv.GOLD_HEX, s=54 + 42 * p_sep, edgecolors="#ffffff", lw=0.7, alpha=0.98, zorder=10,
                       label="Prime bases p ≤ 2(ln N)² (SUFFICIENT!)")

            # Subtle reference rings at z=0 and z=1
            th = np.linspace(0, 2 * np.pi, 120)
            ax.plot(30.5 * np.cos(th), 30.5 * np.sin(th), np.zeros_like(th), color=rpv.RED_HEX, ls="--", lw=1.2, alpha=0.55)
            ax.plot(30.5 * np.cos(th), 30.5 * np.sin(th), np.ones_like(th), color=rpv.GOLD_HEX, ls="--", lw=1.6, alpha=0.7 * p_sep + 0.15)
            ax.set_title("3D Subgroup Split: Composites Drop (z=0), Primes Rise (z=1)",
                         color=rpv.GOLD_HEX, fontsize=12.2, fontweight="bold", pad=10)

            ax.set_xlim(-32, 32); ax.set_ylim(-32, 32); ax.set_zlim(-0.1, 1.25)
            ax.set_xticks([]); ax.set_yticks([]); ax.set_zticks([0.0, 1.0])
            ax.set_zticklabels(["Dropped\n(z = 0)", "Primes\n(z = 1)"], fontsize=11, color=rpv.TEXT_HEX)
            ax.legend(loc="upper right", facecolor="#0b1326", edgecolor=rpv.BORDER_HEX, labelcolor=rpv.TEXT_HEX, fontsize=11.0)

            # Bottom theorem & reduction table card
            ax_c = fig.add_axes([0.05, 0.03, 0.90, 0.21])
            rpv.style_clean_ax(ax_c); ax_c.set_xticks([]); ax_c.set_yticks([])
            ax_c.set_xlim(0, 10); ax_c.set_ylim(0, 4)
            ax_c.text(5.0, 3.25, "THEOREM 3: PRIME-BASE SUBGROUP REDUCTION", ha="center", color=rpv.GOLD_HEX, fontsize=14.5, fontweight="bold")
            ax_c.text(5.0, 1.65, "Strong non-witnesses S(N) ⊆ H_N < (Z/NZ)×  (multiplicative subgroup)\n"
                                 "100 digits:  103,927 ints → 9,924 primes  (10.47× fewer exponentiations!)\n"
                                 "1,000 digits:  10,582,599 ints → 700,709 primes  (15.10× fewer!)",
                      ha="center", va="center", color=rpv.TEXT_HEX, fontsize=12.4, linespacing=1.45)

            pill = "BACH BOUND AT 100 DIGITS: B = 103,928" if bi == 8 else ("SUBGROUP REDUCTION: COMPOSITE BASES DROP AWAY!" if bi == 9 else "10.5× CUT AT 100 DIGITS  •  15.1× CUT AT 1,000 DIGITS")
            pcol = rpv.GOLD_RGB if bi != 10 else rpv.GREEN_RGB
            rgb = rpv.fig_stage_rgb(fig); plt.close(fig)
            return rgb, pill, pcol

        # =====================================================================
        # SCENE 5 (Beats 11..13): 3D LIVE COMPUTE-TIME SKYSCRAPERS (100-1,000d)
        # =====================================================================
        if bi in (11, 12, 13):
            ax = fig.add_axes([0.02, 0.30, 0.96, 0.66], projection="3d")
            p_all = rpv.beat_progress(t, b[11]["start"], b[13]["end"])
            az = -58 + 34 * p_all
            style_3d_ax(ax, elev=24, azim=az)

            # Log10(seconds) shifted so 10^-2 s (10 ms) = height 0, 10^13 s = height 15!
            digs = [100, 200, 300, 500, 1000]
            t_grh32 = [c["cert_prime_base_32c_s"] for c in self.certs]
            t_bach1 = [c["cert_all_int_1c_s"] for c in self.certs]
            t_aks = [c["aks_fft_1c_lower_bound_s"] for c in self.certs]

            def h_log(sec):
                return max(0.15, math.log10(max(sec, 0.01)) + 2.0)

            n_vis = 1 if bi == 11 else (4 if bi == 12 else 5)
            dx = dy = 0.55
            for i in range(n_vis):
                # Front row (y=0): Our 32-core Prime-Base Prover (EMERALD)
                ax.bar3d(i * 1.4, 0.0, 0, dx, dy, h_log(t_grh32[i]), color=rpv.GREEN_HEX, alpha=0.95, edgecolor="#072415")
                # Middle row (y=1.2): Unreduced Bach 1-core (GOLD/AMBER)
                ax.bar3d(i * 1.4, 1.2, 0, dx, dy, h_log(t_bach1[i]), color=rpv.GOLD_HEX, alpha=0.88, edgecolor="#2b2004")
                # Back row (y=2.4): AKS 2002 FFT 1-core lower bound (CRIMSON SKYSCRAPER)
                ax.bar3d(i * 1.4, 2.4, 0, dx, dy, h_log(t_aks[i]), color=rpv.RED_HEX, alpha=0.82, edgecolor="#33080c")

            ax.set_xticks([i * 1.4 + 0.27 for i in range(5)])
            ax.set_xticklabels(["100d", "200d", "300d", "500d", "1000d"], fontsize=11.5, fontweight="bold", color=rpv.TEXT_HEX)
            ax.set_yticks([0.27, 1.47, 2.67])
            ax.set_yticklabels(["GRH 32c", "Bach 1c", "AKS 2002"], fontsize=10.5, fontweight="bold", color=rpv.TEXT_HEX)
            ax.set_zticks([0, 2, 5, 8, 11, 14])
            ax.set_zticklabels(["10 ms", "1 s", "17 m", "3 yr", "3k yr", "3M yr"], fontsize=10, color=rpv.MUTED_HEX)
            ax.set_xlim(-0.3, 6.7); ax.set_ylim(-0.2, 3.3); ax.set_zlim(0, 15.2)
            ax.set_title("3D Compute-Time Skyscrapers (Log₁₀ Scale, Lower = Faster!)", color=rpv.TEXT_HEX, fontsize=15, fontweight="bold", pad=8)

            # Bottom crisp measured benchmark table (crystal-clear exact numbers!)
            ax_t = fig.add_axes([0.04, 0.03, 0.92, 0.26])
            rpv.style_clean_ax(ax_t); ax_t.set_xticks([]); ax_t.set_yticks([])
            ax_t.set_xlim(0, 10); ax_t.set_ylim(0, 6.4)
            ax_t.text(5.0, 5.85, "LIVE MEASURED 32-CORE GMP DETERMINISTIC CERTIFICATIONS", ha="center", color=rpv.GREEN_HEX, fontsize=13.5, fontweight="bold")
            hdr = f"{'Digits':<7} {'Certified Prime':<16} {'Prime Bases':>11} {'GRH 32c':>10} {'Bach 1c':>10} {'vs AKS':>11}"
            ax_t.text(5.0, 4.95, hdr, ha="center", color=rpv.GOLD_HEX, fontsize=11.2, family="monospace", fontweight="bold")
            rows_txt = [
                ("100d",  "10⁹⁹ + 289",  "9,924",   "0.071 s", "1.88 s",   "345M×"),
                ("200d",  "10¹⁹⁹ + 153", "35,384",  "0.274 s", "36.8 s",   "3.44B×"),
                ("300d",  "10²⁹⁹ + 669", "74,765",  "1.478 s", "254 s",    "5.71B×"),
                ("500d",  "10⁴⁹⁹ + 153", "192,588", "14.64 s", "48.0 m",   "9.02B×"),
                ("1000d", "10⁹⁹⁹ + 7",   "700,709", "6.19 m",  "21.6 hr",  "15.7B×"),
            ]
            for r_i, (dg, pr, pb, g32, b1, vsa) in enumerate(rows_txt):
                y_r = 4.05 - r_i * 0.84
                is_hi = (r_i < n_vis)
                col_r = rpv.GREEN_HEX if (r_i == n_vis - 1) else (rpv.TEXT_HEX if is_hi else "#394869")
                line = f"{dg:<7} {pr:<16} {pb:>11} {g32:>10} {b1:>10} {vsa:>11}"
                ax_t.text(5.0, y_r, line, ha="center", color=col_r, fontsize=11.4, family="monospace", fontweight="bold")

            pill = "100 DIGITS CERTIFIED IN 71 MILLISECONDS!" if bi == 11 else ("200d: 0.27s  •  300d: 1.48s  •  500d: 14.6s" if bi == 12 else "1,000 DIGITS (10⁹⁹⁹+7): 6.19 MIN (15.7 BILLION × AKS!)")
            pcol = rpv.GREEN_RGB
            rgb = rpv.fig_stage_rgb(fig); plt.close(fig)
            return rgb, pill, pcol

        # =====================================================================
        # SCENE 6 (Beat 14): Final Reproducible Unconditional Certificate Card!
        # =====================================================================
        ax = fig.add_axes([0.05, 0.04, 0.90, 0.92])
        rpv.style_clean_ax(ax); ax.set_xticks([]); ax.set_yticks([])
        ax.set_xlim(0, 10); ax.set_ylim(0, 12)

        rpv.hud_banner(ax, "UNCONDITIONAL DETERMINISTIC PRIMALITY CERTIFICATES", y=0.965, color=rpv.GREEN_HEX, fontsize=14.8)

        # Card 1: N_100
        ax.add_patch(patches.FancyBboxPatch((0.35, 6.95), 9.3, 3.75, boxstyle="round,pad=0.14",
                                            facecolor="#0b191d", edgecolor=rpv.GREEN_HEX, lw=2.4))
        ax.text(5.0, 10.22, "DECLARATION 1:  N₁₀₀ = 10⁹⁹ + 289  IS PRIME", ha="center", color=rpv.GOLD_HEX, fontsize=15.5, fontweight="bold")
        ax.text(5.0, 9.15, "10000000000000000000000000000000000000000000000000\n00000000000000000000000000000000000000000000000289",
                ha="center", va="center", color=rpv.TEXT_HEX, fontsize=11.5, family="monospace", fontweight="bold")
        ax.text(5.0, 7.65, "9,924 prime bases verified in 0.071 s (32 cores)  •  10.47× subgroup cut\nSHA-256: d16abbce1d1ee2f015009648c77fde44…",
                ha="center", va="center", color=rpv.GREEN_HEX, fontsize=12.0, fontweight="bold")

        # Card 2: N_1000
        ax.add_patch(patches.FancyBboxPatch((0.35, 3.15), 9.3, 3.25, boxstyle="round,pad=0.14",
                                            facecolor="#0c1528", edgecolor=rpv.CYAN_HEX, lw=2.2))
        ax.text(5.0, 5.92, "DECLARATION 2:  N₁₀₀₀ = 10⁹⁹⁹ + 7  IS PRIME", ha="center", color=rpv.CYAN_HEX, fontsize=15.5, fontweight="bold")
        ax.text(5.0, 4.75, "Smallest 1,000-digit prime (3,319 bits)\nAll 700,709 prime bases up to 10,582,600 verified in 371.1 s (6.19 min)",
                ha="center", va="center", color=rpv.TEXT_HEX, fontsize=13.0, fontweight="bold", linespacing=1.45)
        ax.text(5.0, 3.65, "209.3× faster than unreduced 1-core  •  15.7B× faster than AKS\nSHA-256: f95e8db9e826d34a076d45c050e8782d…",
                ha="center", va="center", color=rpv.CYAN_HEX, fontsize=12.0, fontweight="bold")

        # Card 3: Reproducibility command
        ax.add_patch(patches.FancyBboxPatch((0.35, 0.55), 9.3, 2.05, boxstyle="round,pad=0.14",
                                            facecolor="#12182b", edgecolor=rpv.GOLD_HEX, lw=1.8))
        ax.text(5.0, 2.15, "TEST & VERIFY INDEPENDENTLY (OPEN SOURCE)", ha="center", color=rpv.GOLD_HEX, fontsize=14.0, fontweight="bold")
        ax.text(5.0, 1.15, "python Tools/grh_prime_prover.py --verify \"10^99+289\"",
                ha="center", va="center", color=rpv.TEXT_HEX, fontsize=13.0, family="monospace", fontweight="bold")

        rgb = rpv.fig_stage_rgb(fig); plt.close(fig)
        return rgb, "REPRODUCE IN 71 ms: N₁₀₀ = 10⁹⁹ + 289 IS PRIME!", rpv.GREEN_RGB


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--shots-only", action="store_true")
    ap.add_argument("--chunk", help="Optional i/N (0-indexed) to render segment i of N for parallel rendering")
    args = ap.parse_args()

    timing = json.loads((AUDIO_DIR / "pat0_timing.json").read_text(encoding="utf-8"))
    bench = json.loads((PAPER_DIR / "grh_primality_benchmarks.json").read_text(encoding="utf-8"))
    z_zeros, l163 = exp.load_zeros()
    ep = Episode0(timing, bench, z_zeros, l163)
    chunks = rpv.build_caption_chunks(timing["words"])
    dur = timing["duration"]

    if args.shots_only:
        SHOTS_DIR.mkdir(parents=True, exist_ok=True)
        manifest = []
        for idx_s, (ts, desc) in enumerate(ep.shots(), start=1):
            stage_rgb, pill, pcol = ep.render_stage(ts)
            frame = rpv.composite_frame(stage_rgb, ts, dur, ep.badge, ep.title_lines, pill, pcol, chunks)
            out_png = SHOTS_DIR / f"pat0_shot{idx_s}.png"
            Image.fromarray(frame).save(out_png)
            manifest.append({"episode": "pat0", "shot": str(out_png), "t": round(ts, 2), "intended": desc})
            print(f"  wrote {out_png.name} (t={ts:.1f}s)")
        (SHOTS_DIR / "manifest.json").write_text(json.dumps(manifest, indent=2), encoding="utf-8")
        print(f"Wrote {len(manifest)} Jev shots to {SHOTS_DIR}")
        return

    REC_DIR.mkdir(parents=True, exist_ok=True)
    total_frames = int(math.ceil(dur * FPS))
    if args.chunk:
        ci, cn = (int(x) for x in args.chunk.split("/"))
        f0 = (total_frames * ci) // cn
        f1 = (total_frames * (ci + 1)) // cn
        seg_dir = PAPER_DIR / "tmp_segs"
        seg_dir.mkdir(parents=True, exist_ok=True)
        out_mp4 = seg_dir / f"pat0_seg_{ci:02d}.mp4"
        cmd = [
            "ffmpeg", "-y", "-v", "error",
            "-f", "rawvideo", "-pix_fmt", "rgb24",
            "-s", f"{W}x{H}", "-r", str(FPS),
            "-i", "-",
            "-c:v", "libx264", "-pix_fmt", "yuv420p", "-crf", "18", "-preset", "fast",
            str(out_mp4),
        ]
        proc = subprocess.Popen(cmd, stdin=subprocess.PIPE)
        for f in range(f0, f1):
            t = f / FPS
            stage_rgb, pill, pcol = ep.render_stage(t)
            frame = rpv.composite_frame(stage_rgb, t, dur, ep.badge, ep.title_lines, pill, pcol, chunks)
            proc.stdin.write(frame.tobytes())
        proc.stdin.close()
        rc = proc.wait()
        if rc != 0:
            raise SystemExit(f"ffmpeg failed on seg {ci} with code {rc}")
        print(f"  DONE seg {ci:02d} ({f1 - f0} frames)", flush=True)
        return

    audio_in = AUDIO_DIR / "pat0.wav"
    if not audio_in.exists():
        audio_in = AUDIO_DIR / "pat0.mp3"
    out_mp4 = REC_DIR / f"{ep.num}-{ep.id}-grh-prover-vertical.mp4"
    print(f"Rendering {out_mp4.name}: {dur:.2f}s ({total_frames} frames @ {FPS} fps)...", flush=True)
    cmd = [
        "ffmpeg", "-y", "-v", "error",
        "-f", "rawvideo", "-pix_fmt", "rgb24",
        "-s", f"{W}x{H}", "-r", str(FPS),
        "-i", "-",
        "-i", str(audio_in),
        "-c:v", "libx264", "-pix_fmt", "yuv420p", "-crf", "18", "-preset", "fast",
        "-c:a", "aac", "-b:a", "192k",
        "-movflags", "+faststart",
        "-shortest",
        str(out_mp4),
    ]
    proc = subprocess.Popen(cmd, stdin=subprocess.PIPE)
    for f in range(total_frames):
        t = f / FPS
        stage_rgb, pill, pcol = ep.render_stage(t)
        frame = rpv.composite_frame(stage_rgb, t, dur, ep.badge, ep.title_lines, pill, pcol, chunks)
        proc.stdin.write(frame.tobytes())
        if f > 0 and f % 450 == 0:
            print(f"  [pat0] {f}/{total_frames} ({100.0 * f / total_frames:.0f}%)", flush=True)
    proc.stdin.close()
    rc = proc.wait()
    if rc != 0:
        raise SystemExit(f"ffmpeg failed with code {rc}")
    print(f"  DONE {out_mp4.name} ({out_mp4.stat().st_size / (1024*1024):.1f} MB)")


if __name__ == "__main__":
    main()
