# Online Publication & Launch Checklist

All publication artifacts are compiled, verified, and ready for immediate online release:

## 1. Publication Artifacts
- **Print-ready PDF (5 pages, 300-DPI figures):** `docs/paper/unconditional_grh_primality_100_to_1000_digits.pdf`
- **arXiv / LaTeX source:** `docs/paper/unconditional_grh_primality_100_to_1000_digits.tex`
- **Markdown manuscript:** `docs/paper/unconditional_grh_primality_100_to_1000_digits.md`
- **Standalone preprint web page:** `docs/paper/publication/index.html` (ready for GitHub Pages / Netlify / Cloudflare Pages)
- **Open-source verifier & benchmark suite:** `Tools/grh_prime_prover.py`
- **Measured benchmark dataset:** `docs/paper/grh_primality_benchmarks.json`
- **3D flagship vertical explainer video:** `Recordings/rhp-patterns-2026-11-29-vertical/60-pat0-grh-prover-vertical.mp4`

## 2. Recommended Online Publishing Order
1. **Push `main` to GitHub** (and enable GitHub Pages on `docs/` or publish `docs/paper/publication/index.html` so the preprint + PDF download link is live at a permanent URL).
2. **Optional Archival DOI (2 minutes):** Upload `unconditional_grh_primality_100_to_1000_digits.pdf`, `grh_primality_benchmarks.json`, and `grh_prime_prover.py` to **Zenodo** (or submit `.tex` + figures to **arXiv `math.NT` / `cs.CC`**) to mint a permanent citable DOI / arXiv ID.
3. **Post to Hacker News (`Show HN`):** Use `docs/paper/publication/hackernews_post.md` (link directly to the hosted preprint or PDF, and paste the prepared Author First Comment immediately).
4. **Post X Thread:** Use `docs/paper/publication/x_thread.md`, uploading `60-pat0-grh-prover-vertical.mp4` on Post 1, `fig1_certification_benchmarks.png` on Post 4, and the live preprint + GitHub links on Post 6.
