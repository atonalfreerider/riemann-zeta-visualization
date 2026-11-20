# Man versus machine: two claimed proofs of the Generalized Riemann Hypothesis (grh1 … grh8)

Eight short vertical videos (9:16, about a minute each). On 20 November 2026, within hours of each other, two claimed proofs
of the Generalized Riemann Hypothesis surfaced (neither document prints a date; the day and hours are the PDFs' own
timestamps):

* **the machine's side** — Levent Alpöge's four-page note "Remark". He is reported to work at Anthropic, which makes
  Claude, and the note credits Claude with much of the work ("Claude flew") while he set the course from finite fields
  ("I guided us to the right situation"). The proof is given only as Lean code (fourteen archive parts); an informal draft
  ran past 250 000 pages. He writes that he presents it before having mastered the mathematics around it.
* **the man's side** — Alessandro Maria Masullo's "The Music of the Primes", 940 pages written over about twelve years
  (begun as Brian Conrad's student at Stanford; nearly twelve, he writes), released early on advice "in light of the current climate". He writes
  that the mathematics is complete and only writing remains; the introduction is unfinished, he lists known glitches, a
  bridging section (§12.3) is empty, and the chapter that deduces GRH from the trace formula holds placeholders.

As of that day neither had been checked by anyone outside its author's circle, and no public record of the second was
found. "Man versus machine" is the series' frame; the narration names the roads by their authors, says once that the
machine's side is a human working with an AI, and says aloud in the first episode that these videos were made with Claude
(the small print on every episode says so too). Each proof's claims are kept apart from established mathematics.

Every number was computed for these videos (Tools/grh_data.py; the checks are in the commit messages). Every line was
checked by a verifier, a skeptic and a framing reviewer (claims, numbers, faithfulness to both texts, fairness) and screened
by Jev.

## grh1 · Man versus machine

1. On November twentieth, 2026, within hours of each other, two claimed proofs of the Generalized Riemann Hypothesis
   appeared. It says where the zeros of zeta and its cousins lie, and so how evenly the primes are spread.
2. One is a four-page note by Levent Alpöge, a mathematician at Anthropic, the company that makes Claude. He credits
   Claude, an AI, with much of the work, and says he hasn't yet mastered all of it himself. He gives the argument only as
   Lean code, which a computer can check step by step.
3. The other is nine hundred forty pages by Alessandro Masullo, nearly twelve years in the making, released early on advice, he
   writes, because of the current climate. He says the mathematics is complete; the chapter that draws the conclusion still
   has placeholders.
4. As far as we know, neither has yet been checked by anyone outside its author's circle. So this is not a verdict, but a
   look at two very different roads toward the same summit. One disclosure: these videos were made with Claude, the AI in
   one of the two stories.
5. Here is the summit. If the hypothesis holds, every count of primes, however large, comes with a guaranteed error bar of
   square-root size. At a billion, that bar is twenty-six thousand either side of Gauss's estimate. The true count is off
   by seventeen hundred.
6. Alpöge's road starts in a finite field. Masullo's road pictures the primes as loops. Both work with one formula.

## grh2 · The same music

1. Both proofs work with the explicit formula, which ties the primes to the zeros. Here it is in the form Alpöge's note
   uses: weigh every prime power n up to X by the natural log of p, times one less than X over n, and add them up.
2. The total is X log X, minus X times the sum of one and Euler's gamma, plus log two pi, plus a wobble, and a sliver that
   soon dies away.
3. Divided by root X, the wobble is built from the zeros: every zero above the axis adds an arrow, two over its size squared long if the
   zero is on the line, turning by its height times log X.
4. Chain them, and the height of the tip traces the wobble divided by root X. With ten thousand zeros it matches the sum over the primes,
   all the way to a hundred million, so closely the two curves can't be told apart.
5. On the line, every arrow keeps its length, so the chain never leaves a disc whose radius is all the lengths together:
   zero point zero four six two. Move the first zero to three quarters, and the chain breaks out just after X passes two
   hundred.
6. Both proofs claim that never happens, by different roads: Alpöge's works on the primes' side, with a chain of root X
   lifts; Masullo's keeps the primes' side and claims a zeros' side that sees only the line.

## grh3 · Alpöge and Claude, 1: a finite field

1. Alpöge's road starts where the hypothesis is already a theorem. Take the curve y squared equals x cubed plus one, and
   count its points mod a prime p, plus one point at infinity.
2. Put each prime on E8's clock of thirty hours. For this curve only the hour mod three matters: on the hours eleven,
   seventeen, twenty-three and twenty-nine, two past a multiple of three, the curve has exactly p plus one points.
3. On the hours one, seven, thirteen and nineteen it wobbles: p plus one, minus a. And a comes from the hexagonal
   lattice: the curve picks out a lattice point at distance root p from the centre, and a is twice its shadow on the
   horizontal axis.
4. For seven, the point sits above minus two: a is minus four, and the curve has twelve points.
5. Its shadow on the axis can never fall outside the circle. So the wobble is at most two root p: the Riemann
   Hypothesis for this curve. Helmut Hasse proved it for every elliptic curve, in the nineteen thirties.
6. Wind the critical line onto the circle of radius root p, one turn for every two pi over log p of height: the curve's
   zeta zeros all land on the point and its mirror image. On the line, repeating forever.
7. Over the whole numbers there is no p to wind by: the line never closes, and the zeros never fall into a repeating
   pattern. Alpöge's road has to cross that gap. Masullo's, we'll see, needs it: he says his method cannot work where the
   line closes.

## grh4 · Alpöge and Claude, 2: stacks of root q rings

1. How do you prove such a bound by counting? In 1969 Sergei Stepanov found a way with polynomials, and Enrico Bombieri
   turned it into a short proof for every curve: build a function that vanishes at every point we count but one.
2. Not just once. In a field of q elements, with q a square like forty-nine, Bombieri's function is a root q-th power, so
   wherever it vanishes it vanishes at least root q times over: a stack of root q rings on every point.
3. On the whole curve, infinity included, a function has exactly as many zeros as poles, each counted as often as it
   repeats. This one has a single pole, at infinity, of order at most q root q, plus three q, minus root q.
4. So the rings can't outnumber the pole: forty-seven stacks of seven make three hundred twenty-nine, against at most four
   hundred eighty-three. Divide by the height of a stack and add the point at infinity: at most seventy points. The truth
   is forty-eight.
5. With a hundred sixty-nine elements the stacks are thirteen rings tall, and the count allows at most two hundred eight
   points; the truth is one hundred ninety-two. This count bounds only from above, a little more loosely than Hasse;
   Bombieri's full proof sharpens it in ever larger fields. Either way, the square root is the height of the stacks.
6. The height comes free with the field: root q is a power of p, so a sum of root q-th powers is itself a root q-th power.
   Over the whole numbers nothing like it is known: a repeated root is where the graph lies flat, its derivative zero,
   and there's no good way to differentiate a whole number.

## grh5 · Alpöge and Claude, 3: a chain of root X lifts

1. Over the whole numbers, the note imitates repeated roots another way: with a chain of theta lifts. This is the step the
   note singles out, and like every other step, the Lean files have to confirm it.
2. A theta lift carries a highly symmetric function, an automorphic form, from one group to another, here groups of
   complex rotations. The note chains them: U of X nought, to U of X one, on up to U of X m. Those X's are spaces, not our number X.
3. In the note, each lift wins one more order of multiplicity: m lifts act like a root repeated m times.
4. For the weighted prime sum of length X, Claude suggested the chain's length: root X. The note adds: what else could it
   be?
5. Over a finite field, a sum of length q needed stacks of root q. Over the whole numbers, the note's chain for a sum of
   length X is root X long: the same square root.
6. On Sacks's spiral the numbers up to X take exactly root X turns, since each turn ends on a square: a picture of the
   count, not of the lifts.
7. Around the chain, the note's rough timeline, which it says Claude compiled, lists much more: the norms of the lifts, a
   seesaw of periods, an Iwasawa tower. By the note's own count the lifts alone would stop at two thirds, short of one
   half. If all the rest holds, it gets its square root.

## grh6 · Masullo, 1: primes as loops

1. Masullo's road starts between two dreams, one of Alain Connes and one of Christopher Deninger, which read the primes as
   loops. Under one flow that stretches every number, each prime p is a closed orbit of length log p.
2. On a loop, functions are built from waves that fit a whole number of times around. For the loop of p, their
   frequencies are spaced two pi over log p: a comb. The same comb holds the poles of p's factor in the Euler product.
3. Every prime has its comb, and two combs meet only at zero, because no whole-number relation ties the logs of two
   primes, like log two and log three. Two and three come close near height one hundred nine, where two to the nineteenth
   almost equals three to the twelfth: the Pythagorean comma. Close, never equal.
4. Masullo names this independence of the logarithms as a reason his method says yes for number fields. In a function
   field all the combs share one period, so they meet again and again, and vertical strips close up into annuli.
5. Now take a test signal that only sees sizes from one to T. On the loop of p it can only register if a power of p is
   below T: every larger prime contributes exactly zero. That is Poisson summation.
6. Masullo's tool, orbital Schauder bases, new by his account, writes each prime's share of a trace in its own loop's
   waves, and, he argues, all but finitely many shares vanish.

## grh7 · Masullo, 2: zeros seen through a strip

1. A trace formula has two sides: the loops of the primes, plus a few fixed terms, and the zeros. Masullo measures
   functions with a norm that sees only a strip of half-width a around the critical line.
2. Inside the strip, a zero shows up in the trace. Outside, evaluating there isn't even continuous, so the zero can't be
   seen. In his words, the zeros are victims of the topology.
3. The side of the primes doesn't depend on a, and the trace formula, he writes, holds for every width, however thin.
4. Now suppose a zero sat at three quarters. In a wide strip it is counted; in a narrow one it drops out, and the two
   sides could no longer balance. So, if every step holds, no zero can sit off the line.
5. And the one half? He says it is forced by the measure: twisting by the square root of the size turns the multiplicative
   measure into the additive one, along the diagonal.
6. Weil's positivity criterion isn't used, his introduction says. Weil showed the hypothesis is equivalent to a sign on
   test functions of a special, positive kind, and Masullo's trace formula excludes them. Yet his unfinished last chapter
   cites the criterion, by a reference left blank.

## grh8 · Where they part, and where they meet

1. In a finite field the critical line winds into a circle, and strips become annuli. Alpöge's proof grows out of that
   world. Masullo's paper says its method cannot work there.
2. There, zeros can even collide. Over the field of p squared elements, for the primes on hours eleven, seventeen,
   twenty-three and twenty-nine, our curve's two Frobenius points both land on minus p: a double zero. The curve is
   maximal: for eleven, one hundred forty-four points, twelve squared.
3. Where does the one half come from? For Alpöge, the note looks to multiplicity: like the height of a stack, a chain of
   root X lifts. For Masullo, from the measure, and a strip that shrinks onto the line.
4. Where they meet: Weil's explicit formula, theta functions, Hecke characters taken together, and the Riemann Hypothesis
   over finite fields, Weil's and Deligne's: a model for one, an analogy for the other.
5. Where they stand: one is code a computer can check; as far as we know, nobody outside has yet confirmed it builds, or
   that its main theorem really states the hypothesis. The other is pages a person can read, with the chapter that draws
   its conclusion still to be written.
6. If either holds, the primes get guaranteed square-root error bars, on every hour of E8's clock. Until then they stay predictions,
   as the Riemann Hypothesis itself has been for a hundred and sixty-seven years.
