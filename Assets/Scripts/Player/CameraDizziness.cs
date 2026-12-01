using UnityEngine;

public class CameraDizziness : MonoBehaviour
{
    [SerializeField] private Transform _camPivot;
    [SerializeField] private Transform _dizzinessPivot;

    [SerializeField] private Vector2 _wobbleAmount;
    [SerializeField] private float _wobbleFrequency;
    [SerializeField] private float _wobbleTransitionSpeed;
    private bool _isDizzy;
    private float _wobbleWeight;
    private float _wobbleTime;
    private Quaternion _baseRotation;

    void LateUpdate()
    {
        ApplyDizzinessWobble();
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

    public void SetDizziness(bool value)
    {
        _isDizzy = value;
    }
}
