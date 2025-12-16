using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Builder para crear la UI de encuesta programáticamente con diseño mejorado
/// Usa los mismos emojis que la encuesta Survey original
/// NOTA: Ejecutar manualmente desde Tools/Survey/Build Survey UI
/// O usar el botón "Rebuild UI With Animations" en el Inspector
/// </summary>
public class SurveyUIBuilder : MonoBehaviour
{
    [Header("Emoji Sprites (Auto-load from Assets/Images/Survey)")]
    public Sprite sadEmoji;
    public Sprite unamusedEmoji;
    public Sprite neutralEmoji;
    public Sprite slightlySmilingEmoji;
    public Sprite veryHappyEmoji;
    public Sprite thumbsUpEmoji;
    public Sprite thumbsDownEmoji;

    public void LoadSprites()
    {
        // Si los sprites ya están asignados (desde el Inspector), no hacer nada
        if (sadEmoji != null && veryHappyEmoji != null && thumbsUpEmoji != null)
        {
            Debug.Log("[SurveyUIBuilder] Sprites ya asignados desde Inspector");
            return;
        }

#if UNITY_EDITOR
        // En el editor, cargar desde AssetDatabase
        sadEmoji = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Images/Survey/Sad Emoji [Free Download IOS Emojis].png");
        unamusedEmoji = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Images/Survey/Unamused Face Emoji.png");
        neutralEmoji = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Images/Survey/Neutral Face Emoji.png");
        slightlySmilingEmoji = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Images/Survey/Slightly Smiling Face Emoji.png");
        veryHappyEmoji = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Images/Survey/Very Happy Emoji [Free Download IOS Emojis].png");
        thumbsUpEmoji = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Images/Survey/Thumbs Up Emoji [Free Download IOS Emojis].png");
        thumbsDownEmoji = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Images/Survey/Thumbs Down Emoji [Free Download IOS Emojis].png");

        Debug.Log("[SurveyUIBuilder] Sprites cargados desde AssetDatabase (Editor)");
#else
        // En runtime, intentar cargar desde Resources (requiere que estén en Assets/Resources/Survey/)
        sadEmoji = Resources.Load<Sprite>("Survey/Sad Emoji [Free Download IOS Emojis]");
        unamusedEmoji = Resources.Load<Sprite>("Survey/Unamused Face Emoji");
        neutralEmoji = Resources.Load<Sprite>("Survey/Neutral Face Emoji");
        slightlySmilingEmoji = Resources.Load<Sprite>("Survey/Slightly Smiling Face Emoji");
        veryHappyEmoji = Resources.Load<Sprite>("Survey/Very Happy Emoji [Free Download IOS Emojis]");
        thumbsUpEmoji = Resources.Load<Sprite>("Survey/Thumbs Up Emoji [Free Download IOS Emojis]");
        thumbsDownEmoji = Resources.Load<Sprite>("Survey/Thumbs Down Emoji [Free Download IOS Emojis]");

        if (sadEmoji != null)
        {
            Debug.Log("[SurveyUIBuilder] Sprites cargados desde Resources (Runtime)");
        }
        else
        {
            Debug.LogWarning("[SurveyUIBuilder] No se pudieron cargar sprites desde Resources. Asegúrate de que los emojis estén en Assets/Resources/Survey/");
        }
#endif
    }

    [ContextMenu("Rebuild UI With Animations")]
    public void RebuildUIWithAnimations()
    {
        Debug.Log("[SurveyUIBuilder] 🔄 Reconstruyendo UI con nuevas animaciones...");
        LoadSprites();
        BuildSurveyUI();
        Debug.Log("[SurveyUIBuilder] ✅ UI reconstruida exitosamente!");
    }

    public void BuildSurveyUI()
    {
        // Verificar que estamos en el Canvas correcto
        Canvas canvas = GetComponent<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("[SurveyUIBuilder] No hay Canvas en este GameObject");
            return;
        }

        // Obtener InSceneSurveyController
        InSceneSurveyController controller = GetComponent<InSceneSurveyController>();
        if (controller == null)
        {
            Debug.LogError("[SurveyUIBuilder] No hay InSceneSurveyController en este GameObject");
            return;
        }

        // Limpiar hijos existentes
        while (transform.childCount > 0)
        {
            DestroyImmediate(transform.GetChild(0).gameObject);
        }

        // Crear Panel de fondo
        GameObject panel = CreatePanel();
        
        // Crear Título
        CreateTitle(panel.transform);
        
