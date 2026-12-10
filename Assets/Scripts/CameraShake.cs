using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance;
    
    [Serializable]
    public enum ShakeMode{Additive, Override, Skip}

    [Serializable]
    public class Shake
    {
        public Vector3 offsetIntensity;
        public float duration, endSmoothing;
        public ShakeMode offsetMode, durationMode;
    }

    [SerializeField] private float fovSmoothness = 20f;
    [SerializeField] private AnimationCurve shakeCurve;
    
    private Vector3 _startOffset, _offsetIntensity;
    private float _endSmooth, _timer, _startFov;
    private Camera _cam;

    private void Awake()
    {
        _cam = GetComponent<Camera>();
        _startFov = _cam.fieldOfView;
        _startOffset = transform.position;


        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void StartScreenShake(Shake shake)
    {
        switch (shake.offsetMode)
        {
            case ShakeMode.Additive:
                if (_timer < 0f) _offsetIntensity = shake.offsetIntensity;
                else _offsetIntensity += shake.offsetIntensity;
                break;
            case ShakeMode.Override:
                _offsetIntensity = shake.offsetIntensity;
                break;
            case ShakeMode.Skip:
                if (_timer < 0f) _offsetIntensity = shake.offsetIntensity;
                break;
        }

        switch (shake.durationMode)
        {
            case ShakeMode.Additive:
                _timer = Mathf.Max(_timer, 0f) + shake.duration;
                break;
            case ShakeMode.Override:
                _timer = shake.duration;
                break;
            case ShakeMode.Skip:
                if (_timer < 0f) _timer = shake.duration;
                break;
        }
        
        _endSmooth = shake.endSmoothing;
    }

    public void SetFov(float fov)
    {
        _cam.fieldOfView = fov;
    }

    private void Update()
    {
        HandleShake();
        HandleFov();
    }

    private void HandleShake()
    {
        if (_timer >= 0f)
        {
            // Set smoothing and shake amounts
            float smoothing = Mathf.Min(_timer * (1f / _endSmooth), 1f);
            Vector3 intensity = new Vector3(
                shakeCurve.Evaluate(Mathf.Clamp01(_offsetIntensity.x)),
                shakeCurve.Evaluate(Mathf.Clamp01(_offsetIntensity.y)),
                shakeCurve.Evaluate(Mathf.Clamp01(_offsetIntensity.z)));

            Vector3 shakePos = new Vector3(
                Random.Range(-intensity.x, intensity.x),
                Random.Range(-intensity.y, intensity.y),
                Random.Range(-intensity.z, intensity.z)) * smoothing;

            // Apply shake
            transform.position = _startOffset + shakePos;
        }
        else
            transform.position = _startOffset;
        
        _timer -= Time.deltaTime;
    }

    private void HandleFov()
    {
        _cam.fieldOfView = Mathf.Lerp(_cam.fieldOfView, _startFov, fovSmoothness * Time.deltaTime);
    }
}
