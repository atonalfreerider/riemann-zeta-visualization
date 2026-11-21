![the Sacks spiral bent on its saddle, with the master wave of 10,000 zeta zeros spiking at the primes](docs/gifs/00-saddle.gif)

This is a Unity application for graphing the Riemann Zeta function along the critical strip at 1/2, and feeding the non-trivial Zeta Zero outputs into the Prime Counting function.

The Riemann Zeta function is given by:  
`ζ(x) = Σ 1 / n ^ s`

The Prime Counting function is approximated by Riemann's explicit formula:  
`ψ(x) = x − ln 2π − ½ ln(1 − x⁻²) − 4√x Σ (cos(γ log x) + 2γ sin(γ log x)) / (1 + 4γ²)`

An animation of the Zeta function is shown below. The Zeta curve spirals and intersects with the axis, resulting in Zeta Zeros (yellow dots). These values are fed into the Prime Counting function to the right. 

![the chain on its floor, with the dial t climbing the pole](docs/gifs/04-stage.gif)

When enough non-trivial Zeta Zero values are provided to the Prime Counting function, prime numbers can be inferred from the large verticle steps in the graph.

![the explicit formula with 300 zeros: the staircase steps up at every prime](docs/screenshots/07-staircase.png)

The Zeta function is a composite of line segments whose segment lengths are determined by the limit of the real component of `s`, and whose rotation values are determined by the limit of the imaginary component of `s`. In the animation below, each segment is graphed in a color-coded spiral to show how the values sum together. 

The plain series does not converge on the critical line, so the spiral alone never lands on ζ(s). The orange segment is the Euler–Maclaurin tail (`N^(1−s)/(s−1) + N^−s/2 + Bernoulli terms`, see `Assets/Math/ZetaMath.cs`) which closes the spiral onto the exact value to ~1e-13 — so the spiral now really does predict the zeros. The number of spiral segments grows with t (N ≈ t/2 + 4).

![the arrows of the chain, with the orange tail that closes it, diving into the centre at t = 14.13](docs/gifs/05-turn.gif)

There are other tools built into this animation to help break down and visualize how these mysterious functions work.

The app opens on the Sacks spiral bent on its saddle, with the master wave of 10,000 zeros riding it and the zeta
trail (with its chain of arrows at the tip) growing out of the centre. The camera starts close to the centre, pulls
back and orbits; drag or W A S D to orbit and change altitude, wheel or Q E to zoom, Shift + drag to move the centre.
A side menu tucked into the left edge (the arrow, **M** or **Tab**) switches views (Saddle, XY graph), toggles layers
(saddle / flat, master wave, trail, chain, numbers, the k², k(k+1) and k² + k + 41 curves, trail height), picks the
format (16:9 or 9:16), plays the tour or any chapter, and records the whole tour or a single chapter.

![the graph view opening close to the centre: the master wave of 10,000 zeros on the saddle, the zeta trail and its chain](img/home.png)

Keys: **M** menu · **T** start/stop the narrated tour · **N** next line · **F9** record · **P** switch 16:9 / 9:16 ·
**F** frame rate.

## The guided tour, chapter by chapter

A narrated, chaptered camera fly-through explains the whole machine from first principles. It renders in
9:16 for Shorts, with karaoke captions that highlight the spoken word. Run it with **Zeta ▸ Play Tour** in
the editor (or press **T** in Play mode); see [docs/TOUR.md](docs/TOUR.md) for recording, narration and the
scripting vocabulary, and [docs/narration-script.md](docs/narration-script.md) for every caption.

