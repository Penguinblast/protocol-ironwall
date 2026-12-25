using System;
using UnityEngine;

public class ViewStateManager : MonoBehaviour
{
    public static int CurrentView { get; private set; }
    public static event Action Changed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetState()
    {
        CurrentView = 0;
        Changed = null;
    }

    public static void ToggleView()
    {
        CurrentView = 1 - CurrentView;
        Changed?.Invoke();
    }
}
