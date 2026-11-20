# The geometry of a claimed proof (grh1 … grh6)

Six short vertical videos (9:16, about a minute each) on the claim, posted on 20 November 2026 by Levent Alpöge, that he
and Claude have proved the Riemann Hypothesis and the Generalized Riemann Hypothesis. The note ("Remark", four pages) gives
no paper, only a Lean formalization in fourteen archive parts that, as of this writing, nobody outside the author's circle
has checked. The videos say so, keep the note's claims apart from established mathematics, and spend most of their time on
the established geometry the argument grows from and on what the primes would gain: error bars that are guaranteed.

Every number below was computed for these videos (Tools/grh_data.py; the checks are in the commit messages).

## grh1 · A claimed proof, and the square root it needs

1. On November twentieth, 2026, the mathematician Levent Alpöge posted a short note. He believes that he and Claude, an AI,
   have proved the Riemann Hypothesis, and the generalized one with it.
   *(home view: the Sacks spiral on its saddle, the master wave, the zeta trail rising; board: "a claimed proof")*
2. The proof is written in Lean, a language a computer can check line by line. So far nobody outside has checked it. So
   this is a claim. Here is the geometry behind it.
3. First, what it would pin down. Weigh every prime power n up to X by log p, times X over n, minus one, and add them up.
   *(the Sacks spiral, flat: the numbers up to X light, prime powers grow needles of their weight, tall near the centre,
   fading to nothing at X)*
4. The total is X log X, minus one plus Euler's gamma, times X, plus a wobble. The note works with exactly this sum.
5. The Riemann Hypothesis says the wobble never passes zero point zero four six times the square root of X. Counted from
   every prime up to a hundred million, it stays within about half of that.
   *(the wobble ÷ √X against log X, with the band ±0.0462)*
6. And the note's key line: to prove it, chain together about root X theta lifts, each standing in for a repeated root.
   Why a square root? That's the story of the next five videos.

## grh2 · The shadow over a finite field

1. The argument descends from a world where the Riemann Hypothesis is a theorem. Take the curve y squared equals x cubed
   plus one, and count its solutions mod a prime p.
2. Put each prime on E8's clock of thirty hours. On the gold hours eleven, seventeen, twenty-three and twenty-nine, the
   curve has exactly p plus one points. Every time.
3. On the hours one, seven, thirteen and nineteen it wobbles: p plus one, minus a. And a lives on the hexagonal lattice:
   the curve picks out one of the lattice points at distance root p from the centre, and a is twice its x.
4. For seven, the point sits at x equals minus two: a is minus four, and the curve has twelve points.
5. A point on the circle is never farther out than the circle. So the wobble is at most two root p: the Riemann
   Hypothesis for this curve, proved by Helmut Hasse in 1933.
   *(the counts p + 1 − a for every prime below a thousand, inside the band ±2√p; hours 11, 17, 23, 29 exactly on zero)*
6. Why call it the Riemann Hypothesis? Wind the critical line onto the circle of radius root p, one turn for every two pi
   over log p of height. The curve's zeta zeros all land on the two lattice points: on the line, repeating forever.
7. Over the field of p squared elements, p cubed, and on up, the point is raised to powers: on the circle it just turns.
   Off the circle it would spiral out, and the counts would burst their band.
8. Over the whole numbers there is no p to wind by: the line never closes, and the zeros never repeat. That is the gap the
   note claims to cross.

## grh3 · Stacks of root q rings

1. How do you prove a bound like that by counting? In 1969 Sergei Stepanov found a way with polynomials, and Enrico
   Bombieri turned it into a short proof for every curve: build a function that vanishes at every point of the curve but
   one.
2. Not just once. Bombieri's function is a perfect power, a root q-th power, so wherever it vanishes it vanishes root q
   times over: a stack of root q rings on every point.
   *(q = 49: the 47 points of the curve over the field of 49 elements besides the point at infinity, then 7 rings on each)*
