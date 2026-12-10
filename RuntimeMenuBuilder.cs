using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class RuntimeMenuBuilder : MonoBehaviour
{
    public Color backgroundColor = new Color(0.055f, 0.045f, 0.09f);
    public Color accentColor = new Color(0.62f, 0.25f, 1f);

    private Transform content;
    private Text titleText;
    private readonly List<GameObject> pages = new List<GameObject>();

    void Start()
    {
        BuildMenu();
        ShowPage(0);
    }

    void BuildMenu()
    {
        GameObject canvasObject = new GameObject("GorillaBarkMenu");
        canvasObject.transform.SetParent(transform, false);

        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;

        canvasObject.AddComponent<CanvasScaler>();
        canvasObject.AddComponent<GraphicRaycaster>();

        RectTransform canvasRect = canvasObject.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(700, 850);
        canvasRect.localScale = Vector3.one * 0.0015f;

        Image background = canvasObject.AddComponent<Image>();
        background.color = backgroundColor;

        GameObject header = CreateText(
            "GORILLABARK",
            canvasObject.transform,
            38,
            TextAnchor.MiddleCenter
        );

        RectTransform headerRect = header.GetComponent<RectTransform>();
        headerRect.anchorMin = new Vector2(0, 0.88f);
        headerRect.anchorMax = new Vector2(1, 1);
        headerRect.offsetMin = Vector2.zero;
        headerRect.offsetMax = Vector2.zero;

        string[] categories =
        {
            "Visual",
            "Movement",
            "Player",
            "Experimental",
            "Config"
        };

        for (int i = 0; i < categories.Length; i++)
        {
            CreateCategory(categories[i], i, canvasObject.transform);
        }

        content = new GameObject("PageContent").transform;
        content.SetParent(canvasObject.transform, false);

        RectTransform contentRect = content.gameObject.AddComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0.28f, 0.04f);
        contentRect.anchorMax = new Vector2(0.97f, 0.87f);
        contentRect.offsetMin = Vector2.zero;
        contentRect.offsetMax = Vector2.zero;

        CreatePage("Visual", "Show FPS", "Show Player Names");
        CreatePage("Movement", "Movement Test", "Jump Test");
        CreatePage("Player", "Comfort Mode", "Left-Handed Layout");
        CreatePage("Experimental", "Experimental UI", "Debug Information");
        CreatePage("Config", "Save Settings", "Reset Demo Settings");
    }

    GameObject CreateText(
        string value,
        Transform parent,
        int size,
        TextAnchor alignment)
    {
        GameObject obj = new GameObject(value);
        obj.transform.SetParent(parent, false);

        Text text = obj.AddComponent<Text>();
        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = size;
        text.alignment = alignment;
        text.color = Color.white;

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(300, 65);

        return obj;
    }

    void CreateCategory(string label, int index, Transform parent)
    {
        GameObject buttonObject = new GameObject(label + "Button");
        buttonObject.transform.SetParent(parent, false);

        Image image = buttonObject.AddComponent<Image>();
        image.color = accentColor;

        Button button = buttonObject.AddComponent<Button>();
        int pageIndex = index;
        button.onClick.AddListener(() => ShowPage(pageIndex));

        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.03f, 0.72f - index * 0.14f);
        rect.anchorMax = new Vector2(0.25f, 0.84f - index * 0.14f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        GameObject textObject = CreateText(
            label,
            buttonObject.transform,
            24,
            TextAnchor.MiddleCenter
        );

        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
    }

    void CreatePage(string pageName, params string[] options)
    {
        GameObject page = new GameObject(pageName + "Page");
        page.transform.SetParent(content, false);

        RectTransform pageRect = page.AddComponent<RectTransform>();
        pageRect.anchorMin = Vector2.zero;
        pageRect.anchorMax = Vector2.one;
        pageRect.offsetMin = Vector2.zero;
        pageRect.offsetMax = Vector2.zero;

        VerticalLayoutGroup layout = page.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 15;
        layout.padding = new RectOffset(15, 15, 15, 15);

        foreach (string option in options)
        {
            GameObject row = new GameObject(option);
            row.transform.SetParent(page.transform, false);

            Image image = row.AddComponent<Image>();
            image.color = new Color(0.14f, 0.11f, 0.2f);

            Toggle toggle = row.AddComponent<Toggle>();
            toggle.isOn = false;

            GameObject label = CreateText(
                option,
                row.transform,
                23,
                TextAnchor.MiddleLeft
            );

            RectTransform labelRect = label.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(15, 0);
            labelRect.offsetMax = Vector2.zero;

            LayoutElement element = row.AddComponent<LayoutElement>();
            element.minHeight = 65;
        }

        pages.Add(page);
    }

    void ShowPage(int index)
    {
        for (int i = 0; i < pages.Count; i++)
        {
            pages[i].SetActive(i == index);
        }
    }
}
