// THESE BUBBLES:

// Physical:
// - Grow over time, setting are under "Size"
// - Pop when:
//      - You click on them
//      - They overlap with another bubble to much, setting: popRange
// - Move away from the cursor, settings are under "Mouse motion"
// - Cannot spawn inside other bubbles (so bubble spawns become significantly less when the screen is filled)

// Visual:
// - Change color based on their size, setting: colorGradient
// - Pop up when appearing, settings are under "Appear Animation"
// - Spawn a chain effect whenever the pop was caused by a chain, settings are under "Chain"
// - Animate out when popped, settings are under "Pop Animation"
// - Do a little jiggle based on velocity, settings are under "Sprite Animation"

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

[RequireComponent(typeof(Rigidbody2D))]
public class Bubble : MonoBehaviour
{
    public UnityEvent onPop;

    [NonSerialized] public float size;

    [Header("Size")]
    [SerializeField] private Vector2 minMaxSize = new Vector2(1f, 300f); // In units
    [SerializeField] private Vector2 minMaxStartSize = new Vector2(1f, 100f); // In units
    [SerializeField] private Vector2 minMaxGrowSpeed = new Vector2(1f, 20f); // In units/second
    [SerializeField] private float sizeMultiplier = 1f;

    [Header("Pop")]
    [SerializeField] private float popRange = 0.1f; // How far the bubble can be inside another bubble before a pop
    [SerializeField] private float popTime = 0.5f; // How long popRange has to be exceeded (in seconds)
    [SerializeField] private float maxRandomPopChance = 40f; // Every second, percent chance
    [SerializeField] private AnimationCurve randomPopCurve;

    [Header("Mouse motion")]
    [SerializeField] private float maxMouseInfluenceDistance = 2f; // Max distance for the mouse to have influence on the motion of this buble
    [SerializeField] private AnimationCurve mouseInfluenceCurve; // Influence follows this curve, x:0 = 0 distance, x:1 = maxMouseInfluecneDistance
    [SerializeField] private float mouseInfluence = 1f; // How much the mouse influences the motion of this bubble
    
    [Header("Color")]
    [SerializeField] private Gradient colorGradient;

    [Header("Sprite Animation")]
    [SerializeField] private float spriteAnimMultiplier = 0.5f; // Size increase per unit/second
    [SerializeField] private float spriteAnimSmoothness = 10f; // Lerps with this * deltaTime
    [SerializeField] private float mouseHoverInfluence = 2f; // How much the bubble grows / shrinks on mouse enter / leave
    [SerializeField] private Color hoverColor = Color.gray; // Additional

    [Header("Pop Animation")]
    [SerializeField] private float popAnimTime;
    [SerializeField] private AnimationCurve popAnimSizeCurve;
    [SerializeField] private GameObject popPrefab;
    [SerializeField] private CameraShake.Shake popShake;

    [Header("Chain")]
    [SerializeField] private float chainThreshold = 0.8f;
    [SerializeField] private GameObject chainPrefab;
    [SerializeField] private float chainTime = 0.5f;

    [Header("Appear Animation")]
    [SerializeField] private AnimationCurve appearCurve;
    [SerializeField] private float appearTime = 1f;

    [Header("Particles")]
    [SerializeField] private float particleSpawnPerSize = 10f;

    [Header("Audio")]
    [SerializeField] private AudioManager.AudioSettings popAudio, hoverAudio, chainAudio, appearAudio;


    // References
    private SpriteRenderer _sr;
    private Rigidbody2D _rb;
    private ParticleSystem _ps;
    private List<Bubble> contacts = new List<Bubble>();

    // Private variables
    private float _growSpeed, _t, _popTimer, _randomPopTimer, _spriteSizeMultiplier = 0f;
    private Vector2 _mousePos, _posV2, _prevPos, _velocity, _smoothedVelocity, _smoothedAcceleration, _prevMousePos;
    private bool _mouseOver = false, _popping = false, _poppedByClick = false;


