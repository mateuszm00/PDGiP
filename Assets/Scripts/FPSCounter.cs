using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Linq;

public class FPSCounter : MonoBehaviour
{
    [SerializeField] private TMP_Text fpsText;
    [SerializeField] private float updateInterval = 0.5f;

    private int frames = 0;
    private float accumTime = 0;
    private List<float> frameTimeBuffer = new List<float>();
    private const int BufferSize = 100;

    void Start() => fpsText ??= GetComponent<TMP_Text>();

    void Update()
    {
        float dt = Time.unscaledDeltaTime;
        frames++;
        accumTime += dt;

        frameTimeBuffer.Add(dt);
        if (frameTimeBuffer.Count > BufferSize) frameTimeBuffer.RemoveAt(0);

        if (accumTime >= updateInterval)
        {
            float fps = frames / accumTime;
            float ms = (fps > 0) ? (1000f / fps) : 0;
            
            float low1Percent = 0;
            if (frameTimeBuffer.Count > 0)
            {
                int count = Mathf.Max(1, Mathf.RoundToInt(frameTimeBuffer.Count * 0.01f));
                var slowest = frameTimeBuffer.OrderByDescending(t => t).Take(count).ToList();
                low1Percent = slowest.Count / slowest.Sum();
            }

            if (fpsText != null)
                fpsText.text = $"{fps:F1} FPS ({ms:F1} ms)\n1% Low: {low1Percent:F1}";
            
            frames = 0;
            accumTime = 0;
        }
    }
}
