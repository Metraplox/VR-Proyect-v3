using UnityEngine;
using UnityEngine.UI;
using TMPro;

[ExecuteInEditMode]
public class EnsureUIOverlay : MonoBehaviour
{
    public Shader overlayShader;
    private Material overlayMaterial;

    void OnEnable()
    {
        ApplyOverlay();
    }

    void Start()
    {
        ApplyOverlay();
    }

    [ContextMenu("Apply Overlay")]
    public void ApplyOverlay()
    {
        if (overlayShader == null)
        {
            overlayShader = Shader.Find("Custom/UIOverlay");
            if (overlayShader == null)
            {
                // Try to load from Resources if not found
                overlayShader = Resources.Load<Shader>("Shaders/UIOverlay");
            }
        }

        if (overlayShader == null)
        {
            Debug.LogError("[EnsureUIOverlay] Could not find shader 'Custom/UIOverlay'");
            return;
        }

        if (overlayMaterial == null || overlayMaterial.shader != overlayShader)
        {
            overlayMaterial = new Material(overlayShader);
            overlayMaterial.name = "UIOverlay_Material_Instance";
        }

        // Apply to all Graphics (Images, RawImages, Text)
        Graphic[] graphics = GetComponentsInChildren<Graphic>(true);
        foreach (Graphic g in graphics)
        {
            g.material = overlayMaterial;
        }

        // Apply to TMP Text
        TMP_Text[] tmps = GetComponentsInChildren<TMP_Text>(true);
        foreach (TMP_Text t in tmps)
        {
            // TMP needs a specific shader usually, but let's try assigning the material.
            // If it's TMP_SDF, it might break. 
            // For TMP, we should use the TMP Overlay shader if available.
            
            if (t.fontSharedMaterial != null)
            {
                // Create a new material based on the font material but with Overlay shader
                // Or just set ZTest to Always if the shader supports it.
                
                // For now, let's skip TMP or try to find a TMP Overlay shader.
                // TMP usually has "Distance Field Overlay" shader.
                
                Material fontMat = t.fontSharedMaterial;
                if (fontMat.shader.name.Contains("Distance Field"))
                {
                    Shader tmpOverlay = Shader.Find("TextMeshPro/Distance Field Overlay");
                    if (tmpOverlay != null)
                    {
                        Material newMat = new Material(tmpOverlay);
                        newMat.CopyPropertiesFromMaterial(fontMat);
                        // Force ZTest Always just in case
                        // newMat.SetInt("_ZTest", (int)UnityEngine.Rendering.CompareFunction.Always); 
                        // TMP Overlay shader usually handles this.
                        t.fontSharedMaterial = newMat;
                    }
                }
            }
        }
    }
    
    void Update()
    {
        // Optional: Keep checking if new elements are added? 
        // Better to call ApplyOverlay manually or via event.
    }
}
