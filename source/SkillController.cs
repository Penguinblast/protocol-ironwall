using IronWall;
using Leap;
using UnityEngine;

public class SkillController : MonoBehaviour
{
    public LeapProvider leapProvider;
    public Transform characterTransform;
    public float forwardSpeed = 5f;
    [Range(0, 1)] public float pinchThreshold = .7f;
    [Range(0, 1)] public float palmUpThreshold = .6f;

    readonly TwoHandStroke push = new TwoHandStroke(.12f, .3f);
    readonly TwoHandStroke press = new TwoHandStroke(.08f, .25f);
    float pushUntil, pressUntil;

    void OnEnable() => ViewStateManager.Changed += Release;
    void OnDisable()
    {
        ViewStateManager.Changed -= Release;
        Release();
    }
    void OnApplicationFocus(bool focused) { if (!focused) Release(); }

    void ReleasePair()
    {
        push.Reset();
        press.Reset();
        pushUntil = pressUntil = 0;
        GestureInput.Set(Key.J, false);
        GestureInput.Set(Key.Space, false);
        GestureInput.Set(Key.K, false);
    }

    void Release()
    {
        ReleasePair();
        GestureInput.Set(Key.Q, false);
        GestureInput.Set(Key.E, false);
    }

    void Update()
    {
        if (ViewStateManager.CurrentView != 1) return;
        var frame = Application.isFocused && leapProvider ? leapProvider.CurrentFrame : null;
        var left = frame?.GetHand(Chirality.Left);
        var right = frame?.GetHand(Chirality.Right);
        if (left == null || right == null) ReleasePair();
        else
        {
            float now = Time.unscaledTime;
            if (push.Sample(left.PalmPosition.z, right.PalmPosition.z, Time.unscaledDeltaTime))
                pushUntil = now + .05f;
            if (press.Sample(-left.PalmPosition.y, -right.PalmPosition.y, Time.unscaledDeltaTime))
                pressUntil = now + .05f;
            GestureInput.Set(Key.J, now < pushUntil);
            GestureInput.Set(Key.Space, now < pressUntil);
            GestureInput.Set(Key.K, left.PinchStrength > pinchThreshold && right.PinchStrength > pinchThreshold);
        }

        bool turnLeft = left != null && left.PalmNormal.y > palmUpThreshold;
        bool turnRight = right != null && right.PalmNormal.y > palmUpThreshold;
        GestureInput.Set(Key.Q, turnLeft && !turnRight);
        GestureInput.Set(Key.E, turnRight && !turnLeft);
        if (turnLeft && turnRight && characterTransform)
            characterTransform.position += characterTransform.forward * (forwardSpeed * Time.deltaTime);
    }
}
