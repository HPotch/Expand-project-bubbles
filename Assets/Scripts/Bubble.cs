// These bubbles:
// - Grow over time, setting are under "Size"
// - Pop when:
//      - You click on them
//      - They overlap with another bubble to much, setting: popRange
// - Move away from the cursor, settings are under "Mouse motion"
// - Cannot spawn inside other bubbles (so bubble spawns become significantly less when the screen is filled)
// - Change color based on their size, setting: colorGradient

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

[RequireComponent(typeof(Rigidbody2D))]
public class Bubble : MonoBehaviour
{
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

    // References
    private SpriteRenderer _sr;
    private Rigidbody2D _rb;
    private List<Bubble> contacts = new List<Bubble>();

    // Private variables
    private float _growSpeed, _t, _popTimer, _randomPopTimer;
    private Vector2 _mousePos, _posV2, _prevPos, _velocity, _smoothedVelocity, _smoothedAcceleration, _prevMousePos;
    private bool _mouseOver = false, _popping = false;


    private void Awake()
    {
        // Get references
        _sr = GetComponent<SpriteRenderer>();
        if (!_sr) _sr = GetComponentInChildren<SpriteRenderer>();
        _rb = GetComponent<Rigidbody2D>();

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

        // Reset all velocity variables
        _prevPos = transform.position;
        _velocity = Vector2.zero;
        _smoothedAcceleration = Vector2.zero;
        _smoothedVelocity = Vector2.zero;
    }

    private void Update()
    {
        if (_popping) return;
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

        // Set final variables
        _prevPos = transform.position;
        _prevMousePos = _mousePos;
    }

    private void Grow()
    {
        size += _growSpeed * Time.deltaTime;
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
                _smoothedAcceleration += GetMouseVelocity() * mouseHoverInfluence * Time.deltaTime;
            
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
            Pop();
    }

    private void RandomPop()
    {
        _randomPopTimer += Time.deltaTime;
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
            _popTimer += Time.deltaTime;
            return true;
        }
        return false;
    }

    private void Pop()
    {
        StartCoroutine(PopAnimation());
        _popping = true;
    }

    private IEnumerator PopAnimation()
    {
        // Camerashake
        CameraShake.Instance.StartScreenShake(popShake);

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

        // Spawn pop opbject
        GameObject popObject = Instantiate(popPrefab, transform.root);
        popObject.transform.position = transform.position;
        popObject.transform.localScale *= size;

        // Event and destroy
        GameManager.Instance.PoppedBubble(size);
        Destroy(gameObject);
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


        _sr.transform.localScale = new Vector3(
            1f + _smoothedVelocity.magnitude * spriteAnimMultiplier,
            1f - _smoothedVelocity.magnitude * spriteAnimMultiplier,
            1f
        );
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


