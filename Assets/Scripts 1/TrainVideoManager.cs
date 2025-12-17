using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.XR;
using System.Collections.Generic;

[System.Serializable]
public class TrainVideo
{
    public VideoClip trainVideo;
    public bool muteAudio = false;
}

public class TrainVideoManager : MonoBehaviour
{
    [Header("Animations")]
    public Animator animator;

    [Header("Sounds")]
    public AudioSource engineSound;
    public AudioSource breakSound;
    
    [Header("Video")]
    public VideoPlayer videoPlayer;
    public Renderer videoScreenRenderer;
    public Material videoMaterial;

    [Header("Fade Settings")]
    public float fadeInDuration = 1.0f;
    public float blackScreenDuration = 2.0f;
    public float fadeOutDuration = 1.0f;
    
    [Header("Video Fade Settings")]
    public float videoFadeInDuration = 0.5f;
    public float videoFadeOutDuration = 0.5f;

    [Header("Video Data")]
    public TrainVideo[] trainVideos;

    [Header("Manual Control")]
    public bool manualMode = true;

    [Header("Feedback Final")]
    public GameObject likertPanel;

    [Header("Camera Reference")]
    public Camera mainCamera;

    [Header("AUDIO CONTROL")]
    public List<string> videosToMute = new List<string>();
    public bool muteAllVideos = false;

    [Header("INPUT CONTROL - NUEVO")]
    [Tooltip("¿Deshabilitar botón A durante videos?")]
    public bool disableButtonDuringVideo = true;

    // Variables privadas
    private int currentIndex = 0;
    private bool isTrainStopped = false;
    private bool allVideosCompleted = false;
    private CanvasGroup fadeCanvasGroup;
    private bool isPlayingSequence = false;
    private bool isFirstTrain = true;
    private bool isVideoFading = false;
    private float videoAlpha = 0f;
    private bool feedbackShown = false;

    // Control de botón A - NUEVO
    private bool isButtonEnabled = false; // Inicialmente deshabilitado
    private bool isVideoPlaying = false;
    private float lastButtonPressTime = 0f;

    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
        
        if (likertPanel != null)
            likertPanel.SetActive(false);

        CreateFadeSystemVR();
        SetupVideoPlayer();
        HideVideoScreen();
        
        // Botón inicialmente deshabilitado
        DisableButton();
        
