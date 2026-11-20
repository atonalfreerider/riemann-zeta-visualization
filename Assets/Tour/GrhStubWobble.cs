using UnityEngine;

// A placeholder for the Wobble world of the grh segments: delete this file when SacksGrhWobble.cs implements these four methods.
public partial class SacksSpiral
{
    void GrhWobbleInit() => Debug.LogWarning("exp:grh: the wobble world is not built yet");
    bool GrhWobbleCommand(string verb, string[] args) => false;
    Vector3 GrhWobblePoint(string part) => GrhWobbleOrigin;
}