| | | |
|---|---|---|
| ![01-sieve](docs/gifs/01-sieve.gif) | ![01-sieve](docs/screenshots/01-sieve.png) | **1. The Prime Sieve.** A grid of 1–30 breaks open onto the Sacks spiral, drawn the way Robert Sacks first sketched it on a notepad, and only the 2 stays lit (gold). Every composite is made in order as p × m (p its smallest prime, nearer the centre): m white dots are counted, p copies the row up a level at a time, the copies slide along the spiral and only the final dot lands on p × m. Looking back from the landing, every number the product overshot gets an open circle and becomes the next prime, which joins the multipliers. |
| ![02-sacks](docs/gifs/02-sacks.gif) | ![02-sacks](docs/screenshots/02-sacks.png) | **2. The Sacks Spiral.** The whole Sacks spiral (to 1601, Euler's 40th prime) starts flat and bends over a saddle. The camera follows each route while its numbers are written along it: the squares n = k² (red), the neighbour products n = k(k + 1) (blue) and Euler's n = k² + k + 41 (green, 40 primes in a row). Then Robert Sacks's [product curves](https://numberspiral.com) n = k² + k + p, prime-rich when p is prime. |
| ![03-zeno](docs/gifs/03-zeno.gif) | ![03-zeno](docs/screenshots/03-zeno.png) | **3. Zeno's Chain.** Zeno's halving steps stop dead at 2; the gentler rule, one over the square root of the step number, never stops. The exponent one half is the key. |
| ![04-stage](docs/gifs/04-stage.gif) | ![04-stage](docs/screenshots/04-stage.png) | **4. The Stage.** A floor (the complex plane), a pole, and a dial t that bends every joint of the chain. |
| ![05-turn](docs/gifs/05-turn.gif) | ![05-turn](docs/screenshots/05-turn.png) | **5. Turn the Dial.** Lengths follow square roots, bends follow logarithms: each joint's turn t·log(n/(n−1)) is drawn from a dotted extension of the previous leg and keeps winding as t climbs. The spring of skipped arrows and the Euler–Maclaurin tail; at t = 14.13 the tip hits the centre, and the first 20 turns are stacked end to end (they add up to t·log 21). |
| ![06-waves](docs/gifs/06-waves.gif) | ![06-waves](docs/screenshots/06-waves.png) | **6. Collisions Become Waves.** A cosine with a γ dial, bent by a logarithm; each collision adds its own wave, and hundreds of them cancel into spikes on the primes, with fainter ones on the squares. |
| ![07-staircase](docs/gifs/07-staircase.gif) | ![07-staircase](docs/screenshots/07-staircase.png) | **7. The Staircase.** Riemann's explicit formula built one term at a time against the exact ψ(x): y = x, − ln 2π, the trivial zeros, then each zero's wave shown alone and poured in, until the steps land on the primes and prime powers. |
| ![08-key](docs/gifs/08-key.gif) | ![08-key](docs/screenshots/08-key.png) | **8. The Square-Root Key.** At exponent 0.9 the tip misses the centre (the miss distance and closest pass are drawn); on the strip the collisions sit on the ½ line; moved off it, the staircase wobbles away from the original, with the difference shown. |
| ![09-qrh](docs/gifs/09-qrh.gif) | ![09-qrh](docs/screenshots/09-qrh.png) | **9. 2026: A Wall at Seven Eighths.** OpenAI's AI-generated, Lean-checked claim that no collision strays past 7/8 (or below 1/8), its status, and the open gap where the hypothesis still lives. |
| ![10-outro](docs/gifs/10-outro.gif) | ![10-outro](docs/screenshots/10-outro.png) | **10. Written Into the Universe.** Straight back to the Sacks spiral on its saddle; the zeta trail rises from the centre, each collision sends its wave along the spiral, and the waves settle onto the saddle as one master wave that spikes at every prime (a picture, not a result). It ends on the graph view, ready to explore. |

## Man versus machine: two claimed proofs of the Generalized Riemann Hypothesis

On 20 November 2026, within hours of each other, two claimed proofs of the Generalized Riemann Hypothesis surfaced:
Levent Alpöge's four-page note, which credits Claude with much of the work and gives the proof only as Lean code, and
Alessandro Maria Masullo's 940-page manuscript "The Music of the Primes", nearly twelve years in the making and released
early. When these videos were made, neither had been checked by anyone outside its author's circle. Eight narrated vertical
videos (side menu ▸ **Experiments**, ids `grh1` … `grh8`) set the two roads side by side and keep each proof's claims apart
from established mathematics:

* **the formula both work with**, built term by term: the Sacks spiral wound out to X; a needle log p tall on every prime
  power (E8's clock shows why: each number a column of log p pieces); the note's weight X/n − 1; the needles flying into one
  column, the sum, beside the smooth part from zeta's pole; what is left, ÷ √X, as one gold point and then the gold curve,
  from the primes alone; zeta's own chain of arrows closing at its first zero; the explicit formula's chain of one arrow per
  zero; the tour's staircase fed one wave at a time; and the cyan curve, from zeros alone, closing in on the gold one,
  with the disc of radius 0.0462 that every zero on the line would keep it in;
* **Alpöge's road, with Claude**: E8's clock built from its roots, primes and composites on its arms; y² = x³ + 1 over
  F<sub>p</sub>, Frobenius on the hexagonal lattice and the critical line wound onto the circle of radius √p;
  Bombieri–Stepanov's stacks of √q rings built step by step (roots never outnumber the degree; a finite field as a 7-hour
  clock where c⁷ = c; Pascal's row 7 vanishing on it, so a sum of 7th powers is a 7th power; one ring per point, then 7)
  against a single pole; the note's chain of √X theta lifts, pictured link by link as our sketch of its words (E8's shells
  as a theta function, U(1) and U(2) as groups of rotations, each lift adding one block and, as the note claims, mimicking
  one order of multiplicity);
* **Masullo's road**: the primes as loops of length log p (E8's log p pieces, bent round), their combs of frequencies
  2πk/log p that meet only at 0, a test window on sizes up to T that only the primes below T can reach, and, a trace
  formula being the explicit formula's balance of gold and cyan, zeros seen through a strip that narrows onto the line;
