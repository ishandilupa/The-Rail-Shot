using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum GameState { Start, Playing, GameOver }
    public GameState currentState;

    [Header("Score Tracking")]
    public int score;
    public int scoreMultiplier = 1;
    private int lastMilestone = 0;
    public int milestoneThreshold = 1000;

    [Header("Visual Shift (URP)")]
    public Volume globalVolume;
    private ColorAdjustments colorAdjustments;
    private ChromaticAberration chromaticAberration;

    [Header("Camera Shake")]
    public Transform mainCamera;
    private float shakeDuration = 0f;
    private float shakeMagnitude = 0.1f;
    private Vector3 originalCameraPos;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        // Extract overrides from the Post-Processing Volume
        if (globalVolume != null)
        {
            globalVolume.profile.TryGet(out colorAdjustments);
            globalVolume.profile.TryGet(out chromaticAberration);
        }
    }

    void Start()
    {
        currentState = GameState.Playing;
        if (mainCamera != null) originalCameraPos = mainCamera.localPosition;
    }

    void Update()
    {
        if (currentState != GameState.Playing) return;

        HandleCameraShake();
        HandleVisualShift();
    }

    public void AddScore(int amount)
    {
        score += amount * scoreMultiplier;
        
        // Trigger Chromatic Aberration burst on score
        if (chromaticAberration != null)
        {
            chromaticAberration.intensity.value = 1f;
        }

        if (score - lastMilestone >= milestoneThreshold)
        {
            lastMilestone += milestoneThreshold;
            IncreaseSpeedAndIntensity();
        }
    }

    public void TriggerCameraShake(float duration, float magnitude)
    {
        shakeDuration = duration;
        shakeMagnitude = magnitude;
    }

    private void HandleCameraShake()
    {
        if (shakeDuration > 0 && mainCamera != null)
        {
            mainCamera.localPosition = originalCameraPos + Random.insideUnitSphere * shakeMagnitude;
            shakeDuration -= Time.deltaTime;
        }
        else if (mainCamera != null)
        {
            shakeDuration = 0f;
            mainCamera.localPosition = Vector3.Lerp(mainCamera.localPosition, originalCameraPos, Time.deltaTime * 5f);
        }
    }

    private void HandleVisualShift()
    {
        // Smoothly decay chromatic aberration back to baseline
        if (chromaticAberration != null && chromaticAberration.intensity.value > 0.1f)
        {
            chromaticAberration.intensity.value = Mathf.Lerp(chromaticAberration.intensity.value, 0f, Time.deltaTime * 3f);
        }

        // Dynamically shift color grading based on score progress
        if (colorAdjustments != null)
        {
            float targetHue = Mathf.PingPong(score / 50f, 180f) - 90f; // Shifts between -90 and 90
            colorAdjustments.hueShift.value = Mathf.Lerp(colorAdjustments.hueShift.value, targetHue, Time.deltaTime * 0.5f);
        }
    }

    private void IncreaseSpeedAndIntensity()
    {
        // Logic to increase global speed, spawn rates, and visual intensity
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null) player.forwardSpeed += 2f;
    }
}