    private void Awake()
    {
        // Get references
        _sr = GetComponent<SpriteRenderer>();
        if (!_sr) _sr = GetComponentInChildren<SpriteRenderer>();
        _rb = GetComponent<Rigidbody2D>();
        _ps = GetComponentInChildren<ParticleSystem>();

        _sr.enabled = false; // Start hidden

        // Set variables
        size = Random.Range(minMaxStartSize.x, minMaxStartSize.y);
        _growSpeed = Random.Range(minMaxGrowSpeed.x, minMaxGrowSpeed.y);
    }

    private void Start()
    {
        // Pop immediatly if inside another bubble
        foreach (Bubble b in transform.parent.GetComponentsInChildren<Bubble>())
            if (CheckDistance(b))
            {
                Destroy(gameObject);
                return;
            }
        
        _sr.enabled = true; // Show
        _sr.transform.localScale = Vector3.zero; // Start at 0 size
        StartCoroutine(AppearRoutine()); // Play appear animation (only applies to sprite)


        // Reset all velocity variables
        _prevPos = transform.position;
        _velocity = Vector2.zero;
        _smoothedAcceleration = Vector2.zero;
        _smoothedVelocity = Vector2.zero;
    }

    private IEnumerator AppearRoutine()
    {
        float timer = 0f;

        while (timer < appearTime)
        {
            timer += Time.deltaTime;
            _spriteSizeMultiplier = appearCurve.Evaluate(timer / appearTime);

            yield return null;
        }
        _spriteSizeMultiplier = 1f;
    }

    private void Update()
    {
        if (_popping || GameManager.Instance.ended) return;
        // Set variables
        _t = Mathf.InverseLerp(minMaxSize.x, minMaxSize.y, size);
        _mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
        _posV2 = new Vector2(transform.position.x, transform.position.y);
        _velocity = _posV2 - _prevPos;

        // Physical changes
        Grow();
        SetSize();
        Simulate();
        MouseAnimation();
        CheckPop();

        // Visual changes
        SetColor();
        SetSpriteSize();
        SetParticleAmount();

        // Set final variables
        _prevPos = transform.position;
        _prevMousePos = _mousePos;
    }

    private void Grow()
    {
        size += _growSpeed * Time.deltaTime * GameManager.Instance.timeMultiplier;
        size = Mathf.Clamp(size, minMaxSize.x, minMaxSize.y);
    }

    private void Simulate()
    {
        MoveAwayFromCursor();
        // Todo: simulate velocity
    }

    private void MoveAwayFromCursor()
    {
        Vector2 localMousePos = _mousePos - _posV2;
        if (localMousePos.magnitude > maxMouseInfluenceDistance) return;

        float t = localMousePos.magnitude / maxMouseInfluenceDistance;
        float influence = mouseInfluenceCurve.Evaluate(t) * mouseInfluence;

        _rb.AddForce(-localMousePos.normalized * influence);
    }

    private void MouseAnimation()
    {
        float mouseDistance = (_mousePos - _posV2).magnitude;

        // Hover
        if (mouseDistance < size * sizeMultiplier * 0.5f){
            if (!_mouseOver)
            {
                _smoothedAcceleration += GetMouseVelocity() * mouseHoverInfluence * Time.deltaTime;
                AudioManager.Instance.PlayAudioSettings(hoverAudio);
            }
            
            _mouseOver = true;
            return;
        }

        // No hover
        if (_mouseOver)
            _smoothedAcceleration -= GetMouseVelocity() * mouseHoverInfluence * Time.deltaTime;
        
        _mouseOver = false;
    }

    private Vector2 GetMouseVelocity()
    {
        return (_mousePos - _prevMousePos).normalized;
    }

    private void CheckPop()
    {
        MousePop();
        RandomPop();
        DistancePop();
    }

    private void MousePop()
    {
        if (_mouseOver && Mouse.current.leftButton.wasPressedThisFrame)
        {
            _poppedByClick = true;
            Pop();
        }
    }

    private void RandomPop()
    {
        _randomPopTimer += Time.deltaTime * GameManager.Instance.timeMultiplier;
        if(_randomPopTimer > 1f)
        {
            float sample = randomPopCurve.Evaluate(size / minMaxSize.y);
            if (Random.Range(0f, 100f) < maxRandomPopChance * sample * GameManager.Instance.popChance)
                Pop();
            _randomPopTimer = 0f;
        }
    }

