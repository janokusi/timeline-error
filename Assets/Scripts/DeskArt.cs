using UnityEngine;
using UnityEngine.UI;

public class DeskArt : MonoBehaviour
{
    private Image bgOffice;
    private Image caseFiles;
    private Image terminalComputer;
    private Image keyLimePie;

    public void Build(Transform canvasTransform)
    {
        Sprite bg = Resources.Load<Sprite>("Art/bg_office");
        if (bg != null)
        {
            bgOffice = CreateImage(canvasTransform, "bg_office", bg, new Vector2(0f, 0f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero, false);
            bgOffice.transform.SetSiblingIndex(0);
        }

        Transform deskRoot = canvasTransform.Find("DeskRoot");
        if (deskRoot != null)
        {
            deskRoot.SetSiblingIndex(1);
        }

        Sprite files = Resources.Load<Sprite>("Art/case_files");
        if (files != null)
        {
            caseFiles = CreateImage(canvasTransform, "case_files", files, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(60f, 60f), new Vector2(360f, 260f), true);
            caseFiles.transform.SetSiblingIndex(2);
        }

        Sprite terminal = Resources.Load<Sprite>("Art/terminal_computer");
        if (terminal != null)
        {
            terminalComputer = CreateImage(canvasTransform, "terminal_computer", terminal, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-420f, 370f), new Vector2(-40f, 630f), true);
            terminalComputer.transform.SetSiblingIndex(3);
        }

        Sprite pie = Resources.Load<Sprite>("Art/key_lime_pie");
        if (pie != null)
        {
            keyLimePie = CreateImage(canvasTransform, "key_lime_pie", pie, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-700f, 60f), new Vector2(-480f, 230f), true);
            keyLimePie.transform.SetSiblingIndex(4);
        }
    }

    private static Image CreateImage(Transform parent, string name, Sprite sprite, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax, bool preserveAspect)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);

        RectTransform rect = go.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = offsetMin;
        rect.offsetMax = offsetMax;

        Image image = go.AddComponent<Image>();
        image.sprite = sprite;
        image.preserveAspect = preserveAspect;
        image.raycastTarget = false;

        return image;
    }
}