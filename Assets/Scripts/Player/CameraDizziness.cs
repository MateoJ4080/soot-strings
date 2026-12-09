using UnityEngine;
using UnityEngine.Rendering;

public class CameraDizziness : MonoBehaviour
{
    [SerializeField] private Transform _camPivot;
    [SerializeField] private Transform _dizzinessPivot;
    private bool _isDizzy;

    // Wobble
    [SerializeField] private Vector2 _wobbleAmount;
    [SerializeField] private float _wobbleFrequency;
    [SerializeField] private float _wobbleTransitionSpeed;
    private float _wobbleWeight;
    private float _wobbleTime;

    // Global Volume
    [SerializeField] private Volume _dizzyVolume;
    [SerializeField] private float _volumeWeightMin;
    [SerializeField] private float _volumeWeightMax;
    [SerializeField] private float _volumeFrequency;
    [SerializeField] private float _volumeTransitionSpeed;

    void Start()
    {
        _dizzyVolume.enabled = true;
    }

    void LateUpdate()
    {
        ApplyDizzinessWobble();
        ApplyDizzyVolume();
    }

    private void ApplyDizzinessWobble()
    {
        _wobbleWeight = Mathf.MoveTowards(_wobbleWeight, _isDizzy ? 1 : 0, Time.deltaTime * _wobbleTransitionSpeed);

        _wobbleTime += Time.deltaTime * _wobbleFrequency;

        float randomX = (Mathf.PerlinNoise(10f, _wobbleTime) - 0.5f) * 2f;
        float randomZ = (Mathf.PerlinNoise(20f, _wobbleTime) - 0.5f) * 2f;

        float x = randomX * _wobbleAmount.x * _wobbleWeight;
        float z = randomZ * _wobbleAmount.y * _wobbleWeight;

        _dizzinessPivot.localRotation = Quaternion.Euler(x, 0f, z);
    }

    private void ApplyDizzyVolume()
    {
        float t = Mathf.PingPong(Time.time * _volumeFrequency, 1f);
        t = Mathf.SmoothStep(0f, 1f, t);
        var target = _isDizzy ? Mathf.Lerp(_volumeWeightMin, _volumeWeightMax, t) : 0;

        _dizzyVolume.weight = Mathf.MoveTowards(_dizzyVolume.weight, target, Time.deltaTime * _volumeTransitionSpeed);
    }

    public void SetDizziness(bool value)
    {
        _isDizzy = value;
    }
}
