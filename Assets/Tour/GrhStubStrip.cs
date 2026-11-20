using UnityEngine;

// A placeholder for the Strip world of the grh segments: delete this file when SacksGrhStrip.cs implements these three methods.
public partial class SacksSpiral
{
    void GrhStripInit() => Debug.LogWarning("exp:grh: the strip world is not built yet");
    bool GrhStripCommand(string verb, string[] args) => false;
    Vector3 GrhStripPoint(string part) => GrhStripOrigin;
}
