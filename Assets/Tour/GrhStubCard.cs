using UnityEngine;

// A placeholder for the Card world of the grh segments: delete this file when SacksGrhCard.cs implements these three methods.
public partial class SacksSpiral
{
    void GrhCardInit() => Debug.LogWarning("exp:grh: the card world is not built yet");
    bool GrhCardCommand(string verb, string[] args) => false;
    Vector3 GrhCardPoint(string part) => GrhCardOrigin;
}
