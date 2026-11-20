using UnityEngine;

// A placeholder for the Curve world of the grh segments: delete this file when SacksGrhCurve.cs implements these four methods.
public partial class SacksSpiral
{
    void GrhCurveInit() => Debug.LogWarning("exp:grh: the curve world is not built yet");
    bool GrhCurveCommand(string verb, string[] args) => false;
    Vector3 GrhCurvePoint(string part) => GrhCurveOrigin;
}
