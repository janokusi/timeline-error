using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MinutesPanel : MonoBehaviour
{
    private RectTransform panelRect;
    private Image squareImage;
    private TextMeshProUGUI phaseText;
    private RectTransform barFillRect;
    private Image barFillImage;
    private TextMeshProUGUI suspicionText;

    private Sprite minutesAway;
    private Sprite minutesWarning;
    private Sprite minutesWatching;

    public void Build(Transform canvasTransform)
    {
        GameObject panelGO = new GameObject("MinutesPanel");
        panelGO.transform.SetParent(canvasTransform, false);

        panelRect = panelGO.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(1f, 1f);
        panelRect.anchorMax = new Vector2(1f, 1f);
        panelRect.offsetMin = new Vector2(-420f, -440f);
        panelRect.offsetMax = new Vector2(-40f, -40f);

        Image panelImage = panelGO.AddComponent<Image>();
        panelImage.color = new Color(0.14f, 0.14f, 0.15f, 0.85f);

        GameObject squareGO = new GameObject("Square");
        squareGO.transform.SetParent(panelRect, false);
        RectTransform squareRect = squareGO.AddComponent<RectTransform>();
        squareRect.anchorMin = new Vector2(0.5f, 1f);
        squareRect.anchorMax = new Vector2(0.5f, 1f);
        squareRect.pivot = new Vector2(0.5f, 1f);
        squareRect.sizeDelta = new Vector2(160f, 160f);
        squareRect.anchoredPosition = new Vector2(0f, -20f);

        squareImage = squareGO.AddComponent<Image>();
        squareImage.preserveAspect = true;

        GameObject phaseGO = new GameObject("PhaseText");
        phaseGO.transform.SetParent(panelRect, false);
        RectTransform phaseRect = phaseGO.AddComponent<RectTransform>();
        phaseRect.anchorMin = new Vector2(0f, 1f);
        phaseRect.anchorMax = new Vector2(1f, 1f);
        phaseRect.offsetMin = new Vector2(20f, -240f);
        phaseRect.offsetMax = new Vector2(-20f, -195f);

        phaseText = phaseGO.AddComponent<TextMeshProUGUI>();
        phaseText.fontSize = 32;
        phaseText.alignment = TextAlignmentOptions.Center;
        phaseText.textWrappingMode = TextWrappingModes.Normal;

        GameObject barGO = new GameObject("Bar");
        barGO.transform.SetParent(panelRect, false);
        RectTransform barRect = barGO.AddComponent<RectTransform>();
        barRect.anchorMin = new Vector2(0f, 1f);
        barRect.anchorMax = new Vector2(1f, 1f);
        barRect.offsetMin = new Vector2(20f, -285f);
        barRect.offsetMax = new Vector2(-20f, -257f);

        Image barBackground = barGO.AddComponent<Image>();
        barBackground.color = new Color(0.25f, 0.25f, 0.3f);

        GameObject fillGO = new GameObject("Fill");
        fillGO.transform.SetParent(barRect, false);
        RectTransform fillRect = fillGO.AddComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = new Vector2(0f, 1f);
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;

        barFillRect = fillRect;
        barFillImage = fillGO.AddComponent<Image>();

        GameObject suspicionGO = new GameObject("SuspicionText");
        suspicionGO.transform.SetParent(panelRect, false);
        RectTransform suspicionRect = suspicionGO.AddComponent<RectTransform>();
        suspicionRect.anchorMin = new Vector2(0f, 1f);
        suspicionRect.anchorMax = new Vector2(1f, 1f);
        suspicionRect.offsetMin = new Vector2(20f, -330f);
        suspicionRect.offsetMax = new Vector2(-20f, -295f);

        suspicionText = suspicionGO.AddComponent<TextMeshProUGUI>();
        suspicionText.fontSize = 22;
        suspicionText.alignment = TextAlignmentOptions.Center;
        suspicionText.textWrappingMode = TextWrappingModes.Normal;
        suspicionText.color = Color.white;

        minutesAway = Resources.Load<Sprite>("Art/minutes_away");
        minutesWarning = Resources.Load<Sprite>("Art/minutes_warning");
        minutesWatching = Resources.Load<Sprite>("Art/minutes_watching");
    }

    public void Show(MinutesState state)
    {
        Color color = PhaseColor(state.Phase);

        Sprite phaseSprite = null;
        switch (state.Phase)
        {
            case MinutesPhase.Away:
                phaseText.text = "Away";
                phaseSprite = minutesAway;
                break;
            case MinutesPhase.Warning:
                phaseText.text = "Checking in...";
                phaseSprite = minutesWarning;
                break;
            case MinutesPhase.Watching:
                phaseText.text = "WATCHING";
                phaseSprite = minutesWatching;
                break;
            case MinutesPhase.Caught:
                phaseText.text = "CAUGHT";
                phaseSprite = minutesWatching;
                break;
            default:
                phaseText.text = "Away";
                phaseSprite = minutesAway;
                break;
        }

        if (phaseSprite != null)
        {
            squareImage.sprite = phaseSprite;
            squareImage.color = Color.white;
        }
        else
        {
            squareImage.color = color;
        }

        phaseText.color = color;
        barFillImage.color = color;

        float fill = Mathf.Clamp01(state.Suspicion / Tuning.CaughtThreshold);
        Vector2 anchorMax = barFillRect.anchorMax;
        anchorMax.x = fill;
        barFillRect.anchorMax = anchorMax;

        int rounded = Mathf.Min(Mathf.RoundToInt(state.Suspicion), Tuning.CaughtThreshold);
        suspicionText.text = $"Suspicion {rounded} / {Tuning.CaughtThreshold}";
    }

    private static Color PhaseColor(MinutesPhase phase)
    {
        switch (phase)
        {
            case MinutesPhase.Away:
                return Color.grey;
            case MinutesPhase.Warning:
                return Color.yellow;
            case MinutesPhase.Watching:
                return Color.red;
            case MinutesPhase.Caught:
                return Color.red;
            default:
                return Color.grey;
        }
    }
}
