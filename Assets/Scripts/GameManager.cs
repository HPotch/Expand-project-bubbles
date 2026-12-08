using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Instance
    public static GameManager Instance;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    [Header("Settings")]
    [SerializeField] private float gameTime = 90f; // In seconds

    [Header("References")]
    public float sentiment = 0.5f; // Is always between 0 and 1
    public int money = 0;

    private float _currentTime = 0f;

    private void Update()
    {
        HandleTime();
    }

    private void HandleTime()
    {
        _currentTime += Time.deltaTime;
        if (_currentTime > gameTime)
            print($"Game end, final sentiment: {sentiment}. Final money: {money}");
    }
}
