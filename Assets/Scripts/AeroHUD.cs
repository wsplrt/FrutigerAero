using UnityEngine;

public sealed class AeroHUD : MonoBehaviour
{
    private static string notice = string.Empty;
    private AeroInteractable target;
    private GUIStyle label, center, card, heading;
    private Texture2D white;

    public static void Show(string value) { notice = value; }

    private void Start()
    {
        white = new Texture2D(1, 1);
        white.SetPixel(0, 0, Color.white);
        white.Apply();
    }

    private void Update()
    {
        if (Cursor.lockState != CursorLockMode.Locked) { target = null; return; }
        var ray = new Ray(transform.position, transform.forward);
        target = Physics.Raycast(ray, out RaycastHit hit, 3.8f) ? hit.collider.GetComponentInParent<AeroInteractable>() : null;
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (target != null) target.Toggle();
            else if (!string.IsNullOrEmpty(notice)) Show(string.Empty);
        }
    }

    private void OnGUI()
    {
        if (label == null)
        {
            label = new GUIStyle(GUI.skin.label) { fontSize = 15, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(.88f, 1f, 1f) } };
            center = new GUIStyle(label) { fontSize = 12, normal = { textColor = new Color(.64f, .96f, 1f) } };
            heading = new GUIStyle(label) { fontSize = 19, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
            card = new GUIStyle(GUI.skin.box) { alignment = TextAnchor.MiddleLeft, fontSize = 15, wordWrap = true, padding = new RectOffset(22, 22, 18, 18), normal = { textColor = Color.white } };
        }
        float cx = Screen.width * .5f, cy = Screen.height * .5f;
        GUI.color = new Color(.70f, 1f, 1f, .92f);
        GUI.DrawTexture(new Rect(cx - 1, cy - 7, 2, 14), white);
        GUI.DrawTexture(new Rect(cx - 7, cy - 1, 14, 2), white);
        GUI.color = Color.white;
        GUI.Label(new Rect(20, Screen.height - 46, 620, 26), "WASD  ХОДИТЬ     SHIFT  БЫСТРЕЕ     МЫШЬ  ОСМОТРЕТЬСЯ     ESC  КУРСОР", center);
        if (Cursor.lockState != CursorLockMode.Locked)
            GUI.Label(new Rect(cx - 200, cy + 20, 400, 30), "КЛИКНИТЕ, ЧТОБЫ ВЕРНУТЬСЯ В ИГРУ", label);
        else if (target != null)
            GUI.Label(new Rect(cx - 180, cy + 22, 360, 28), "[ E ]  " + target.title, label);

        if (!string.IsNullOrEmpty(notice))
        {
            GUI.color = new Color(.025f, .13f, .2f, .92f);
            GUI.Box(new Rect(cx - 210, Screen.height - 190, 420, 116), GUIContent.none, card);
            GUI.color = Color.white;
            string[] lines = notice.Split('\n');
            GUI.Label(new Rect(cx - 180, Screen.height - 176, 360, 30), lines[0], heading);
            GUI.Label(new Rect(cx - 180, Screen.height - 140, 360, 58), lines.Length > 1 ? lines[1] : "", label);
            GUI.Label(new Rect(cx - 180, Screen.height - 34, 360, 22), "НАЖМИТЕ E, ЧТОБЫ ЗАКРЫТЬ", center);
        }
    }
}
