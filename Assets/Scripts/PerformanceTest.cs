using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class PerformanceTest : MonoBehaviour
{
    public float averageFps = 0, low1PercentFps = 0;

    public IEnumerator MeasureFPS(int seconds)
    {
        int oldVSync = QualitySettings.vSyncCount;
        int oldLimit = Application.targetFrameRate;
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = -1;

        List<float> frameTimes = new List<float>();
        float end = Time.unscaledTime + seconds;
        while (Time.unscaledTime < end)
        {
            frameTimes.Add(Time.unscaledDeltaTime);
            yield return null;
        }
        
        if (frameTimes.Count > 0)
        {
            averageFps = frameTimes.Count / frameTimes.Sum();
            int lowCount = Mathf.Max(1, Mathf.RoundToInt(frameTimes.Count * 0.01f));
            var slowest = frameTimes.OrderByDescending(t => t).Take(lowCount).ToList();
            low1PercentFps = slowest.Count / slowest.Sum();
        }

        QualitySettings.vSyncCount = oldVSync;
        Application.targetFrameRate = oldLimit;
        Debug.Log($"Performance Test: Avg {averageFps:F1}, 1% Low {low1PercentFps:F1}");
    }
}
