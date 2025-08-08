using UnityEngine;

public class AutoTimeScaleAdjuster : MonoBehaviour
{
    [Header("Simulation Settings")]
    public float minFpsUpperBound = 30f;
    public float incrementFactor = 1.1f;
    public float minFpsLowerBound = 15f;
    public float decrementFactor = 0.9f;
    public float checkInterval = 0.5f;

    [Header("Debug")]
    public float currentFps;
    public float currentTimeScale;

    private float timeSinceLastCheck = 0f;

    void Start()
    {
        Time.timeScale = 1f;
        currentTimeScale = Time.timeScale;
        Application.targetFrameRate = -1; // unbegrenzt
    }

    void Update()
    {
        // FPS berechnen über real vergangene Zeit
        currentFps = 1f / Time.unscaledDeltaTime;
        timeSinceLastCheck += Time.unscaledDeltaTime;

        if (timeSinceLastCheck >= checkInterval)
        {
            if (currentFps > minFpsUpperBound)
            {
                // Erhöhe TimeScale
                Time.timeScale *= incrementFactor;
                currentTimeScale = Time.timeScale;

                //Debug.Log($"[TimeScale Up] New TimeScale: {Time.timeScale:F2} | FPS: {currentFps:F1}");
            }
            else if (currentFps < minFpsLowerBound)
            {
                // Erhöhe TimeScale
                Time.timeScale *= decrementFactor;
                currentTimeScale = Time.timeScale;

               // Debug.Log($"[TimeScale Down] New TimeScale: {Time.timeScale:F2} | FPS: {currentFps:F1}");
            }

            timeSinceLastCheck = 0f;
        }
    }
}