using UnityEngine;

// A placeholder for the Spiral world of the grh segments: delete this file when SacksGrhSpiral.cs implements these four methods.
public partial class SacksSpiral
{
    void GrhSpiralInit() => Debug.LogWarning("exp:grh: the spiral world is not built yet");
    bool GrhSpiralCommand(string verb, string[] args) => false;
    Vector3 GrhSpiralPoint(string part) => GrhSpiralOrigin;
}
