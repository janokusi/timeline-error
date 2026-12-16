using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class DeskUI : MonoBehaviour
{
    public GameController Controller { get; set; }
    public Transform CanvasTransform => canvas.transform;
    private Canvas canvas;
    private RectTransform leftPanel;
    private RectTransform centrePanel;

    private readonly List<Button> documentButtons = new List<Button>();
    private readonly List<Button> clueButtons = new List<Button>();

    private TextMeshProUGUI titleText;
    private TextMeshProUGUI classifiedText;
    private TextMeshProUGUI bodyText;

    private CaseFile.Document currentDocument;
        public CaseFile.Document CurrentDocument => currentDocument;
    private int selectedDocumentIndex = -1;

    private static readonly Color PanelLeft = Hex("#232326D9");
    private static readonly Color PanelCentre = Hex("#2A2A2ED9");
    private static readonly Color ButtonNormal = Hex("#3A3A40");
    private static readonly Color ButtonSelected = Hex("#50505A");
    private static readonly Color ButtonCollected = Hex("#333F33");
    private static readonly Color TextWhite = Hex("#FFFFFF");
    private static readonly Color TextBody = Hex("#D8D8D8");
    private static readonly Color ClassifiedRed = Hex("#FF5555");
    private static readonly Color EvidenceGreen = Hex("#8FDC8F");
    private static readonly Color LightGrey = Hex("#BFBFBF");

    private static Color Hex(string hex)
    {
        return ColorUtility.TryParseHtmlString(hex, out Color color) ? color : Color.white;
    }

    public void BuildUI()
    {
        if (canvas != null)
        {
            return;
        }

        GameObject canvasGO = new GameObject("DeskCanvas");
        canvasGO.transform.SetParent(transform, false);

        canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        canvasGO.AddComponent<GraphicRaycaster>();

        GameObject rootGO = new GameObject("DeskRoot");
        rootGO.transform.SetParent(canvas.transform, false);
        RectTransform rootRect = rootGO.AddComponent<RectTransform>();
        rootRect.anchorMin = Vector2.zero;
        rootRect.anchorMax = Vector2.one;
        rootRect.offsetMin = Vector2.zero;
        rootRect.offsetMax = Vector2.zero;

        leftPanel = CreatePanel(rootRect, "LeftPanel", PanelLeft);
        SetAnchors(leftPanel, new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(40f, 40f), new Vector2(380f, -40f));

        VerticalLayoutGroup leftLayout = leftPanel.gameObject.AddComponent<VerticalLayoutGroup>();
        leftLayout.padding = new RectOffset(20, 20, 20, 20);
        leftLayout.spacing = 16;
        leftLayout.childAlignment = TextAnchor.UpperLeft;
        leftLayout.childForceExpandWidth = true;
        leftLayout.childForceExpandHeight = false;
        leftLayout.childControlWidth = true;
        leftLayout.childControlHeight = true;

        centrePanel = CreatePanel(rootRect, "CentrePanel", PanelCentre);
        SetAnchors(centrePanel, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(420f, 40f), new Vector2(-460f, -40f));

        VerticalLayoutGroup centreLayout = centrePanel.gameObject.AddComponent<VerticalLayoutGroup>();
        centreLayout.padding = new RectOffset(20, 20, 20, 20);
        centreLayout.spacing = 16;
        centreLayout.childAlignment = TextAnchor.UpperLeft;
        centreLayout.childForceExpandWidth = true;
        centreLayout.childForceExpandHeight = false;
        centreLayout.childControlWidth = true;
        centreLayout.childControlHeight = true;

        titleText = MakeLabel(centrePanel, "", 32, TextWhite, true);
        classifiedText = MakeLabel(centrePanel, "CLASSIFIED", 24, ClassifiedRed, true);
        classifiedText.gameObject.SetActive(false);
        bodyText = MakeLabel(centrePanel, "", 24, TextBody, false);

        BuildDocumentButtons();
        LayoutRebuilder.ForceRebuildLayoutImmediate(rootRect);
    }

    public void OpenDocument(CaseFile.Document document)
    {
        BuildUI();

        currentDocument = document;
        selectedDocumentIndex = IndexOfDocument(document);
        RefreshDocumentButtons();

        titleText.text = currentDocument.Title;
        classifiedText.gameObject.SetActive(currentDocument.IsClassified);
        bodyText.text = currentDocument.Body;

        foreach (Button button in clueButtons)
        {
            if (button != null)
            {
                button.gameObject.SetActive(false);
                Destroy(button.gameObject);
            }
        }
        clueButtons.Clear();

        foreach (CaseFile.Clue clue in currentDocument.Clues)
        {
            bool collected = Controller != null && Controller.Investigation.IsCollected(clue.Id);
                        bool remembered = !collected && Controller != null && Controller.Investigation.IsRemembered(clue.Id);
            string label = clue.Text;
            if (collected)
            {
                label = "[EVIDENCE] " + clue.Text;
            }
            else if (remembered)
            {
                label = "<color=#FF5555><s>" + clue.Text + "</s></color>";
            }

            Button button = MakeClueButton(label, clue);
            button.GetComponent<Image>().color = collected ? ButtonCollected : ButtonNormal;

            TextMeshProUGUI buttonText = button.GetComponentInChildren<TextMeshProUGUI>();
            if (buttonText != null)
            {
                buttonText.color = collected ? EvidenceGreen : TextWhite;
            }

            button.interactable = !collected;
            clueButtons.Add(button);
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(centrePanel);
    }

    private void OnClueClicked(CaseFile.Clue clue)
    {
        if (Controller == null)
        {
            return;
        }

                Controller.CollectClue(clue.Id);;
        OpenDocument(currentDocument);
    }

    private Button MakeClueButton(string label, CaseFile.Clue clue)
    {
        return MakeTextButton(centrePanel, label, 52f, () => OnClueClicked(clue));
    }

    private void BuildDocumentButtons()
    {
        documentButtons.Clear();
        int index = 0;
        foreach (CaseFile.Document document in CaseFile.Documents)
        {
            int capture = index;
            Button button = MakeTextButton(leftPanel, document.Title, 60f, () => OpenDocument(CaseFile.Documents[capture]));
            documentButtons.Add(button);
            index++;
        }

        RefreshDocumentButtons();
    }

    private void RefreshDocumentButtons()
    {
        for (int i = 0; i < documentButtons.Count; i++)
        {
            Image image = documentButtons[i].GetComponent<Image>();
            if (image != null)
            {
                image.color = i == selectedDocumentIndex ? ButtonSelected : ButtonNormal;
            }
        }
    }

    private int IndexOfDocument(CaseFile.Document document)
    {
        int index = 0;
        foreach (CaseFile.Document candidate in CaseFile.Documents)
        {
            if (candidate.Id == document.Id)
            {
                return index;
            }
            index++;
        }
        return -1;
    }

    private Button MakeTextButton(RectTransform parent, string label, float height, UnityAction onClick)
    {
        GameObject go = new GameObject("Button");
        go.transform.SetParent(parent, false);

        RectTransform rect = go.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(0f, height);

        Image image = go.AddComponent<Image>();
        image.color = ButtonNormal;

        Button button = go.AddComponent<Button>();
        button.targetGraphic = image;

        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = LightGrey;
        colors.pressedColor = LightGrey;
        colors.selectedColor = Color.white;
        colors.disabledColor = Color.white;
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
        labelRect.offsetMin = new Vector2(16f, 0f);
        labelRect.offsetMax = new Vector2(-16f, 0f);

        TextMeshProUGUI labelText = labelGO.AddComponent<TextMeshProUGUI>();
        labelText.text = label;
        labelText.fontSize = 20;
        labelText.alignment = TextAlignmentOptions.Left;
        labelText.color = TextWhite;
        labelText.richText = true;
        labelText.textWrappingMode = TextWrappingModes.Normal;
        labelText.overflowMode = TextOverflowModes.Truncate;

        LayoutElement layout = go.AddComponent<LayoutElement>();
        layout.minHeight = height;

        return button;
    }

    private TextMeshProUGUI MakeLabel(RectTransform parent, string text, int size, Color color, bool bold)
    {
        GameObject go = new GameObject("Text");
        go.transform.SetParent(parent, false);

        RectTransform rect = go.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(0f, size + 4f);

        TextMeshProUGUI label = go.AddComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = size;
        label.alignment = TextAlignmentOptions.TopLeft;
        label.color = color;
        label.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
        label.richText = true;
        label.textWrappingMode = TextWrappingModes.Normal;
        label.overflowMode = TextOverflowModes.Truncate;

        return label;
    }

    private static void SetAnchors(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
    {
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = offsetMin;
        rect.offsetMax = offsetMax;
    }

    private static RectTransform CreatePanel(RectTransform parent, string name, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);

        RectTransform rect = go.AddComponent<RectTransform>();
        Image image = go.AddComponent<Image>();
        image.color = color;

        return rect;
    }
}