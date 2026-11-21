# Man versus machine: two claimed proofs of the Generalized Riemann Hypothesis (grh1 … grh8)

Eight vertical videos (9:16, two to four minutes each). On 20 November 2026, within hours of each other, two
claimed proofs of the Generalized Riemann Hypothesis surfaced (neither document prints a date; the day and hours are the
PDFs' own timestamps):

* **Alpöge, with Claude** — Levent Alpöge's four-page note "Remark". Anthropic's own research page names him as one of its
  mathematicians, and the note credits Claude with much of the work (Claude "far outpaced me near the finish line") while
  he set the course from finite fields ("I guided us to the right situation"). The argument is given only as Lean code
  (fourteen archive parts); he writes that he presents it before having mastered much of the mathematics around it, and
  that the Lean should settle the parts where Claude is the expert. Its timeline runs from 6 October to 16 November 2026.
* **Masullo** — Alessandro Maria Masullo's "The Music of the Primes", 940 pages begun nearly twelve years ago as Brian
  Conrad's student at Stanford, released early on advice "in light of the current climate". He writes that the
  mathematics is complete and only writing remains; the introduction is unfinished, he and Conrad are aware of several
  glitches, a bridging section (§12.3) is empty, and the theorem that deduces GRH from the trace formula (Theorem 13.3.1.2)
  is blank, its deduction sketched in the introduction.

As of that day, as far as we know, neither had been checked by anyone outside its author's circle, and, unlike the first,
no press report or public posting of the second was found. "Man versus machine" is the series' label, not the authors':
both are mathematicians, one working with an AI, and neither text mentions the other. The first episode says so aloud,
with the disclosure that these videos were made with Claude, the AI one of them credits, from the company he works for,
and that Claude also helped read both texts; the small print on every episode repeats the status and the disclosure. Each
proof's claims are kept apart from established mathematics, and each author's claims are attributed to him.

The thread through every episode is the tour's own unknown space. Its chapter 9 ("A Wall at Seven Eighths") leaves the
band from ½ to ⅞ open, "where the hypothesis still lives"; a zero there at real part β would let π(x) − li(x) grow like
x^β. Each episode ties its piece back to how evenly the primes are spread and returns to that map (the world
exp:grh:gap): the gap open over the integers, already closed over finite fields, and swept shut, if either claim holds,
by the note's lifts or by Masullo's narrowing strip. The episodes also call back to the rest of the project: the tour's
staircase, sieve and Sacks spiral, discovery four's zeros off a line, and the race on E8's hours.

Each idea is built on screen from the tour's first principles before it is used. Zeta is a chain of arrows that closes at a
zero, the Sacks spiral is the number line wound up, the zeros' waves feed the prime staircase, and on E8's clock every
number stands on its hour's arm as a column of log p pieces. In grh2 the note's sum is assembled needle by needle on the
spiral, its smooth part (from zeta's pole) set beside it, and what is left becomes the gold curve; the cyan curve, from
zeros alone, closes in on it. In grh4 the √q rings are derived: roots never outnumber the degree, a finite field is a
clock where c⁷ = c, and Pascal's row 7 vanishes on it, so Bombieri's function is a seventh power. In grh5 the note's
chain is drawn as our sketch of its words: a theta function as a lattice count (E8's shells), unitary groups as rotations
(U(1), U(2)), and each lift adding one block and, as the note claims, mimicking one order of multiplicity.

Every number was computed for these videos (Tools/grh_data.py; the checks are in the commit messages). Every line was
checked by separate Claude sessions acting as verifier, skeptic and framing reviewer (claims, numbers, faithfulness to both
texts, fairness), and screened by Jev, an AI model from TypeSafe. No outside mathematician has reviewed the script.

## grh1 · Man versus machine
*two claimed proofs of the Generalized Riemann Hypothesis, one day*

1. On November twentieth, 2026, within hours of each other, two claimed proofs of the Generalized Riemann Hypothesis
   appeared. It says where the zeros of zeta and its cousins lie, and so how evenly the primes are spread.
2. One is a four-page note by Levent Alpöge, a mathematician at Anthropic, the company that makes Claude. He writes
   that he set the course and Claude, an AI, did much of the work, and that he presents it before mastering much of the
   mathematics around it. The argument itself, very long, he gives only as Lean code, for a computer to check step by
   step. Its rough timeline spans about six weeks, from October sixth to November sixteenth.
3. The other is 940 pages by Alessandro Masullo, begun nearly 12 years ago as Brian Conrad's student at Stanford, and
   released early on advice, he writes, because of the current climate. He says the mathematics is complete; the
   chapter meant to draw the conclusion still has placeholders.
4. As far as we know, neither has yet been checked by anyone outside its author's circle. So this is not a verdict, but
   a look at two very different roads toward the same summit.
5. Man versus machine is our label, not theirs: both authors are mathematicians, one working with an AI, and neither
   text mentions the other. And a disclosure: these videos were made with Claude, which is the AI that Alpöge credits,
   and comes from the company he works for. Claude also helped read both texts.
6. Here is the summit. If the hypothesis holds, every count of primes, however large, comes with a guaranteed error bar
   of square-root size, times a log. At 100 million, that bar is about 7,300 either side of Gauss's estimate. The true
   count is off by 754.
7. Alpöge's road starts in a finite field. Masullo's road pictures the primes as loops. Both work with one formula.

## grh2 · The same music
*the formula both proofs aim at, built from the primes and from the zeros*

1. Both claimed proofs work with one formula, the explicit formula, which ties the primes to zeta's zeros. Start with
   the primes, on the Sacks spiral: the number line wound up, each number n at distance root n from the centre, one
   turn for every square. Wind it up to X, here 100. The primes are gold; their powers, orange.
2. Every number also has a signature on E8's clock of 30 hours. It stands on the arm of its remainder after dividing by
   30, as a column log n tall: one piece, log p long, for each prime factor. Seven is one piece. Eight is three pieces
   of log 2. Six is a log 2 and a log 3.
3. The formula gives every prime power one such piece: a needle log p tall. Four and eight stand as tall as two; nine
   as tall as three. Six mixes two primes, and gets no needle.
4. Alpöge's note then reweights the needles, to smooth the count: each is multiplied by one less than X over n. Near
   the centre the needles grow; out toward X, the end of the spiral, they shrink to nothing. Two now stands log 2 times
   49: about 34.
5. Now add them up. One by one, the 35 needles fly onto a single column, end to end: 304.5.
6. The explicit formula also has a smooth part, from zeta's pole at one, not from any zero: X log X − (1 + γ)X. Here
   that is 302.8, the white column. The needles miss it by only 1.72: a fixed log 2π, 1.84, and a wobble of −0.12.
7. Divide the wobble by root X, 10 here: −0.012. That is one gold point. Do the same for every X up to 100 million, and
   the points trace the gold curve: the primes' wobble, in units of root X, counted from the primes alone.
8. Now the zeros. In the tour, zeta was a chain of arrows, one for every whole number n, each turned by t times log n,
   with a tail standing in for the arrows past a point. Raise t, the height, and at 14.13 the chain closes: its end
   lands exactly on zero. That is the first zero.
9. The explicit formula swaps the roles: one arrow for every zero above the axis, about two over its height squared
   long, turned by its height times log X. As X grows, every arrow turns.
10. The tour built the same formula as a staircase that climbs by the plain needles, log p at every prime power: start
    from a straight line, lower it by the same log 2π, then pour in one zero's wave at a time, and the steps sharpen
    with every wave.
11. The note's weights smooth that staircase. Chain the zeros' arrows, and the height of the tip traces the cyan curve,
    made from zeros alone, never a prime. One zero gives a rough wave; 10 come close; with 10,000, cyan lies right on
    gold, all the way to 100 million.
12. So the zeros know exactly how the primes stray. Every zero found so far sits on one line, real part one half: the
    critical line. If every zero does, each arrow keeps its length, so the chain can never reach past all its arrows
    laid end to end: a disc of radius 0.0462. Then the wobble never passes that radius times root X: a square-root error
    bar.
13. Move the first zero off the line, to real part three quarters, and its arrow grows like X to the one quarter: the
    chain breaks out just after X passes 200.
14. That zero would sit in the gap the tour left open: between one half and seven eighths, where an October claim put a
    wall no zero can pass. Around 100 million, it alone would swing the count of primes by up to 7,700 either way: more
    than the whole square-root bar.
15. Both claimed proofs say the gap is empty, by different roads. Alpöge's note works on the primes' side, the gold,
    with a chain of lifts, root X long. Masullo's paper keeps the primes' side exact, and claims the zeros' side can be
    watched through a strip as thin as you like around the line.

## grh3 · Alpöge's road, 1: a finite field
*where the hypothesis is already a theorem*

1. Alpöge's road starts in a world where the gap is already closed: a finite field. Take the curve y squared equals x
   cubed plus one, and count its points mod a prime p, plus one point at infinity. Like a count of primes, it has an
   average, p plus one, and a wobble.
2. To sort the primes, the tour used E8's clock. E8's 240 roots sit in eight rings of 30; one symmetry, c, turns them
   by one hour, so the clock has 30 hours. Eight of them, the ones sharing no factor with 30, are gold.
3. Drop every number at its hour, its remainder after dividing by 30. Past five, every prime lands on a gold arm: 7,
   37, 67, 97. 6, 36 and 66 sit off them. A composite reaches a gold arm only as a product of gold-arm primes, like 49,
   7 times 7, on hour 19.
4. Now keep only the primes, each on its hour's arm, farther out as p grows. For our curve the hour mod three decides
   the kind of count: on the hours 11, 17, 23 and 29, two past a multiple of three, the curve has exactly p plus one
   points.
5. On the hours 1, 7, 13 and 19 it wobbles: p plus one, minus a. And a comes from the hexagonal lattice: the curve
   picks out a lattice point at distance root p from the centre, the radius where p sits on the Sacks spiral, and a is
   twice its shadow on the horizontal axis.
6. For seven, the point sits above −2: a is −4, and the curve has 12 points.
7. Its shadow on the axis can never fall outside the circle. So the wobble is at most two root p: a square-root error
   bar, the Riemann Hypothesis for this curve. Helmut Hasse proved it for every elliptic curve in the 1930s.
8. Wind the critical line onto the circle of radius root p, one turn for every two pi over log p of height: the curve's
   zeta zeros all land on the point and its mirror image. On the line, repeating forever.
9. Over the whole numbers there is no p to wind by: the line never closes, and the zeros fall into no repeating
   pattern.
10. And over the whole numbers, the gap is still open. Alpöge's road has to cross it. Masullo's, we'll see, needs the
    line never to close: he says his method cannot work where it does.

## grh4 · Alpöge's road, 2: stacks of root q rings
*Stepanov's method, as Bombieri wrote it, step by step*

1. How do you prove a square-root error bar by counting? In 1969 Sergei Stepanov found a way with polynomials, and
   Enrico Bombieri turned it into a short proof for every curve; Alpöge's note calls its argument a descendant of
   Stepanov's. Stepanov's method rests on a first principle: a polynomial can't have more roots than its degree.
2. x − x³ has degree three, and crosses zero three times: one ring on each root. x² − x⁴ crosses at −1 and 1, but in
   the middle it only touches zero: a double root, two rings stacked there. Four rings, degree four: count the rings,
   and you never pass the degree.
3. Bombieri makes the points he wants to count into roots, many times over. The points: the solutions of y squared
   equals x cubed plus one in a field of 49 elements. There are 47, drawn here round a circle, plus one point at
   infinity, in the middle.
4. The simplest finite field works like a clock, like E8's clock but with a prime number of hours. On a seven-hour
   clock, keep multiplying by three: three, two, six, four, five, one, and on the seventh power, back to three. Every
   hour does this: c⁷ = c. The field of 49 isn't a bigger clock: its numbers are pairs of hours, multiplied like
   complex numbers. There, c to the forty-ninth is c.
5. Bombieri builds his function from pieces, each a seventh power times a forty-ninth power, chosen so that if the
   forty-ninth powers changed nothing, the pieces would cancel exactly. At a counted point a forty-ninth power does
   change nothing, so there they cancel: his function is zero at all 47 points round the circle, one ring each.
6. And his function is a seventh power. On the seven-hour clock, (a + b)⁷ = a⁷ + b⁷: in Pascal's row seven every middle
   number is a multiple of seven, and on the clock they vanish.
7. 49 is seven times seven, so each piece is itself a seventh power, and on the clock a sum of seventh powers is one
   seventh power. A seventh power that vanishes, vanishes seven times over: each ring becomes a stack of seven. Root q:
   seven is root 49, the radius where 49 sits on the Sacks spiral.
8. Now count. A polynomial's degree caps its roots; here the cap is the order of the function's only pole, how fast it
   blows up at the point at infinity: at most 483 zeros, repeats included. 47 stacks of seven make 329. Divide the cap
   by seven and add the point at infinity: at most 70 points. The truth is 48.
9. With 169 elements the stacks are 13 rings tall, and the count allows at most 208 points; the truth is 192. This
   count bounds only from above, a little more loosely than Hasse; Bombieri's full proof sharpens it in ever larger
   fields. Either way, the square root is the height of the stacks.
10. The height comes free with the field: seven is the field's own prime. Over the whole numbers nothing like it is
    known. To find a repeated root you look where the graph lies flat, its derivative zero, and there's no good way to
    differentiate a whole number.
11. So over a finite field, counting closes the gap: the stacks hand over the square root for free. Over the whole
    numbers, nothing known hands the primes their square root, and that is the gap Alpöge's note claims to close.

## grh5 · Alpöge and Claude: a chain of root X lifts
*the step the note singles out, pictured link by link*

1. Over a finite field, the field hands out stacks of rings for free. Over the whole numbers it doesn't, so Alpöge's
   note claims another way to mimic them: a chain of theta lifts, the step the note singles out. Like every step, the
   Lean files have to confirm it.
2. Theta lifts are built from theta functions, which count the points of a lattice by size. E8's lattice, for example,
   has 240 points at the first size, its roots; 2,160 at the next; 6,720 at the third.
3. Each theta lift in the note's chain carries a function from one group of rotations to a bigger one. Recall the
   tour's chain of arrows: each arrow was turned by a rotation of the circle, and those turns are U of one. U of two
   turns two arrows together, trading length between them while the sum of their squares stays fixed. The note's
   groups, U of X nought, U of X one and so on, turn whole spaces this way. Those X's are spaces, not the X of the
   prime sum.
4. Here is our sketch of the chain, from the note's few lines on it, for episode two's prime sum. Each link is a group
   with highly symmetric functions on it, automorphic forms. On the first group, U of X nought, the note writes pi for
   a family of such forms.
5. To build the next link, a theta function of both groups at once, counting lattice points in a space built from the
   two, is paired with pi and summed over the smaller group. What comes out lives on a bigger group, U of X one: pi
   with a new block beside it, which the note calls mu one.
6. Each lift does it again: a bigger group, one more block. And each lift, the note says, mimics one more order of
   multiplicity. We draw that as one more ring on a stack beside the base, like Bombieri's rings: m lifts, m rings.
7. For the weighted prime sum of length X, the note says, Claude, the AI that also helped make these videos, suggested
   the chain's length: root X. It adds: what else could it be?
8. Over a finite field, counting points meant a sum over the field's q elements, and it needed stacks of root q. Over
   the whole numbers, the note's chain for the prime sum up to X is root X long: the same square root.
9. On Sacks's spiral the numbers up to X take exactly root X turns, since each turn ends on a square: a picture of the
   count, not of the lifts.
10. Around the chain, the note's rough timeline, which it says Claude compiled, lists much more: the norms of the lifts,
    a seesaw of periods, an Iwasawa tower. He warns that his summary of the parts where Claude is the expert may make no
    sense, and that the Lean should make everything clear.
11. By the note's own count, the lifts alone would stop at two thirds, which we read as a wall at two thirds, inside the
    gap. If all the rest holds, the wall reaches the line, and the primes get their square root.

## grh6 · Masullo's road, 1: primes as loops
*Masullo's orbits, and their combs*

1. Masullo's road starts between two dreams, one of Alain Connes and one of Christopher Deninger, which read the primes
   as loops. Under one flow that stretches every number, each prime p is a closed orbit of length log p: a picture, he
   says, that organizes his calculation but isn't logically needed.
2. Why length log p? On E8's clock each number stood as a column of log p pieces: eight is three pieces of log 2.
   Multiplying by p adds one piece, log p long. Bend that piece round into a loop, and you have Masullo's loop of p:
   going round the loop of two three times multiplies by eight.
3. On a loop, functions are built from waves that fit a whole number of times around. For the loop of p, their
   frequencies are spaced two pi over log p: a comb. The same comb holds the poles of p's factor in the Euler product:
   zeta written as one factor per prime, the tour's sieve as a formula.
4. Every prime has its comb, and two combs meet only at zero, because no whole-number relation ties the logs of two
   primes: that is unique factorization, so no power of two is ever a power of three. Two and three come close near
   height 109, where two to the nineteenth almost equals three to the twelfth: the Pythagorean comma. Close, never
   equal.
5. Masullo names this independence of the logarithms as a reason his method says yes for number fields. In a function
   field all the combs share one period, so they meet again and again, and vertical strips close up into annuli.
6. Now take a test signal that only sees sizes from one to T. Poisson summation turns the comb of p into the lengths
   log p, two log p, and so on, so the signal registers only the powers of p below T, and every larger prime
   contributes exactly zero.
7. Masullo's tool, orbital Schauder bases, new by his account, writes each prime's share of a trace in its own loop's
   waves, and, he argues, all but finitely many shares vanish. Open the window to 30, and what is left are the primes
   the tour's sieve found up to 30, and their powers.
8. So on the primes' side, each test signal sees an exact, finite list: nothing unknown there.
9. All the uncertainty sits with the zeros, in the gap, and that is where Masullo's strip comes in.

## grh7 · Masullo's road, 2: zeros seen through a strip
*a trace formula for every width*

1. A trace formula is a balance, like the explicit formula of episode two: on one side the primes, on the other the
   zeros. There, the gold curve from the primes and the cyan curve from the zeros came out the same.
2. Masullo's trace formula has the loops of the primes, plus a few fixed terms, on one side, and the zeros on the
   other. He measures functions with a norm that sees only a strip around the critical line, of half-width a.
3. Inside the strip, a zero shows up in the trace. Outside, evaluating there isn't even continuous, so the zero can't
   be seen. In his words, the zeros are victims of the topology.
4. The side of the primes doesn't depend on a, and the trace formula, he writes, holds for every width, however thin.
5. Now suppose a zero sat at three quarters. In a wide strip it is counted; in a narrow one it drops out, and the two
   sides could no longer balance. Everything rests on that claim: if the formula holds for every width, no zero can sit
   off the line.
6. On the tour's map, a strip of half-width three eighths spans the whole gap and its mirror image, from one eighth to
   seven eighths. Narrow it, and if the formula holds at every width, the gap is swept clean, all the way to the line,
   and the primes get their square root.
7. This project has watched zeros leave a line. In discovery four, the zeta functions of single families share
   Riemann's symmetry but have no Euler product, and by height 50 one of their zeros strays to 1.007. Symmetry alone is
   not enough; as far as anyone has checked, the functions that keep their zeros on the line are built from the primes,
   and Masullo's road runs through them, one prime at a time.
8. And the one half? He says it is forced by the measure: twisting by the square root of the size turns the
   multiplicative measure into the additive one. Weil's positivity criterion, a sign equivalent to the hypothesis,
   isn't used, his introduction says; a subsection of his last chapter, one he marks for correction, still names it for
   the final step, with the reference left blank.

## grh8 · Where they part, and where they meet
*and what the primes would gain*

1. In a finite field the critical line winds into a circle, and strips close up into rings. Alpöge's argument grows out
   of that world. Masullo's paper says its method cannot work there, because there the combs line up.
2. There, zeros can even collide. Over the field of p squared elements, for the primes on hours 11, 17, 23 and 29, our
   curve's two Frobenius points both land on minus p: a double zero. The curve is maximal: for 11, 144 points, 12².
3. Where would the one half come from? Alpöge's note looks to multiplicity: like the height of a stack, a chain of root
   X lifts. Masullo's pages look to the measure, and a strip that shrinks onto the line.
4. Where they meet: Weil's explicit formula, theta functions, Hecke characters, and the Riemann Hypothesis over finite
   fields, Weil's and Deligne's: a model for one, an analogy for the other. Their reach differs: Masullo claims every
   number field at once; Alpöge's note, the Generalized hypothesis, and with more time, he expects, the Extended one.
5. Where they stand: one is code a computer can check; as far as we know, nobody outside has yet confirmed it builds,
   or that its main theorem states the hypothesis, and no written proof has been released yet. The other is pages a
   person can read, not yet checked outside either; the deduction is only sketched, and the theorem that draws the
   conclusion is still blank.
6. If either holds, the gap the tour left open is empty, from seven eighths all the way down to one half. With only the
   claimed wall at seven eighths, the primes could stray like x to the seven eighths; on the line, the bar is about
   root x.
7. E8's clock again: past five, every prime sits on one of its eight gold hours. 7, 37, 67 and 97 all land on hour 7.
   So the primes run eight races: on each gold arm, a running count of the primes that land there.
8. If either proof holds, the primes get guaranteed square-root error bars on every hour of E8's clock, where this
   project raced them, here to 100 million. Until one is checked, they stay predictions, as the Riemann Hypothesis
   itself has been for 167 years.
9. The tour ended with one half still open, to humans and machines alike. Six weeks after the claimed wall at seven
   eighths, a mathematician, and a mathematician working with an AI, each claim to have closed it. The picture is
   yours: explore it.
