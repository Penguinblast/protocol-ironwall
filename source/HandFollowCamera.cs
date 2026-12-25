using UnityEngine;
using Leap;

public class HandFollowCamera : MonoBehaviour
{
    public LeapProvider leapProvider;
    public Transform targetCamera;
    public float positionSmooth = 15f;
    public float offsetScale = 1f;
    public Chirality handType = Chirality.Right;

    void Start()
    {
        if (!targetCamera && Camera.main) targetCamera = Camera.main.transform;
    }

    void Update()
    {
        if (!targetCamera || !leapProvider) return;
        var hand = leapProvider.CurrentFrame?.GetHand(handType);
        if (hand == null) return;

        var target = targetCamera.InverseTransformPoint(hand.PalmPosition) * offsetScale;
        transform.localPosition = Vector3.Lerp(transform.localPosition, target, Time.deltaTime * positionSmooth);
        transform.localRotation = Quaternion.identity;
    }
}