* **where they part and meet**: a maximal curve's double zero over F<sub>121</sub>, the card of what the two share, and E8's
  eight hours under the generalized hypothesis;
* **the thread**: every episode comes back to the tour's open gap between ½ and the claimed wall at ⅞, where a zero would let
  π(x) − li(x) grow like x^β, and shows how its road would close it, with callbacks to the tour's staircase, sieve and
  Sacks spiral, discovery four's zeros off a line, and the race on E8's hours.

The first episode says aloud that "man versus machine" is the series' label, not the authors' (both are mathematicians,
one working with an AI), and that the videos were made with Claude; every episode carries the claims' status in small
print. The script, with every line checked, is [docs/experiments/grh-script.md](docs/experiments/grh-script.md); the
episodes are listed in [docs/TOUR.md](docs/TOUR.md).

## Games: numbers to take apart

Four games in the model lab, on the desktop, on a touch screen and in VR (side menu **M** ▸ **GAMES**, or the VR dock's
**Models** tab). They are for exploring: nothing is scored, timed or locked. **The number spiral**: touch any number on
the Sacks spiral and see what it is made of. **Building blocks**: split any number up to 1024 into its primes, one prime
at a time. **E8's clock**: every number up to 600 stands on E8's wheel as a stack of its prime factors; touch one and
its path back steps down the staircase to its primes, each landing named in exponent notation (360 = 2³ · 3² · 5,
180 = 2² · 3² · 5, …). It also shows E8's lattice shells (340 320 points on the desktop) with their divisor cubes.
**Zeta's chain**: drag t up and down (one finger on a touch screen, or pinch the t rail in VR) and watch ζ's chain wind
into vortices at each zero. Gold is always prime, deep red a prime squared, blue a pronic number k(k + 1), grey any
other composite. Every number unpacks as a marble fingerprint into its full volume and back (pull it apart by hand, or
**U**): each prime factor a container of marbles in a symmetric spiral, each exponent more rings round the container,
tilted into planes of their own (count the rings), the copies of each multiplication winding into spiral arms. In 3D
(**F**, the default in VR) every group of marbles is a spiral sphere pack. A vertical video walks through the marble
language, and each game has a narrated tutorial. See [docs/GAMES.md](docs/GAMES.md).

| | |
|---|---|
| ![The number spiral: 91 pulled apart](docs/games/spiral-91-pulled-apart.jpg) | ![E8's clock: 360 down the staircase](docs/games/e8-clock-360.jpg) |
| ![Building blocks: 360's full volume](docs/games/blocks-volume.jpg) | ![Marble fingerprints](docs/games/fingerprints.jpg) |

## Meta Quest 2 (VR, hands only)

The same visualization runs on a Quest 2 with hand tracking only: passthrough is the default backdrop, one touch
turns it into a blackout, and the whole tour (narrated, captioned) and every math view are driven with big icon buttons
you push with a finger. Pinch to move the model, pinch with both hands to scale and turn it, turn your left palm toward
your face for a quick menu. See [docs/VR.md](docs/VR.md) for building, installing and using it.

Thumbnails for the video are in [docs/thumbnail](docs/thumbnail).

## Guided tour, bloom and recording

Everything glows through a built-in-pipeline bloom (`Assets/Rendering`), and a narrated, chaptered
camera fly-through explains the spiral, the two complex planes (where the imaginary axis is), the
zeros, the explicit formula, why Re(s) = ½ matters, and the October 2026 OpenAI "quasi-Riemann
hypothesis" claim (zero-free for Re s > 7/8). See [docs/TOUR.md](docs/TOUR.md) for running,
recording and generating the ElevenLabs narration, and [docs/narration-script.md](docs/narration-script.md)
for the full captions.

Hold right mouse button for freelook  

References:  
https://medium.com/cantors-paradise/the-riemann-hypothesis-explained-fa01c1f75d3f  
https://en.wikipedia.org/wiki/Explicit_formulae_for_L-functions  
https://github.com/danielhutama/Riemann-Explicit-Formula-for-Primes  
3Blue1Brown:  
https://youtu.be/sD0NjbwqlYw  