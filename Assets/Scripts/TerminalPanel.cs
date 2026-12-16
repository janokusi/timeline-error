using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class TerminalPanel : MonoBehaviour
{
    private const float ButtonLeft = -420f;
    private const float ButtonRight = -40f;

    private static readonly Color ButtonNormal = Hex("#3A3A40");
    private static readonly Color LightGrey = Hex("#BFBFBF");
    private static readonly Color DarkGrey = Hex("#4A4A4A");
    private static readonly Color TextWhite = Hex("#FFFFFF");

    private Button openButton;
    private Button riskButton;
    private Button resistButton;
    private Button obeyButton;

    private TextMeshProUGUI riskLabel;
    private TextMeshProUGUI resistLabel;

    private GameController controller;
    private bool choicesOpen;
    private int lastFound = -1;

    public void Build(Transform canvasTransform, GameController controller)
    {
        this.controller = controller;

        openButton = MakeButton(canvasTransform, "Open terminal", 40f, 110f, ToggleChoices);
        riskButton = MakeButton(canvasTransform, "Take the risk", 130f, 200f, () => controller.Choose(Choice.Risk));
        resistButton = MakeButton(canvasTransform, "Resist", 210f, 280f, () => controller.Choose(Choice.Resist));
        obeyButton = MakeButton(canvasTransform, "Obey", 290f, 360f, () => controller.Choose(Choice.Obey));

        riskLabel = riskButton.GetComponentInChildren<TextMeshProUGUI>();
        resistLabel = resistButton.GetComponentInChildren<TextMeshProUGUI>();

        Close();
    }

    public void SetKeyClues(int found)
    {
        if (found == lastFound) return;
        lastFound = found;

        int resistShown = Mathf.Min(found, Tuning.KeyCluesNeeded);
        resistButton.interactable = found >= Tuning.KeyCluesNeeded;
        resistLabel.text = $"Resist ({resistShown} / {Tuning.KeyCluesNeeded} key clues)";

        int riskShown = Mathf.Min(found, Tuning.RiskKeyCluesNeeded);
        riskButton.interactable = found >= Tuning.RiskKeyCluesNeeded;
        riskLabel.text = $"Take the risk ({riskShown} / {Tuning.RiskKeyCluesNeeded} key clue)";
    }

    public void Close()
    {
        choicesOpen = false;
        riskButton.gameObject.SetActive(false);
        resistButton.gameObject.SetActive(false);
        obeyButton.gameObject.SetActive(false);
    }

    private void ToggleChoices()
    {
        choicesOpen = !choicesOpen;
        riskButton.gameObject.SetActive(choicesOpen);
        resistButton.gameObject.SetActive(choicesOpen);
        obeyButton.gameObject.SetActive(choicesOpen);
    }

    private Button MakeButton(Transform canvasTransform, string label, float yMin, float yMax, UnityAction onClick)
    {
        GameObject go = new GameObject(label);
        go.transform.SetParent(canvasTransform, false);

        RectTransform rect = go.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(1f, 0f);
        rect.anchorMax = new Vector2(1f, 0f);
        rect.offsetMin = new Vector2(ButtonLeft, yMin);
        rect.offsetMax = new Vector2(ButtonRight, yMax);

        Image image = go.AddComponent<Image>();
        image.color = ButtonNormal;

        Button button = go.AddComponent<Button>();
        button.targetGraphic = image;

        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.selectedColor = Color.white;
        colors.highlightedColor = LightGrey;
        colors.pressedColor = LightGrey;
        colors.disabledColor = DarkGrey;
        colors.colorMultiplier = 1f;
        colors.fadeDuration = 0f;
        button.colors = colors;

        if (onClick != null)
        {
            button.onClick.AddListener(onClick);
        }

        GameObject labelGO = new GameObject("Label");
        labelGO.transform.SetParent(rect, false);

        RectTransform labelRect = labelGO.AddComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        TextMeshProUGUI labelText = labelGO.AddComponent<TextMeshProUGUI>();
        labelText.text = label;
        labelText.fontSize = 24;
        labelText.alignment = TextAlignmentOptions.Center;
        labelText.textWrappingMode = TextWrappingModes.Normal;
        labelText.color = TextWhite;

        return button;
    }

    private static Color Hex(string hex)
    {
        return ColorUtility.TryParseHtmlString(hex, out Color color) ? color : Color.white;
    }
}