        // Iniciar primer tren automáticamente
        if (trainVideos.Length > 0)
        {
            StartCoroutine(StartFirstTrainSequence());
        }
        else
        {
            Debug.LogError("❌ No hay videos asignados en trainVideos array");
        }
    }

    // ==========================================================
    // CONTROL DE BOTÓN A - NUEVO
    // ==========================================================

    void DetectVRButtons()
    {
        // Solo procesar si el botón está habilitado
        if (!isButtonEnabled) return;
        
        InputDevice right = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);

        if (right.TryGetFeatureValue(CommonUsages.primaryButton, out bool aPressed) && aPressed)
        {
            // Evitar pulsaciones múltiples rápidas
            if (Time.time - lastButtonPressTime < 0.5f) return;
            
            lastButtonPressTime = Time.time;
            
            // Solo permitir si el botón está habilitado Y el tren está detenido
            if (!isTrainStopped && !allVideosCompleted)
            {
                Debug.Log("🚂 Tren en movimiento - Espera a que se detenga");
                return;
            }
            
            if (!isPlayingSequence && !isFirstTrain)
            {
                PlayNextTrain();
            }
            else if (isFirstTrain)
            {
                Debug.Log("⏳ Espera a que el primer tren se detenga");
            }
        }
    }

    public void DisableButton()
    {
        isButtonEnabled = false;
        Debug.Log("🔴 Botón A DESHABILITADO");
    }

    public void EnableButton()
    {
        // Solo habilitar si no hay video reproduciéndose
        if (!isVideoPlaying)
        {
            isButtonEnabled = true;
            Debug.Log("🟢 Botón A HABILITADO");
        }
        else
        {
            Debug.Log("⏸️ No se puede habilitar botón - Video en reproducción");
        }
    }

    // ==========================================================
    // CONFIGURACIÓN DE AUDIO DEL VIDEO
    // ==========================================================

    void ConfigureVideoAudio()
    {
        if (videoPlayer == null) return;
        
        bool shouldMute = ShouldMuteCurrentVideo();
        
        if (shouldMute)
        {
            videoPlayer.audioOutputMode = VideoAudioOutputMode.None;
            
            for (ushort i = 0; i < videoPlayer.audioTrackCount; i++)
            {
                videoPlayer.SetDirectAudioMute(i, true);
                videoPlayer.SetDirectAudioVolume(i, 0f);
            }
            
            Debug.Log($"🔇 Video SILENCIADO: {GetCurrentVideoName()}");
        }
        else
        {
            videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;
            
            for (ushort i = 0; i < videoPlayer.audioTrackCount; i++)
            {
                videoPlayer.SetDirectAudioMute(i, false);
                videoPlayer.SetDirectAudioVolume(i, 1f);
            }
            
            Debug.Log($"🔊 Video CON AUDIO: {GetCurrentVideoName()}");
        }
    }
    
    bool ShouldMuteCurrentVideo()
    {
        if (muteAllVideos) return true;
        
        string currentVideoName = GetCurrentVideoName();
        
        if (videosToMute.Contains(currentVideoName))
        {
            return true;
        }
        
        if (currentIndex >= 0 && currentIndex < trainVideos.Length)
        {
            return trainVideos[currentIndex].muteAudio;
        }
        
        return false;
    }
    
    string GetCurrentVideoName()
    {
        if (currentIndex >= 0 && currentIndex < trainVideos.Length && 
            trainVideos[currentIndex].trainVideo != null)
        {
            return trainVideos[currentIndex].trainVideo.name;
        }
        return "Unknown";
    }

    // ==========================================================
    // SISTEMA DE FADE
    // ==========================================================

    void CreateFadeSystemVR()
    {
        GameObject canvasGO = new GameObject("FadeCanvasVR");

        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;

        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.dynamicPixelsPerUnit = 200;

        canvasGO.AddComponent<GraphicRaycaster>();

        canvasGO.transform.SetParent(mainCamera.transform);
        canvasGO.transform.localPosition = new Vector3(0, 0, 1.0f);
        canvasGO.transform.localRotation = Quaternion.identity;
        canvasGO.transform.localScale = Vector3.one;

        RectTransform canvasRect = canvasGO.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(6f, 6f);

        GameObject panelGO = new GameObject("FadePanelVR");
        panelGO.transform.SetParent(canvasGO.transform);

        Image image = panelGO.AddComponent<Image>();
        image.color = Color.black;

        fadeCanvasGroup = panelGO.AddComponent<CanvasGroup>();
        fadeCanvasGroup.alpha = 0f;
        fadeCanvasGroup.interactable = false;
        fadeCanvasGroup.blocksRaycasts = false;

        RectTransform panelRect = panelGO.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;
        panelRect.localScale = Vector3.one;
    }

    private IEnumerator CompleteFadeCycle()
    {
        Debug.Log("🎬 Iniciando fade entre trenes...");
        
        yield return StartCoroutine(FadeScreen(fadeCanvasGroup, 0f, 1f, fadeInDuration));
        yield return new WaitForSeconds(blackScreenDuration);
        
        yield return StartCoroutine(FadeScreen(fadeCanvasGroup, 1f, 0f, fadeOutDuration));
        
        Debug.Log("✅ Fade entre trenes completado");
    }

    private IEnumerator FadeScreen(CanvasGroup canvasGroup, float fromAlpha, float toAlpha, float duration)
    {
        if (canvasGroup == null) yield break;

        float timer = 0f;
        while (timer < duration)
        {
            timer += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(fromAlpha, toAlpha, timer / duration);
            yield return null;
        }

        canvasGroup.alpha = toAlpha;
    }

    // ==========================================================
    // TRANSICIONES DE VIDEO
    // ==========================================================

    private IEnumerator VideoFadeIn()
    {
        if (isVideoFading || videoScreenRenderer == null) yield break;
        
        isVideoFading = true;
        Debug.Log("🎬 Fade IN de video iniciado...");
        
        float timer = 0f;
        while (timer < videoFadeInDuration)
        {
            timer += Time.deltaTime;
            videoAlpha = Mathf.Lerp(0f, 1f, timer / videoFadeInDuration);
            UpdateVideoAlpha();
            yield return null;
        }
        
        videoAlpha = 1f;
        UpdateVideoAlpha();
        isVideoFading = false;
        Debug.Log("✅ Fade IN de video completado");
    }

    private IEnumerator VideoFadeOut()
    {
        if (isVideoFading || videoScreenRenderer == null) yield break;
        
        isVideoFading = true;
        Debug.Log("🎬 Fade OUT de video iniciado...");
        
        float timer = 0f;
        while (timer < videoFadeOutDuration)
        {
            timer += Time.deltaTime;
            videoAlpha = Mathf.Lerp(1f, 0f, timer / videoFadeOutDuration);
            UpdateVideoAlpha();
            yield return null;
        }
        
        videoAlpha = 0f;
        UpdateVideoAlpha();
        isVideoFading = false;
        Debug.Log("✅ Fade OUT de video completado");
    }

    private void UpdateVideoAlpha()
    {
        if (videoScreenRenderer != null && videoScreenRenderer.material != null)
        {
            if (videoScreenRenderer.material.HasProperty("_Color"))
            {
                Color color = videoScreenRenderer.material.color;
                color.a = videoAlpha;
                videoScreenRenderer.material.color = color;
            }
            else if (videoScreenRenderer.material.HasProperty("_TintColor"))
            {
                Color tint = videoScreenRenderer.material.GetColor("_TintColor");
                tint.a = videoAlpha;
                videoScreenRenderer.material.SetColor("_TintColor", tint);
            }
            else if (videoScreenRenderer.material.HasProperty("_Alpha"))
            {
                videoScreenRenderer.material.SetFloat("_Alpha", videoAlpha);
            }
        }
    }

    // ==========================================================
    // REPRODUCCIÓN DE VIDEO CON CONTROL DE BOTÓN
    // ==========================================================

    private IEnumerator PlayVideoWithFades()
    {
        if (videoPlayer.clip == null || !videoPlayer.isPrepared || videoScreenRenderer == null) 
        {
            Debug.LogError("❌ No se puede reproducir video - Componentes faltantes");
            yield break;
        }
        
        // 1. DESHABILITAR botón al INICIAR video
        DisableButton();
        isVideoPlaying = true;
        Debug.Log("⏸️ Botón A DESHABILITADO - Video iniciando");
        
        ConfigureVideoAudio();
        
        Debug.Log($"🎥 Reproduciendo video con transiciones: {videoPlayer.clip.name}");
        
        videoAlpha = 0f;
        UpdateVideoAlpha();
        
        ShowVideoScreen();
        
        yield return StartCoroutine(VideoFadeIn());
        
        videoPlayer.Play();
        float videoDuration = (float)videoPlayer.clip.length;
        Debug.Log($"▶️ Video reproduciéndose por {videoDuration:F1}s");
        
        float waitTime = videoDuration - videoFadeOutDuration - 0.1f;
        if (waitTime > 0)
        {
            yield return new WaitForSeconds(waitTime);
        }
        else
        {
            yield return new WaitForSeconds(videoDuration);
        }
        
        yield return StartCoroutine(VideoFadeOut());
        
        videoPlayer.Stop();
        HideVideoScreen();
        
        // 2. HABILITAR botón al TERMINAR video
        isVideoPlaying = false;
        
        // Solo habilitar si estamos en modo manual y el tren está detenido
        if (manualMode && isTrainStopped && !allVideosCompleted)
        {
            EnableButton();
            Debug.Log("✅ Botón A HABILITADO - Video terminado");
        }
        
        Debug.Log("✅ Video con transiciones completado");
        
        if (!manualMode && isTrainStopped && !allVideosCompleted)
        {
            AutoDepartTrain();
        }
    }

    // ==========================================================
    // DETECCIÓN DE INPUT Y UPDATE
    // ==========================================================

    void Update()
    {
        DetectVRButtons();
        
        // DEBUG: Teclas para probar en Editor
        if (Input.GetKeyDown(KeyCode.N))
        {
            PlayNextTrain();
        }
        
        if (Input.GetKeyDown(KeyCode.R))
        {
            Debug.Log("🔄 Forzando reproducción de video actual");
            if (isTrainStopped)
            {
                StartCoroutine(PlayVideoWithFades());
            }
        }
        
        // DEBUG: Control manual del botón
        if (Input.GetKeyDown(KeyCode.F7))
        {
            EnableButton();
            Debug.Log("🔄 Botón A forzadamente HABILITADO (debug)");
        }
        
        if (Input.GetKeyDown(KeyCode.F8))
        {
            DisableButton();
            Debug.Log("🔄 Botón A forzadamente DESHABILITADO (debug)");
        }
        
        // DEBUG: Info de estado
        if (Input.GetKeyDown(KeyCode.I))
        {
            Debug.Log($"ℹ️ ESTADO ACTUAL:");
            Debug.Log($"  Botón A: {(isButtonEnabled ? "🟢 HABILITADO" : "🔴 DESHABILITADO")}");
            Debug.Log($"  Tren: {(isTrainStopped ? "🛑 DETENIDO" : "🚂 EN MOVIMIENTO")}");
            Debug.Log($"  Video: {(isVideoPlaying ? "▶️ REPRODUCIÉNDOSE" : "⏸️ DETENIDO")}");
            Debug.Log($"  Secuencia: {(isPlayingSequence ? "EN CURSO" : "INACTIVA")}");
            Debug.Log($"  Videos completados: {allVideosCompleted}");
        }
    }

    // ==========================================================
    // SECUENCIA DEL PRIMER TREN
    // ==========================================================

    IEnumerator StartFirstTrainSequence()
    {
        Debug.Log("🎬 INICIANDO PRIMER TREN...");
        
        if (trainVideos.Length == 0) yield break;
        
        Debug.Log($"📹 Preparando video 1/{trainVideos.Length}...");
        videoPlayer.clip = trainVideos[currentIndex].trainVideo;
        videoPlayer.Prepare();
        
        yield return new WaitUntil(() => videoPlayer.isPrepared);
        Debug.Log($"✅ Video preparado: {videoPlayer.clip.name}");
        
        ConfigureVideoAudio();
        
        Debug.Log("🚂 Iniciando llegada del tren...");
        animator.SetTrigger("Arrived");
        PlayEngineSound();
        
        isFirstTrain = false;
        Debug.Log("✅ Primer tren iniciado - Esperando que se detenga");
    }

    // ==========================================================
    // CONFIGURACIÓN DEL VIDEO PLAYER
    // ==========================================================

    void SetupVideoPlayer()
    {
        if (videoPlayer == null) 
        {
            Debug.LogError("❌ VideoPlayer no asignado en el inspector");
            return;
        }
        
        videoPlayer.playOnAwake = false;
        videoPlayer.isLooping = false;
        videoPlayer.prepareCompleted += OnVideoPrepared;
        videoPlayer.started += OnVideoStarted;
        
        if (videoScreenRenderer != null)
        {
            if (videoMaterial != null)
            {
                videoScreenRenderer.material = videoMaterial;
                Debug.Log("✅ Material asignado al video screen");
            }
            
            videoPlayer.targetMaterialRenderer = videoScreenRenderer;
            videoPlayer.targetMaterialProperty = "_MainTex";
            Debug.Log("✅ VideoPlayer configurado con material renderer");
        }
        else
        {
            Debug.LogWarning("⚠️ Video Screen Renderer no asignado");
        }
    }

    void OnVideoPrepared(VideoPlayer vp)
    {
        Debug.Log($"✅ Video preparado: {vp.clip.name}");
    }

    void OnVideoStarted(VideoPlayer vp)
    {
        Debug.Log($"▶️ Video iniciado: {vp.clip.name}");
    }

    // ==========================================================
    // CONTROL DE PANTALLA DE VIDEO
    // ==========================================================

    void HideVideoScreen()
    {
        if (videoScreenRenderer != null)
        {
            videoScreenRenderer.enabled = false;
            Debug.Log("📺 Pantalla de video ocultada");
        }
    }

    void ShowVideoScreen()
    {
        if (videoScreenRenderer != null)
        {
            videoScreenRenderer.enabled = true;
            Debug.Log("📺 Pantalla de video mostrada");
        }
    }

    // ==========================================================
    // CONTROL DE SIGUIENTE TREN
    // ==========================================================

    public void PlayNextTrain()
    {
        // Verificar si el botón está habilitado
        if (!isButtonEnabled)
        {
            Debug.Log("⛔ Botón A DESHABILITADO - No se puede usar ahora");
            return;
        }
        
        // Si ya hemos acabado todos los videos,
        // usar el botón "Siguiente" para mostrar el feedback
        if (allVideosCompleted && !feedbackShown)
        {
            Debug.Log("➡️ 'Siguiente' pulsado tras último tren: mostrando panel Likert");
            DisableButton();
            MostrarPanelLikert();
            return;
        }

        if (isPlayingSequence) 
        {
            Debug.Log("⏹️ No se puede cambiar tren (secuencia en curso)");
            return;
        }
        
        // Verificar que el tren esté detenido
        if (!isTrainStopped)
        {
            Debug.Log("🚂 Tren en movimiento - Espera a que se detenga");
            return;
        }

        Debug.Log($"➡️ Siguiente tren solicitado... Tren actual: {currentIndex + 1}");
        
        // Deshabilitar botón inmediatamente
        DisableButton();
        
        StartCoroutine(NextTrainSequence());
    }

    private IEnumerator NextTrainSequence()
    {
        if (isPlayingSequence) yield break;
        
        isPlayingSequence = true;
        
        // DESHABILITAR botón al iniciar secuencia
        DisableButton();
        Debug.Log("🚫 Botón A DESHABILITADO - Iniciando secuencia");
        
        Debug.Log($"🎬 Iniciando secuencia para tren {currentIndex + 2}");

        if (isTrainStopped)
        {
            Debug.Log("🚀 Tren detenido - Haciéndolo partir primero...");
            DepartTrainImmediately();
            yield return new WaitForSeconds(3f);
        }

        if (currentIndex >= trainVideos.Length - 1)
        {
            allVideosCompleted = true;
            Debug.Log("✅ Todos los videos completados. El próximo 'Siguiente' mostrará el feedback.");
            isPlayingSequence = false;
            
            // Habilitar botón para mostrar Likert
            EnableButton();
            Debug.Log("📝 Botón A HABILITADO para mostrar feedback");
            
            yield break;
        }

        yield return StartCoroutine(CompleteFadeCycle());

        currentIndex++;
        Debug.Log($"🎥 Preparando video {currentIndex + 1}/{trainVideos.Length}...");
        
        videoPlayer.clip = trainVideos[currentIndex].trainVideo;
        videoPlayer.Prepare();
        
        yield return new WaitUntil(() => videoPlayer.isPrepared);
        Debug.Log($"✅ Video {currentIndex + 1} preparado: {videoPlayer.clip.name}");

        ConfigureVideoAudio();

        Debug.Log($"🚂 Iniciando tren {currentIndex + 1}...");
        animator.SetTrigger("Arrived");
        PlayEngineSound();
        
        isPlayingSequence = false;
        
        // NO habilitar botón aquí - solo se habilitará después del video
        Debug.Log("⏳ Tren iniciado, botón permanece deshabilitado hasta que termine el video");
        
        Debug.Log($"✅ Tren {currentIndex + 1} iniciado");
    }

    // ==========================================================
    // CONTROL DEL TREN
    // ==========================================================

    void DepartTrainImmediately()
    {
        Debug.Log("⏩ Partida inmediata del tren...");
        
        HideVideoScreen();
        if (videoPlayer.isPlaying)
            videoPlayer.Stop();

        videoAlpha = 0f;
        UpdateVideoAlpha();

        PlayEngineSound();
        
        animator.SetTrigger("Depart");
        isTrainStopped = false;
    }

    public void PlayBrakeSound()
    {
        if (breakSound != null && !breakSound.isPlaying)
        {
            breakSound.Play();
            Debug.Log("🔊 Sonido de frenos");
        }
    }

    public void OnTrainStopped()
    {
        if (allVideosCompleted) return;

        Debug.Log("⏹️ Tren detenido - Animation Event recibido");
        
        StopEngineSound();
        isTrainStopped = true;
        
        // NO habilitar el botón aquí - solo después del video
        Debug.Log("⏳ Tren detenido, reproduciendo video...");
        
        StartCoroutine(PlayVideoWithFades());
    }

    void AutoDepartTrain()
    {
        if (!manualMode && isTrainStopped && !allVideosCompleted)
        {
            DepartTrainImmediately();
            
            Invoke(nameof(PrepareNextAutoTrain), 3f);
        }
    }

    void PrepareNextAutoTrain()
    {
        if (!manualMode && !allVideosCompleted)
        {
            if (currentIndex < trainVideos.Length - 1)
            {
                currentIndex++;
                StartCoroutine(NextTrainSequence());
            }
            else
            {
                allVideosCompleted = true;
                Debug.Log("🎬 TODOS LOS VIDEOS COMPLETADOS (Auto)");
            }
        }
    }

    // ==========================================================
    // CONTROL DE SONIDOS
    // ==========================================================

    public void StopEngineSound()
    {
        if (engineSound != null && engineSound.isPlaying)
        {
            engineSound.Stop();
            Debug.Log("🔇 Motor detenido");
        }
    }

    public void PlayEngineSound()
    {
        if (engineSound != null && !engineSound.isPlaying)
        {
            engineSound.Play();
            Debug.Log("🔊 Motor encendido");
        }
    }

    // ==========================================================
    // FEEDBACK FINAL - PANEL LIKERT
    // ==========================================================

    private void MostrarPanelLikert()
    {
        if (feedbackShown)
        {
            Debug.Log("ℹ️ El panel Likert ya fue mostrado");
            return;
        }
        feedbackShown = true;

        HideVideoScreen();
        if (videoPlayer != null && videoPlayer.isPlaying)
            videoPlayer.Stop();

        videoAlpha = 0f;
        UpdateVideoAlpha();
        StopEngineSound();

        if (likertPanel != null)
        {
            likertPanel.SetActive(true);
            Debug.Log("📝 Panel de feedback Likert ACTIVADO");
        }
        else
        {
            Debug.LogWarning("⚠️ likertPanel no asignado en TrainVideoManager");
        }
    }

    // ==========================================================
    // DEBUG EN PANTALLA - DESACTIVADO PARA VERSIÓN CLIENTE
    // ==========================================================

    /*
    void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 18;
        style.normal.textColor = Color.white;
        
        int yPos = 10;
        
        GUI.Label(new Rect(10, yPos, 500, 30), $"TREN: {currentIndex + 1}/{trainVideos.Length}", style);
        yPos += 25;
        
        GUI.Label(new Rect(10, yPos, 500, 30), $"ESTADO: {(isTrainStopped ? "🛑 DETENIDO" : "🚂 EN MOVIMIENTO")}", style);
        yPos += 25;
        
        GUI.Label(new Rect(10, yPos, 500, 30), $"VIDEO: {(videoPlayer.isPlaying ? "▶️ REPRODUCIENDO" : "⏸️ DETENIDO")}", style);
        yPos += 25;
        
        GUI.Label(new Rect(10, yPos, 500, 30), $"ALPHA VIDEO: {videoAlpha:F2}", style);
        yPos += 25;
        
        // Estado del audio
        GUI.Label(new Rect(10, yPos, 500, 30), $"AUDIO: {(ShouldMuteCurrentVideo() ? "🔇 SILENCIADO" : "🔊 ACTIVO")}", style);
        yPos += 25;
        
        // Estado del botón A - NUEVO
        string buttonStatus = isButtonEnabled ? "🟢 HABILITADO" : "🔴 DESHABILITADO";
        Color buttonColor = isButtonEnabled ? Color.green : Color.red;
        
        GUIStyle buttonStyle = new GUIStyle(GUI.skin.label);
        buttonStyle.fontSize = 16;
        buttonStyle.normal.textColor = buttonColor;
        
        GUI.Label(new Rect(10, yPos, 500, 30), $"BOTÓN A: {buttonStatus}", buttonStyle);
        yPos += 25;
        
        if (videoPlayer.clip != null)
        {
            string clipName = videoPlayer.clip.name;
            if (clipName.Length > 20) clipName = clipName.Substring(0, 20) + "...";
            GUI.Label(new Rect(10, yPos, 500, 30), $"CLIP: {clipName}", style);
            yPos += 25;
        }
        
        if (allVideosCompleted)
        {
            GUI.Label(new Rect(10, yPos, 500, 30), "🎬 ¡SECUENCIA COMPLETADA!", style);
            yPos += 25;
            
            if (!feedbackShown)
            {
                GUI.Label(new Rect(10, yPos, 500, 30), "📝 Presiona A para mostrar feedback", style);
            }
        }
    }
    */

    // ==========================================================
    // MÉTODOS PÚBLICOS PARA CONTROL DE AUDIO
    // ==========================================================
    
    public void MuteVideoByName(string videoName)
    {
        if (!videosToMute.Contains(videoName))
        {
            videosToMute.Add(videoName);
            
            if (GetCurrentVideoName() == videoName && videoPlayer != null)
            {
                ConfigureVideoAudio();
            }
            
            Debug.Log($"✅ Video añadido a lista de silencio: {videoName}");
        }
    }
    
    public void UnmuteVideoByName(string videoName)
    {
        if (videosToMute.Contains(videoName))
        {
            videosToMute.Remove(videoName);
            
            if (GetCurrentVideoName() == videoName && videoPlayer != null)
            {
                ConfigureVideoAudio();
            }
            
            Debug.Log($"✅ Video removido de lista de silencio: {videoName}");
        }
    }
    
    public void ToggleMuteCurrentVideo()
    {
        string currentName = GetCurrentVideoName();
        
        if (videosToMute.Contains(currentName))
        {
            UnmuteVideoByName(currentName);
        }
        else
        {
            MuteVideoByName(currentName);
        }
    }
    
    public void MuteAllVideos()
    {
        muteAllVideos = true;
        if (videoPlayer != null)
        {
            ConfigureVideoAudio();
        }
        Debug.Log("🔇 TODOS los videos silenciados");
    }
    
    public void UnmuteAllVideos()
    {
        muteAllVideos = false;
        if (videoPlayer != null)
        {
            ConfigureVideoAudio();
        }
        Debug.Log("🔊 Audio restaurado para todos los videos");
    }

    // ==========================================================
    // MÉTODOS PÚBLICOS EXISTENTES
    // ==========================================================
    
    public int GetCurrentTrainIndex()
    {
        return currentIndex;
    }
    
    public int GetTotalTrains()
    {
        return trainVideos.Length;
    }
    
    public bool IsSequenceCompleted()
    {
        return allVideosCompleted;
    }
    
    public void PlaySpecificTrain(int index)
    {
        if (index >= 0 && index < trainVideos.Length && !isPlayingSequence && !isFirstTrain)
        {
            currentIndex = index;
            allVideosCompleted = false;
            StartCoroutine(NextTrainSequence());
        }
    }
    
    public void ForceBlackScreen()
    {
        if (fadeCanvasGroup != null)
            fadeCanvasGroup.alpha = 1f;
    }
    
    public void ForceClearScreen()
    {
        if (fadeCanvasGroup != null)
            fadeCanvasGroup.alpha = 0f;
    }
}