        // Crear Pregunta Likert
        GameObject likertGroup = CreateLikertQuestion(panel.transform);
        
        // Crear Pregunta Sí/No
        GameObject repeatGroup = CreateRepeatQuestion(panel.transform);
        
        // Crear Botón Submit
        GameObject submitBtn = CreateSubmitButton(panel.transform);
        
        // Crear Feedback Text
        GameObject feedbackTxt = CreateFeedbackText(panel.transform);

        // Asignar referencias al controlador
        controller.surveyCanvas = panel;
        controller.submitButton = submitBtn.GetComponent<Button>();
        controller.feedbackText = feedbackTxt.GetComponent<TextMeshProUGUI>();
        controller.questionLikertText = panel.transform.Find("QuestionLikert").GetComponent<TextMeshProUGUI>();
        controller.questionRepeatText = panel.transform.Find("QuestionRepeat").GetComponent<TextMeshProUGUI>();
        
        // Likert toggles
        ToggleGroup likertTG = likertGroup.GetComponent<ToggleGroup>();
        controller.likertGroup = likertTG;
        controller.likertToggles = new Toggle[5];
        for (int i = 0; i < 5; i++)
        {
            controller.likertToggles[i] = likertGroup.transform.Find($"Toggle_{i + 1}").GetComponent<Toggle>();
        }

        // Repeat toggles
        ToggleGroup repeatTG = repeatGroup.GetComponent<ToggleGroup>();
        controller.repeatGroup = repeatTG;
        controller.toggleYes = repeatGroup.transform.Find("ToggleYes").GetComponent<Toggle>();
        controller.toggleNo = repeatGroup.transform.Find("ToggleNo").GetComponent<Toggle>();

