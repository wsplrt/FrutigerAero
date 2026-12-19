using UnityEngine;

public sealed class AeroInteractable : MonoBehaviour
{
    [TextArea] public string title = "AERO DISPLAY";
    [TextArea] public string message = "Take a slow breath. The water is always here.";
    public bool IsOpen { get; private set; }

    public void Toggle()
    {
        IsOpen = !IsOpen;
        AeroHUD.Show(IsOpen ? title + "\n" + message : string.Empty);
    }
}

