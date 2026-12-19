using UnityEngine;

/// <summary>Creates the Frutiger Aero walk-through automatically when the scene starts.</summary>
public sealed class AeroGameBootstrap : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Boot()
    {
        if (FindObjectOfType<AeroGameBootstrap>() != null) return;
        var root = new GameObject("AERO DREAM • bootstrap");
        DontDestroyOnLoad(root);
        root.AddComponent<AeroGameBootstrap>();
    }

    private void Awake()
    {
        if (FindObjectOfType<AeroWalkController>() != null) return;
        AeroWorld.Build();
    }
}