3. On a closed curve a function has exactly as many zeros as poles, and this one has a single pole, at infinity, of order
   about q root q plus three q.
4. So the rings can't outnumber the pole: forty-seven stacks of seven make three hundred twenty-nine, against four hundred
   eighty-three. Divide by the height of a stack: at most q plus three root q points, seventy here. The truth is
   forty-eight.
5. With a hundred sixty-nine elements the stacks are thirteen rings tall, and the count allows at most two hundred eight
   points. The truth is one hundred ninety-two. The square root is the height of the stacks.
6. The height comes free with the field: raising to the power q fixes every point, and q is root q times root q.
7. Over the whole numbers there is nothing like it. Repeated roots are found with derivatives, and you can't
   differentiate a whole number. That is the wall the note goes around.

## grh4 · A chain of root X lifts (the note's claim)

1. Over the whole numbers the note makes its repeated roots another way, from theta lifts. This is the new idea, and it is
   exactly what the Lean files have to confirm.
2. A theta lift carries a symmetric object, an automorphic form, from one group of complex rotations to a bigger one. The
   note chains them: U of X zero, to U of X one, on up to U of X m.
3. Each lift wins one more order of vanishing: m lifts act like a root repeated m times.
4. For the weighted prime sum of length X, Claude suggested a chain root X long. The note adds: what else could it be?
5. Over a finite field, a sum of length q needed stacks of root q. Over the whole numbers, a sum of length X gets a chain
   of root X. The same square root.
6. On Sacks's spiral you can see the count: the numbers up to X wind around exactly root X times. Picture one lift for
   every turn.
7. The rest of the note's twenty-step timeline pays for the chain: the norms of the lifts, a seesaw of periods, an Iwasawa
   tower. If they hold, the stacks give the square root, and the square root is a prediction about the primes.

## grh5 · The zeros' chain: the prediction

1. Here is the prediction. The wobble is built from the zeta zeros: every zero above the axis adds an arrow, two over its
   size squared long, turning by gamma times log X.
2. Chain them, and as X grows the chain winds, like zeta's own chain with the roles swapped: zeta's chain turns whole
   numbers by the zeros' heights, this one turns the zeros by log X.
3. The tip's height is the wobble over root X. With ten thousand zeros it matches the count from the primes, all the way
   to a hundred million, so closely that the two curves can't be told apart.
4. On the line every arrow keeps its length, so the chain can never leave a disc as wide as all the lengths together: two
   plus gamma minus log four pi, about zero point zero four six.
5. Why is every length positive? Two symmetries act on the zeros: s to one minus s, a half turn about one half, and s to
   its mirror image. On the line both land on the same point, so rho times one minus rho is rho times its mirror: its size
   squared. The note leans on this kind of sign, from Guinand and Weil's explicit formula.
6. Now move one zero off the line, to three quarters. Its arrow grows like X to the one quarter and spirals out, and by the
   time X passes two hundred the wobble has broken out of its band. The Riemann Hypothesis says that never happens.
7. If the proof holds, the primes get guaranteed error bars: from 2657 on, the number of primes up to x stays within root x
   log x over eight pi of Gauss's li of x, and every stretch of twenty-two twenty-fifths root x log x holds a prime.

## grh6 · E8's clock, if the generalized hypothesis holds

1. The generalized hypothesis reaches past zeta, to the L-functions that sort the primes onto the eight gold hours of
   E8's clock.
2. Each hour gets one eighth of the primes. How evenly? Each hour's wobble is again a chain of turning arrows, one for every
   zero of eight L-functions.
3. If those zeros sit on the line, as the note claims, each hour's count stays within about root x log x of one eighth,
   forever.
4. And the zeros predict a bias you can see: the hours one and nineteen, where the squares of primes land, run behind the
   other six.
5. Proved, these would be guarantees. Until the Lean files are checked, they are what they have been for a hundred and
   sixty-seven years: predictions.