        Debug.Log($"[SurveyUIBuilder] ✓ UI creada. Panel: {panel.name}");
    }

    GameObject CreatePanel()
    {
        GameObject panel = new GameObject("Panel");
        panel.transform.SetParent(transform, false);
        panel.layer = 5;

        RectTransform rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.1f, 0.05f);
        rect.anchorMax = new Vector2(0.9f, 0.95f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image img = panel.AddComponent<Image>();
        img.color = new Color(0.95f, 0.97f, 1f, 0.98f); // Blanco suave casi puro para máximo contraste
        img.raycastTarget = true;

        // Sombra pronunciada para profundidad
        Shadow shadow = panel.AddComponent<Shadow>();
        shadow.effectColor = new Color(0, 0, 0, 0.5f);
        shadow.effectDistance = new Vector2(5f, -5f);

        // Borde elegante
        Outline outline = panel.AddComponent<Outline>();
        outline.effectColor = new Color(0.2f, 0.4f, 0.7f, 0.8f); // Azul elegante
        outline.effectDistance = new Vector2(4f, 4f);

        // Marco decorativo con gradiente visual
        GameObject innerBorder = new GameObject("InnerBorder");
        innerBorder.transform.SetParent(panel.transform, false);
        innerBorder.layer = 5;

        RectTransform borderRect = innerBorder.AddComponent<RectTransform>();
        borderRect.anchorMin = new Vector2(0.015f, 0.015f);
        borderRect.anchorMax = new Vector2(0.985f, 0.985f);
        borderRect.offsetMin = Vector2.zero;
        borderRect.offsetMax = Vector2.zero;

        Image borderImage = innerBorder.AddComponent<Image>();
        borderImage.color = new Color(0.3f, 0.5f, 0.85f, 0.4f); // Azul elegante semitransparente
        borderImage.raycastTarget = false;

        Outline borderOutline = innerBorder.AddComponent<Outline>();
        borderOutline.effectColor = new Color(0.5f, 0.7f, 1f, 0.6f);
        borderOutline.effectDistance = new Vector2(3f, 3f);

        return panel;
    }

    void CreateTitle(Transform parent)
    {
        GameObject title = new GameObject("Title");
        title.transform.SetParent(parent, false);
        title.layer = 5;

        RectTransform rect = title.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0, 0.88f);
        rect.anchorMax = new Vector2(1, 0.97f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        TextMeshProUGUI text = title.AddComponent<TextMeshProUGUI>();
        text.text = "ENCUESTA";
        text.fontSize = 90; // Más grande para mejor legibilidad
        text.fontStyle = FontStyles.Bold;
        text.color = new Color(0.1f, 0.3f, 0.6f, 1f); // Azul oscuro elegante sobre fondo blanco
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;

        // Sombra para profundidad y legibilidad
        Shadow textShadow = title.AddComponent<Shadow>();
        textShadow.effectColor = new Color(0, 0, 0, 0.2f);
        textShadow.effectDistance = new Vector2(3f, -3f);

        // Línea decorativa bajo el título más visible
        GameObject titleLine = new GameObject("TitleLine");
        titleLine.transform.SetParent(parent, false);
        titleLine.layer = 5;

        RectTransform lineRect = titleLine.AddComponent<RectTransform>();
        lineRect.anchorMin = new Vector2(0.15f, 0.86f);
        lineRect.anchorMax = new Vector2(0.85f, 0.875f);
        lineRect.offsetMin = Vector2.zero;
        lineRect.offsetMax = Vector2.zero;

        Image lineImage = titleLine.AddComponent<Image>();
        lineImage.color = new Color(0.3f, 0.5f, 0.85f, 0.8f); // Azul elegante más visible
        lineImage.raycastTarget = false;

        // Sombra en la línea
        Shadow lineShadow = titleLine.AddComponent<Shadow>();
        lineShadow.effectColor = new Color(0, 0, 0, 0.15f);
        lineShadow.effectDistance = new Vector2(2f, -2f);
    }

    GameObject CreateLikertQuestion(Transform parent)
    {
        // Pregunta con mejor legibilidad
        GameObject question = new GameObject("QuestionLikert");
        question.transform.SetParent(parent, false);
        question.layer = 5;

        RectTransform qRect = question.AddComponent<RectTransform>();
        qRect.anchorMin = new Vector2(0.05f, 0.64f);
        qRect.anchorMax = new Vector2(0.95f, 0.82f);
        qRect.offsetMin = Vector2.zero;
        qRect.offsetMax = Vector2.zero;

        TextMeshProUGUI qText = question.AddComponent<TextMeshProUGUI>();
        qText.text = "¿Cómo calificarías tu experiencia?";
        qText.fontSize = 64; // Mucho más grande para gente con problemas de visión
        qText.fontStyle = FontStyles.Bold;
        qText.color = new Color(0.05f, 0.1f, 0.2f, 1f); // Negro azulado para máximo contraste
        qText.alignment = TextAlignmentOptions.Center;
        qText.raycastTarget = false;
        qText.enableWordWrapping = true;

        // Sombra sutil para profundidad
        Shadow textShadow = question.AddComponent<Shadow>();
        textShadow.effectColor = new Color(0, 0, 0, 0.15f);
        textShadow.effectDistance = new Vector2(2f, -2f);

        // ToggleGroup con más espacio
        GameObject toggleGroup = new GameObject("LikertGroup");
        toggleGroup.transform.SetParent(parent, false);
        toggleGroup.layer = 5;

        RectTransform tgRect = toggleGroup.AddComponent<RectTransform>();
        tgRect.anchorMin = new Vector2(0.02f, 0.44f);
        tgRect.anchorMax = new Vector2(0.98f, 0.6f);
        tgRect.offsetMin = Vector2.zero;
        tgRect.offsetMax = Vector2.zero;

        ToggleGroup group = toggleGroup.AddComponent<ToggleGroup>();

        // Crear 5 toggles con emojis
        Sprite[] emojiSprites = { sadEmoji, unamusedEmoji, neutralEmoji, slightlySmilingEmoji, veryHappyEmoji };
        string[] labels = { "1", "2", "3", "4", "5" };
        
        for (int i = 0; i < 5; i++)
        {
            CreateEmojiToggle(toggleGroup.transform, $"Toggle_{i + 1}", labels[i], emojiSprites[i], group, i, 5);
        }

        return toggleGroup;
    }

    void CreateEmojiToggle(Transform parent, string name, string label, Sprite emoji, ToggleGroup group, int index, int total)
    {
        GameObject toggle = new GameObject(name);
        toggle.transform.SetParent(parent, false);
        toggle.layer = 5;

        RectTransform rect = toggle.AddComponent<RectTransform>();
        float width = 0.18f;
        float spacing = 0.96f / total;
        float xPos = 0.02f + (index * spacing);
        
        rect.anchorMin = new Vector2(xPos, 0);
        rect.anchorMax = new Vector2(xPos + width, 1);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        // Background blanco brillante con borde fuerte
        Image bgImg = toggle.AddComponent<Image>();
        bgImg.color = new Color(1f, 1f, 1f, 0.95f); // Blanco casi puro
        bgImg.raycastTarget = true;

        // Borde grueso y visible
        Outline bgOutline = toggle.AddComponent<Outline>();
        bgOutline.effectColor = new Color(0.2f, 0.4f, 0.7f, 1f); // Azul fuerte
        bgOutline.effectDistance = new Vector2(4f, 4f);

        // Sombra para profundidad
        Shadow bgShadow = toggle.AddComponent<Shadow>();
        bgShadow.effectColor = new Color(0, 0, 0, 0.3f);
        bgShadow.effectDistance = new Vector2(3f, -3f);

        Toggle toggleComp = toggle.AddComponent<Toggle>();
        toggleComp.targetGraphic = bgImg;
        toggleComp.group = group;
        toggleComp.isOn = false;

        // Agregar animador para efectos visuales
        SurveyToggleAnimator animator = toggle.AddComponent<SurveyToggleAnimator>();
        animator.normalScale = Vector3.one;
        animator.hoverScale = new Vector3(1.15f, 1.15f, 1f);
        animator.selectedScale = new Vector3(1.2f, 1.2f, 1f);
        animator.animationSpeed = 12f;
        animator.normalOutlineDistance = new Vector2(4f, 4f);
        animator.selectedOutlineDistance = new Vector2(7f, 7f);

        // Colores muy visibles y distintos
        ColorBlock colors = toggleComp.colors;
        colors.normalColor = new Color(1f, 1f, 1f, 0.95f); // Blanco
        colors.highlightedColor = new Color(0.85f, 0.95f, 1f, 1f); // Celeste claro
        colors.pressedColor = new Color(0.7f, 0.85f, 0.95f, 1f); // Celeste
        colors.selectedColor = new Color(0.5f, 0.95f, 0.6f, 1f); // Verde brillante cuando seleccionado
        colors.fadeDuration = 0.15f;
        toggleComp.colors = colors;

        // Emoji más grande
        GameObject emojiImg = new GameObject("EmojiImage");
        emojiImg.transform.SetParent(toggle.transform, false);
        emojiImg.layer = 5;

        RectTransform emojiRect = emojiImg.AddComponent<RectTransform>();
        emojiRect.anchorMin = new Vector2(0.05f, 0.3f);
        emojiRect.anchorMax = new Vector2(0.95f, 0.9f);
        emojiRect.offsetMin = Vector2.zero;
        emojiRect.offsetMax = Vector2.zero;

        Image img = emojiImg.AddComponent<Image>();
        img.sprite = emoji;
        img.preserveAspect = true;
        img.raycastTarget = false;

        // Label con número MUY GRANDE
        GameObject labelObj = new GameObject("Label");
        labelObj.transform.SetParent(toggle.transform, false);
        labelObj.layer = 5;

        RectTransform labelRect = labelObj.AddComponent<RectTransform>();
        labelRect.anchorMin = new Vector2(0, 0);
        labelRect.anchorMax = new Vector2(1, 0.28f);
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        TextMeshProUGUI labelText = labelObj.AddComponent<TextMeshProUGUI>();
        labelText.text = label;
        labelText.fontSize = 56; // Mucho más grande
        labelText.fontStyle = FontStyles.Bold;
        labelText.color = new Color(0.05f, 0.1f, 0.2f, 1f); // Negro azulado para máximo contraste
        labelText.alignment = TextAlignmentOptions.Center;
        labelText.raycastTarget = false;

        // Sombra en el label
        Shadow labelShadow = labelObj.AddComponent<Shadow>();
        labelShadow.effectColor = new Color(0, 0, 0, 0.2f);
        labelShadow.effectDistance = new Vector2(2f, -2f);
    }

    GameObject CreateRepeatQuestion(Transform parent)
    {
        // Pregunta con mejor legibilidad
        GameObject question = new GameObject("QuestionRepeat");
        question.transform.SetParent(parent, false);
        question.layer = 5;

        RectTransform qRect = question.AddComponent<RectTransform>();
        qRect.anchorMin = new Vector2(0.05f, 0.28f);
        qRect.anchorMax = new Vector2(0.95f, 0.4f);
        qRect.offsetMin = Vector2.zero;
        qRect.offsetMax = Vector2.zero;

        TextMeshProUGUI qText = question.AddComponent<TextMeshProUGUI>();
        qText.text = "¿Repetirías esta experiencia?";
        qText.fontSize = 64; // Igual de grande que la primera pregunta
        qText.fontStyle = FontStyles.Bold;
        qText.color = new Color(0.05f, 0.1f, 0.2f, 1f); // Negro azulado para máximo contraste
        qText.alignment = TextAlignmentOptions.Center;
        qText.raycastTarget = false;
        qText.enableWordWrapping = true;

        // Sombra sutil
        Shadow textShadow = question.AddComponent<Shadow>();
        textShadow.effectColor = new Color(0, 0, 0, 0.15f);
        textShadow.effectDistance = new Vector2(2f, -2f);

        // ToggleGroup más grande
        GameObject toggleGroup = new GameObject("RepeatGroup");
        toggleGroup.transform.SetParent(parent, false);
        toggleGroup.layer = 5;

        RectTransform tgRect = toggleGroup.AddComponent<RectTransform>();
        tgRect.anchorMin = new Vector2(0.05f, 0.12f);
        tgRect.anchorMax = new Vector2(0.95f, 0.25f);
        tgRect.offsetMin = Vector2.zero;
        tgRect.offsetMax = Vector2.zero;

        ToggleGroup group = toggleGroup.AddComponent<ToggleGroup>();

        // Toggle Sí con thumbs up
        CreateYesNoEmojiToggle(toggleGroup.transform, "ToggleYes", "SÍ", thumbsUpEmoji, group, 0);
        
        // Toggle No con thumbs down
        CreateYesNoEmojiToggle(toggleGroup.transform, "ToggleNo", "NO", thumbsDownEmoji, group, 1);

        return toggleGroup;
    }

    void CreateYesNoEmojiToggle(Transform parent, string name, string label, Sprite emoji, ToggleGroup group, int index)
    {
        GameObject toggle = new GameObject(name);
        toggle.transform.SetParent(parent, false);
        toggle.layer = 5;

        RectTransform rect = toggle.AddComponent<RectTransform>();
        float width = 0.42f; // Más ancho
        float xPos = index == 0 ? 0.06f : 0.52f;
        
        rect.anchorMin = new Vector2(xPos, 0);
        rect.anchorMax = new Vector2(xPos + width, 1);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        // Background blanco brillante con borde fuerte
        Image bgImg = toggle.AddComponent<Image>();
        bgImg.color = new Color(1f, 1f, 1f, 0.95f); // Blanco casi puro
        bgImg.raycastTarget = true;

        // Borde grueso y visible
        Outline bgOutline = toggle.AddComponent<Outline>();
        bgOutline.effectColor = new Color(0.2f, 0.4f, 0.7f, 1f); // Azul fuerte
        bgOutline.effectDistance = new Vector2(4f, 4f);

        // Sombra para profundidad
        Shadow bgShadow = toggle.AddComponent<Shadow>();
        bgShadow.effectColor = new Color(0, 0, 0, 0.3f);
        bgShadow.effectDistance = new Vector2(3f, -3f);

        Toggle toggleComp = toggle.AddComponent<Toggle>();
        toggleComp.targetGraphic = bgImg;
        toggleComp.group = group;
        toggleComp.isOn = false;

        // Agregar animador para efectos visuales
        SurveyToggleAnimator animator = toggle.AddComponent<SurveyToggleAnimator>();
        animator.normalScale = Vector3.one;
        animator.hoverScale = new Vector3(1.12f, 1.12f, 1f);
        animator.selectedScale = new Vector3(1.18f, 1.18f, 1f);
        animator.animationSpeed = 12f;
        animator.normalOutlineDistance = new Vector2(4f, 4f);
        animator.selectedOutlineDistance = new Vector2(7f, 7f);

        // Colores muy visibles
        ColorBlock colors = toggleComp.colors;
        colors.normalColor = new Color(1f, 1f, 1f, 0.95f);
        colors.highlightedColor = new Color(0.85f, 0.95f, 1f, 1f);
        colors.pressedColor = new Color(0.7f, 0.85f, 0.95f, 1f);
        colors.selectedColor = new Color(0.5f, 0.95f, 0.6f, 1f); // Verde brillante
        colors.fadeDuration = 0.15f;
        toggleComp.colors = colors;

        // Emoji más grande y centrado mejor
        GameObject emojiImg = new GameObject("EmojiImage");
        emojiImg.transform.SetParent(toggle.transform, false);
        emojiImg.layer = 5;

        RectTransform emojiRect = emojiImg.AddComponent<RectTransform>();
        emojiRect.anchorMin = new Vector2(0.15f, 0.35f);
        emojiRect.anchorMax = new Vector2(0.85f, 0.9f);
        emojiRect.offsetMin = Vector2.zero;
        emojiRect.offsetMax = Vector2.zero;

        Image img = emojiImg.AddComponent<Image>();
        img.sprite = emoji;
        img.preserveAspect = true;
        img.raycastTarget = false;

        // Label con texto MUY GRANDE
        GameObject labelObj = new GameObject("Label");
        labelObj.transform.SetParent(toggle.transform, false);
        labelObj.layer = 5;

        RectTransform labelRect = labelObj.AddComponent<RectTransform>();
        labelRect.anchorMin = new Vector2(0, 0);
        labelRect.anchorMax = new Vector2(1, 0.32f);
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        TextMeshProUGUI labelText = labelObj.AddComponent<TextMeshProUGUI>();
        labelText.text = label;
        labelText.fontSize = 60; // Mucho más grande
        labelText.fontStyle = FontStyles.Bold;
        labelText.color = new Color(0.05f, 0.1f, 0.2f, 1f); // Negro azulado
        labelText.alignment = TextAlignmentOptions.Center;
        labelText.raycastTarget = false;

        // Sombra en el label
        Shadow labelShadow = labelObj.AddComponent<Shadow>();
        labelShadow.effectColor = new Color(0, 0, 0, 0.2f);
        labelShadow.effectDistance = new Vector2(2f, -2f);
    }

    GameObject CreateSubmitButton(Transform parent)
    {
        GameObject button = new GameObject("SubmitButton");
        button.transform.SetParent(parent, false);
        button.layer = 5;

        RectTransform rect = button.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.25f, 0.03f);
        rect.anchorMax = new Vector2(0.75f, 0.095f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image img = button.AddComponent<Image>();
        img.color = new Color(0.2f, 0.6f, 0.3f, 1f); // Verde elegante y profesional

        // Borde fuerte
        Outline outline = button.AddComponent<Outline>();
        outline.effectColor = new Color(0.1f, 0.4f, 0.2f, 1f);
        outline.effectDistance = new Vector2(4f, 4f);

        // Sombra pronunciada
        Shadow shadow = button.AddComponent<Shadow>();
        shadow.effectColor = new Color(0, 0, 0, 0.4f);
        shadow.effectDistance = new Vector2(4f, -4f);

        Button btn = button.AddComponent<Button>();
        btn.targetGraphic = img;

        ColorBlock colors = btn.colors;
        colors.normalColor = new Color(0.2f, 0.6f, 0.3f, 1f);
        colors.highlightedColor = new Color(0.3f, 0.8f, 0.4f, 1f);
        colors.pressedColor = new Color(0.15f, 0.5f, 0.25f, 1f);
        colors.fadeDuration = 0.2f;
        btn.colors = colors;

        // Texto del botón MUY GRANDE
        GameObject text = new GameObject("Text");
        text.transform.SetParent(button.transform, false);
        text.layer = 5;

        RectTransform textRect = text.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        TextMeshProUGUI textComp = text.AddComponent<TextMeshProUGUI>();
        textComp.text = "ENVIAR ENCUESTA";
        textComp.fontSize = 56; // Mucho más grande
        textComp.fontStyle = FontStyles.Bold;
        textComp.color = Color.white;
        textComp.alignment = TextAlignmentOptions.Center;
        textComp.raycastTarget = false;

        // Sombra en el texto
        Shadow textShadow = text.AddComponent<Shadow>();
        textShadow.effectColor = new Color(0, 0, 0, 0.5f);
        textShadow.effectDistance = new Vector2(2f, -2f);

        return button;
    }

    GameObject CreateFeedbackText(Transform parent)
    {
        GameObject feedback = new GameObject("FeedbackText");
        feedback.transform.SetParent(parent, false);
        feedback.layer = 5;

        RectTransform rect = feedback.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.1f, 0.0f);
        rect.anchorMax = new Vector2(0.9f, 0.025f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        TextMeshProUGUI text = feedback.AddComponent<TextMeshProUGUI>();
        text.text = "";
        text.fontSize = 42; // Más grande para mejor legibilidad
        text.fontStyle = FontStyles.Bold;
        text.color = new Color(0.8f, 0.1f, 0.1f, 1f); // Rojo fuerte para errores
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
        text.enableWordWrapping = true;

        // Sombra para que destaque sobre cualquier fondo
        Shadow textShadow = feedback.AddComponent<Shadow>();
        textShadow.effectColor = new Color(1f, 1f, 1f, 0.8f); // Sombra blanca para contraste
        textShadow.effectDistance = new Vector2(2f, -2f);

        return feedback;
    }
}

