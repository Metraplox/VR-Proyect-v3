using UnityEngine;

public class SkyboxController : MonoBehaviour
{
    [Tooltip("Velocidad del movimiento de las nubes")]
    public float speed = 0.02f;

    private float timeOffset = 0f;

    void Update()
    {
        // Aumenta el desplazamiento con el tiempo y la velocidad configurada
        timeOffset += Time.deltaTime * speed;

        // Envía el valor actualizado al shader
        RenderSettings.skybox.SetFloat("_TimeOffset", timeOffset);
    }
}
