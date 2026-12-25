using IronWall;
using Leap;
using UnityEngine;

public class RightHandGKey : MonoBehaviour
{
    public LeapProvider leapProvider;
    [Range(0, 1)] public float grabThreshold = .8f;
    [Range(0, 1)] public float pinchThreshold = .8f;
    public bool debugLog;
    bool fists;

    void Awake()
    {
        if (!leapProvider) leapProvider = FindObjectOfType<LeapProvider>();
    }

    void Update()
    {
        var frame = Application.isFocused && leapProvider ? leapProvider.CurrentFrame : null;
        var left = frame?.GetHand(Chirality.Left);
        var right = frame?.GetHand(Chirality.Right);
        bool both = left != null && right != null &&
                    left.GrabStrength > grabThreshold && right.GrabStrength > grabThreshold;

        GestureInput.Click(GestureInput.Right, right != null && right.PinchStrength > pinchThreshold);
        if (both == fists) return;
        fists = both;
        GestureInput.Set(Key.G, both);
        if (!both) return;
        ViewStateManager.ToggleView();
        if (debugLog) Debug.Log("IronWall view " + ViewStateManager.CurrentView);
    }

    void OnApplicationFocus(bool focused) { if (!focused) Release(); }
    void OnDisable() => Release();

    void Release()
    {
        fists = false;
        GestureInput.Set(Key.G, false);
        GestureInput.Click(GestureInput.Right, false);
    }
}
