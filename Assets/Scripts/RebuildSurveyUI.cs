using UnityEngine;

/// <summary>
/// Script temporal para regenerar la UI de la encuesta con el nuevo diseño elegante
/// </summary>
public class RebuildSurveyUI : MonoBehaviour
{
    [ContextMenu("Rebuild Survey UI Now")]
    public void RebuildNow()
    {
        SurveyUIBuilder builder = GetComponent<SurveyUIBuilder>();
        if (builder != null)
        {
            builder.LoadSprites();
            builder.BuildSurveyUI();
            Debug.Log("[RebuildSurveyUI] UI regenerada con éxito!");
        }
        else
        {
            Debug.LogError("[RebuildSurveyUI] No se encontró SurveyUIBuilder!");
        }
    }
}
