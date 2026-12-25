using System.Collections;
using IronWall;
using Leap;
using UnityEngine;
using Mouse = UnityEngine.InputSystem.Mouse;

public class HandGestureTracker : MonoBehaviour
{
    public LeapProvider leapProvider;
    public Transform heroTransform;
    public Vector2 palmXRange = new Vector2(-.3f, .3f);
    public Vector2 palmYRange = new Vector2(0, .5f);
    public Vector2 palmZRange = new Vector2(.2f, .8f);
    public bool invertY = true, invertX;
    public bool enableAntiShake = true, enableMouseControl = true, debugLogPalmPos;
    public bool calibrateOnStart = true, overrideOriginalRange = true;
    public float calibrationDuration = 2f;
    [Range(0, 1)] public float grabThreshold = .8f;
    [Range(0, .2f)] public float borderMargin = .05f;
    [Range(.001f, .05f)] public float moveSpeedThreshold = .008f;

    Vector3? previous;
    bool calibrating;

    void Start()
    {
        if (!leapProvider) leapProvider = FindObjectOfType<LeapProvider>();
        if (calibrateOnStart) ManualCalibrate();
    }

    void OnDisable()
    {
        StopAllCoroutines();
        calibrating = false;
        Release();
    }

    void OnApplicationFocus(bool focused) { if (!focused) Release(); }

    void Release()
    {
        previous = null;
        GestureInput.Click(GestureInput.Left, false);
    }

    Hand LeftHand() => leapProvider ? leapProvider.CurrentFrame?.GetHand(Chirality.Left) : null;

    void Update()
    {
        var hand = LeftHand();
        var mouse = Mouse.current;
        if (!enableMouseControl || !Application.isFocused || hand == null || mouse == null)
        {
            Release();
            return;
        }

        Vector3 p = hand.PalmPosition;
        if (heroTransform) p = heroTransform.InverseTransformPoint(p);
        if (debugLogPalmPos) Debug.Log(p);
        float threshold = moveSpeedThreshold * Time.unscaledDeltaTime;
        if (!enableAntiShake || !previous.HasValue || (p - previous.Value).sqrMagnitude > threshold * threshold)
        {
            float x = CursorMap.Axis(p.x, palmXRange.x, palmXRange.y, borderMargin, invertX);
            float y = CursorMap.Axis(p.y, palmYRange.x, palmYRange.y, borderMargin, invertY);
            mouse.WarpCursorPosition(new Vector2(x * Screen.width, y * Screen.height));
            previous = p;
        }
        GestureInput.Click(GestureInput.Left, hand.GrabStrength > grabThreshold);
    }

    public void ManualCalibrate()
    {
        if (!calibrating && isActiveAndEnabled && leapProvider && heroTransform)
            StartCoroutine(CalibrateYRange());
    }

    IEnumerator CalibrateYRange()
    {
        calibrating = true;
        float min = float.PositiveInfinity, max = float.NegativeInfinity;
        for (float t = 0; t < calibrationDuration && heroTransform; t += Time.unscaledDeltaTime)
        {
            var hand = LeftHand();
            if (hand != null)
            {
                float y = heroTransform.InverseTransformPoint(hand.PalmPosition).y;
                min = Mathf.Min(min, y);
                max = Mathf.Max(max, y);
            }
            yield return null;
        }
        if (overrideOriginalRange && max - min > .001f)
        {
            float padding = (max - min) * .1f;
            palmYRange = new Vector2(min - padding, max + padding);
        }
        calibrating = false;
    }
}
