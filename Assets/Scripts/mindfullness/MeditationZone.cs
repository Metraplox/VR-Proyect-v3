using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;
using TMPro;
using System.Collections;
using System.Collections.Generic; // Necesario para las listas
using UnityEngine.XR;

public class MeditationZone : MonoBehaviour
{
    [Header("Referencias Generales")]
    public XRInteractionSimulator deviceSimulator;
    public BreathingLogic breathingScript;

    [Header("UI y Feedback")]
    public GameObject signObj; // El cartel de afuera
    public Image blackPanel;   // El panel negro (Fade)
    public GameObject warningTextObj; // El texto de advertencia
    public float fadeDuration = 1.0f;

    // ESTADOS
    private bool isInside = false;
    private bool isWaitingForExit = false;
    private bool inTransition = false;


    // ESTADO DE INPUT (Para evitar rebotes en VR)
    private bool wasVrTriggerPressed = false;

    void Update()
    {
        // SOLO si estamos esperando confirmaci�n
        if (isWaitingForExit)
        {
            // 1. Detectar Inputs de PC (Simulador)
            bool pcInput = Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0);

            // 2. Detectar Input de VR (Gatillo Derecho Real)
            bool vrInput = CheckVrTrigger();

            // Si cualquiera de los dos ocurre...
            if (pcInput || vrInput)
            {
                // Debug.Log("Confirmacin recibida. Reiniciando actividad...");
                StartCoroutine(ConfirmExitSequence());
            }
        }
    }

    bool CheckVrTrigger()
    {
        // Buscamos el dispositivo de la mano derecha
        var rightHandDevices = new List<InputDevice>();
        InputDevices.GetDevicesAtXRNode(XRNode.RightHand, rightHandDevices);

        if (rightHandDevices.Count > 0)
        {
            InputDevice targetDevice = rightHandDevices[0];

            // Preguntamos si el Gatillo (Trigger) est� presionado
            // El trigger es un valor float (0.0 a 1.0). Si es mayor a 0.5, est� apretado.
            if (targetDevice.TryGetFeatureValue(CommonUsages.trigger, out float triggerValue))
            {
                bool isPressedNow = triggerValue > 0.5f;

                // L�gica de "WasPressedThisFrame" manual:
                // Solo devolvemos True en el instante exacto en que pasa de soltado a presionado
                if (isPressedNow && !wasVrTriggerPressed)
                {
                    wasVrTriggerPressed = true;
                    return true; // �Gatillazo detectado!
                }

                if (!isPressedNow)
                {
                    wasVrTriggerPressed = false; // Ya solt� el bot�n
                }
            }
        }
        return false;
    }

    // ---------------------------------------------------------
    // ENTRADA A LA ZONA
    // ---------------------------------------------------------
    void OnTriggerEnter(Collider other)
    {
        if (inTransition) return;
        if (other.gameObject.name.Contains("Terrain") || other.gameObject.name.Contains("Plane")) return;

        // CASO A: Vuelve a entrar despu�s de salirse un poquito (Arrepentido)
        if (isWaitingForExit)
        {
            CancelExitRequest();
            return;
        }

        // CASO B: Entra por primera vez
        if (!isInside)
        {
            StartCoroutine(EnterSequence());
        }
    }

    // ---------------------------------------------------------
    // SALIDA DE LA ZONA
    // ---------------------------------------------------------
    void OnTriggerExit(Collider other)
    {
        if (inTransition) return;
        if (other.gameObject.name.Contains("Terrain") || other.gameObject.name.Contains("Plane")) return;

        // Si estaba dentro, iniciamos el proceso de advertencia
        if (isInside)
        {
            ShowExitWarning();
        }
    }

    // --- L�GICA DE ESTADOS ---

    void ShowExitWarning()
    {
        isInside = false; // T�cnicamente ya no estamos "dentro" jugando
        isWaitingForExit = true;

        // 1. Ocultamos la bolita (Pausa visual)
        // if (breathingScript != null) breathingScript.gameObject.SetActive(false);

        // 2. Mostramos el texto de advertencia
        if (warningTextObj != null) warningTextObj.SetActive(true);
    }

    void CancelExitRequest()
    {
        Debug.Log("Regres� a la zona. Cancelando salida.");
        isWaitingForExit = false;
        isInside = true;

        // 1. Ocultamos el texto de advertencia
        if (warningTextObj != null) warningTextObj.SetActive(false);

        // 2. Reactivamos la bolita donde estaba
        // if (breathingScript != null) breathingScript.BeginExercise();
    }

    // --- SECUENCIAS ---

    IEnumerator EnterSequence()
    {
        inTransition = true;

        yield return StartCoroutine(FadeToBlack());

        if (signObj != null) signObj.SetActive(false); // Chao cartel
        if (breathingScript != null) breathingScript.BeginExercise(); // Hola bolita

        yield return StartCoroutine(FadeToClear());

        isInside = true;
        inTransition = false;
    }

    // ESTA ES LA QUE CAMBIAMOS
    // Ahora en vez de cargar escena, simplemente restaura el Cartel
    IEnumerator ConfirmExitSequence()
    {
        isWaitingForExit = false;
        inTransition = true;

        if (warningTextObj != null) warningTextObj.SetActive(false); // Chao advertencia

        // 1. Fade a negro
        yield return StartCoroutine(FadeToBlack());

        // 2. RESTAURAMOS EL ESTADO INICIAL (El Reset)
        if (signObj != null) signObj.SetActive(true); // Vuelve el cartel

        // Aseguramos que la bolita est� apagada
        if (breathingScript != null) breathingScript.gameObject.SetActive(false);

        // 3. Fade a transparente
        yield return StartCoroutine(FadeToClear());

        // Listo, el jugador est� libre y ve el cartel de nuevo
        isInside = false;
        inTransition = false;
    }

    // --- AUXILIARES DE FADE ---

    IEnumerator FadeToBlack()
    {
        if (blackPanel != null)
        {
            blackPanel.gameObject.SetActive(true);
            float timer = 0f;
            Color start = new Color(0, 0, 0, 0);
            Color end = new Color(0, 0, 0, 1);

            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                blackPanel.color = Color.Lerp(start, end, timer / fadeDuration);
                yield return null;
            }
            blackPanel.color = end;
        }
    }

    IEnumerator FadeToClear()
    {
        if (blackPanel != null)
        {
            float timer = 0f;
            Color start = new Color(0, 0, 0, 1);
            Color end = new Color(0, 0, 0, 0);

            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                blackPanel.color = Color.Lerp(start, end, timer / fadeDuration);
                yield return null;
            }
            blackPanel.color = end;
            blackPanel.gameObject.SetActive(false);
        }
    }
}