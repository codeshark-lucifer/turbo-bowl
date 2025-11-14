using System;
using UnityEngine;
using Unity.Mathematics;

[Serializable]
public struct Wave
{
    public float amplitude;   // Wave height
    public float wavelength;  // Distance between crests
    public float speed;       // Wave speed multiplier
    public Vector2 direction; // 2D direction
    public float phaseOffset; // Optional phase offset
}

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else if (Instance != this) Destroy(this);
    }

    [Header("Global Settings")]
    public float depth = 5f;
    public float gravity = 9.81f;

    [Header("Waves")]
    public Wave[] waves;

    private float timeOffset = 0f;

    private void Update()
    {
        //if(!GameManager.Instance.IsStated) return;
        timeOffset += Time.deltaTime;
    }

    // Returns just the y displacement (wave height)
    public float GetWaveHeightWeight(float x, float z)
    {
        float height = 0f;

        foreach (var wave in waves)
        {
            if (wave.amplitude <= 0f) continue;

            Vector2 dir = wave.direction.normalized;

            float k = 2f * Mathf.PI / wave.wavelength; // Wavenumber
            float omega = Mathf.Sqrt(gravity * k * math.tanh(k * depth)); // Angular frequency

            float phase = k * (dir.x * x + dir.y * z) - omega * timeOffset * wave.speed + wave.phaseOffset;
            height += wave.amplitude * Mathf.Sin(phase);
        }

        return height;
    }

    // Returns full 3D Gerstner wave displacement
    public Vector3 GetWaveDisplacement(float x, float z)
    {
        Vector3 displacement = Vector3.zero;

        foreach (var wave in waves)
        {
            if (wave.amplitude <= 0f) continue;

            Vector2 dir = wave.direction.normalized;

            float k = 2f * Mathf.PI / wave.wavelength;
            float omega = Mathf.Sqrt(gravity * k * math.tanh(k * depth));

            float phase = k * (dir.x * x + dir.y * z) - omega * timeOffset * wave.speed + wave.phaseOffset;

            displacement.x += wave.amplitude * dir.x * Mathf.Cos(phase);
            displacement.z += wave.amplitude * dir.y * Mathf.Cos(phase);
            displacement.y += wave.amplitude * Mathf.Sin(phase);
        }

        return displacement;
    }
}
