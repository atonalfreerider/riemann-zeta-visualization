using UnityEngine;

// A placeholder for the Stacks world of the grh segments: delete this file when SacksGrhStacks.cs implements these four methods.
public partial class SacksSpiral
{
    void GrhStacksInit() => Debug.LogWarning("exp:grh: the stacks world is not built yet");
    bool GrhStacksCommand(string verb, string[] args) => false;
    Vector3 GrhStacksPoint(string part) => GrhStackOrigin;
}
