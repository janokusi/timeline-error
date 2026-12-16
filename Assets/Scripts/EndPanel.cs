using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EndPanel : MonoBehaviour
{
    private RectTransform panelRect;
    private TextMeshProUGUI messageText;

    public void Build(Transform canvasTransform)
    {
        GameObject panelGO = new GameObject("EndPanel");
        panelGO.transform.SetParent(canvasTransform, false);

        panelRect = panelGO.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        Image panelImage = panelGO.AddComponent<Image>();
        panelImage.color = new Color(0f, 0f, 0f, 0.8f);

        GameObject messageGO = new GameObject("Message");
        messageGO.transform.SetParent(panelRect, false);

        RectTransform messageRect = messageGO.AddComponent<RectTransform>();
        messageRect.anchorMin = new Vector2(0.5f, 0.5f);
        messageRect.anchorMax = new Vector2(0.5f, 0.5f);
        messageRect.pivot = new Vector2(0.5f, 0.5f);
        messageRect.anchoredPosition = Vector2.zero;
        messageRect.sizeDelta = new Vector2(1000f, 120f);

        messageText = messageGO.AddComponent<TextMeshProUGUI>();
        messageText.text = "";
        messageText.fontSize = 48;
        messageText.alignment = TextAlignmentOptions.Center;
        messageText.textWrappingMode = TextWrappingModes.Normal;
        messageText.color = Color.white;

        Hide();
    }

    public void Show(string message)
    {
        messageText.text = message;
        panelRect.SetAsLastSibling();
        panelRect.gameObject.SetActive(true);
    }

    public void Hide()
    {
        panelRect.gameObject.SetActive(false);
    }
}
