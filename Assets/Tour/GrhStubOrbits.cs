using UnityEngine;

// A placeholder for the Orbits world of the grh segments: delete this file when SacksGrhOrbits.cs implements these three methods.
public partial class SacksSpiral
{
    void GrhOrbitsInit() => Debug.LogWarning("exp:grh: the orbits world is not built yet");
    bool GrhOrbitsCommand(string verb, string[] args) => false;
    Vector3 GrhOrbitsPoint(string part) => GrhOrbitsOrigin;
}