    private void DistancePop()
    {
        if (_popTimer > popTime)
        {
            Pop();
            return;
        }

        foreach (Bubble b in new List<Bubble>(contacts))
        {
            // Check bubbles existence
            if (b == null)
            {
                contacts.Remove(b);
                continue;
            }

            // Pop when closer than popRange
            if (CheckDistance(b)) return;
        }
        // If no bubbles are close enough, reset the timer
        _popTimer = 0f;
    }

    private bool CheckDistance(Bubble b)
    {
        if (b == this) return false;
        
        float distance = (b.transform.position - transform.position).magnitude;
        float minDistance = (size + b.size) / 2f * sizeMultiplier - popRange;
        if (distance < minDistance)
        {
            _popTimer += Time.deltaTime * GameManager.Instance.timeMultiplier;
            return true;
        }
        return false;
    }

    private void Pop()
    {
        StartCoroutine(PopAnimation());
        _popping = true;
        AudioManager.Instance.PlayAudioSettings(popAudio);
    }

    private IEnumerator PopAnimation()
    {
        // StartEffects
        CameraShake.Instance.StartScreenShake(popShake);
        SpawnChain();

        // Setup variables
        float timer = 0f;
        Vector2 spriteStartSize = _sr.transform.localScale;

        // Animation
        while (timer < popAnimTime)
        {
            timer += Time.deltaTime;
            float t = timer / popAnimTime;
            float sizeSample = popAnimSizeCurve.Evaluate(t);
            _sr.transform.localScale = spriteStartSize * sizeSample;
            yield return null;
        }

        // EndEffects
        SpawnPop();

        // Event and destroy
        GameManager.Instance.PoppedBubble(this);

        _sr.enabled = false;
        onPop.Invoke();
        yield return new WaitForSeconds(chainTime);
        Destroy(gameObject);
    }

    private void SpawnChain()
    {
        // Check against these statements:
        if (GameManager.Instance.popChance < 1 + chainThreshold) return;
        if (GameManager.Instance.previousPoppedBubble == null) return;
        if (_poppedByClick) return;

        // If it went through, spawn a chain
        GameObject chainObject = Instantiate(chainPrefab, transform.root);
        chainObject.transform.position = GameManager.Instance.previousPoppedBubble.transform.position;
        ChainTrail ct = chainObject.GetComponent<ChainTrail>();
        ct.endPos = transform.position;
        ct.startPos = GameManager.Instance.previousPoppedBubble.transform.position;

        AudioManager.Instance.PlayAudioSettings(chainAudio);
    }

    private void SpawnPop()
    {
        GameObject popObject = Instantiate(popPrefab, transform.root);
        popObject.transform.position = transform.position;
        popObject.transform.localScale *= size;
    }

    private void SetSize()
    {
        transform.localScale = new Vector3(size, size, 1f) * sizeMultiplier;
    }

    private void SetColor()
    {
        _sr.color = colorGradient.Evaluate(_t) + (_mouseOver ? hoverColor : Color.clear);
    }

    private void SetSpriteSize()
    {
        Vector2 targetAcceleration = _velocity - _smoothedVelocity;
        _smoothedAcceleration = Vector2.Lerp(_smoothedAcceleration, targetAcceleration, spriteAnimSmoothness * Time.deltaTime);
        _smoothedVelocity += _smoothedAcceleration;

        float velocityAngle = Mathf.Atan2(_smoothedVelocity.y, _smoothedVelocity.x);
        _sr.transform.eulerAngles = new Vector3(0f, 0f, velocityAngle * Mathf.Rad2Deg);


        _sr.transform.localScale = _spriteSizeMultiplier * new Vector3(
            1f + _smoothedVelocity.magnitude * spriteAnimMultiplier,
            1f - _smoothedVelocity.magnitude * spriteAnimMultiplier,
            1f
        );
    }

    private void SetParticleAmount()
    {
        if (!_ps) return;
        ParticleSystem.EmissionModule emission = _ps.emission;
        emission.rateOverTime = particleSpawnPerSize * size;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Bubble b = collision.transform.GetComponent<Bubble>();
        if (b != null)
            contacts.Add(b);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        Bubble b = collision.transform.GetComponent<Bubble>();
        if (b != null)
           contacts.Remove(b);
    }
}

