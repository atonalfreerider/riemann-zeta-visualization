using UnityEngine;

/// <summary>
/// The segments on the claimed proof of the Riemann Hypothesis (grh1 … grh6; docs/experiments/grh-script.md). Four worlds,
/// each at its own origin far from the others, each set up by one action and then driven by eased parameters (exp:tw):
///   exp:grh:wobble   the note's weighted prime sum: the zeros' chain, the chart of its wobble, the two mirrors, the ghost
///                    zero, Schoenfeld's band and E8's eight hours (SacksGrhWobble.cs; parameters gw.*)
///   exp:grh:curve    y² = x³ + 1 over F_p: E8's clock sorting the primes, the hexagonal lattice and the circle of radius √p,
///                    the critical line wound onto it, the counts in their band, Frobenius raised to powers (SacksGrhCurve.cs;
///                    parameters gc.*)
///   exp:grh:stacks   Bombieri–Stepanov: a stack of √q rings on every point of the curve, the single pole at infinity, the
///                    count; the note's chain of theta lifts (SacksGrhStacks.cs; parameters gs.*)
///   exp:grh:spiral   the Sacks spiral with the note's weights on the prime powers up to X and its √X turns (SacksGrhSpiral.cs;
///                    parameters gp.*)
/// Every other exp:grh:VERB goes to the worlds in turn until one takes it. Callouts: exp:callgrh:WORLD/PART:… (GrhPoint).
/// </summary>
public partial class SacksSpiral
{
    // in the empty band between the E-construction panels (to ~55000) and E8's Lie world (62000): below 65536 positions resolve
    // to 1/256 of a unit (past 131072 only to 1/64, too coarse for the small rings)
    const float GrhWobbleOffset = 56500f, GrhCurveOffset = 58000f, GrhStackOffset = 59500f, GrhSpiralOffset = 60500f;

    public Vector3 GrhWobbleOrigin => Center + new Vector3(GrhWobbleOffset, 0f, 0f);
    public Vector3 GrhCurveOrigin => Center + new Vector3(GrhCurveOffset, 0f, 0f);
    public Vector3 GrhStackOrigin => Center + new Vector3(GrhStackOffset, 0f, 0f);
    public Vector3 GrhSpiralOrigin => Center + new Vector3(GrhSpiralOffset, 0f, 0f);

    /// <summary>exp:grh:VERB[:ARGS…] (the arguments already resolved for the frame's shape).</summary>
    public void GrhCommand(string verb, string[] args)
    {
        switch (verb)
        {
            case "wobble": GrhWobbleInit(); return;
            case "curve": GrhCurveInit(); return;
            case "stacks": GrhStacksInit(); return;
            case "spiral": GrhSpiralInit(); return;
        }

        if (GrhWobbleCommand(verb, args) || GrhCurveCommand(verb, args) || GrhStacksCommand(verb, args) || GrhSpiralCommand(verb, args)) return;
        Debug.LogWarning($"exp:grh: no world takes the verb '{verb}'");
    }

    /// <summary>A point for a callout, WORLD/PART (e.g. wobble/tip, curve/alpha, stacks/pole, spiral/n:97).</summary>
    public Vector3 GrhPoint(string what)
    {
        int k = what.IndexOf('/');
        string world = (k < 0 ? what : what.Substring(0, k)).ToLowerInvariant(), part = k < 0 ? "" : what.Substring(k + 1);
        return world switch
        {
            "wobble" => GrhWobblePoint(part),
            "curve" => GrhCurvePoint(part),
            "stacks" => GrhStacksPoint(part),
            "spiral" => GrhSpiralPoint(part),
            _ => Center,
        };
    }
}
