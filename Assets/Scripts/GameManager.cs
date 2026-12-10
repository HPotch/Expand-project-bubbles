using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Instance
    public static GameManager Instance;

    [Header("Settings")]
    [SerializeField] private float gameTime = 90f; // In seconds
    [SerializeField] private Transform bubbleParent; // Transform that contains all bubbles
    [SerializeField] private TextMeshProUGUI endText;
    [SerializeField] private float sentimentGrowSpeed = 0.08f; // sentiment per second
    [SerializeField] private float popSentimentInfluenceMultiplier = 0.333f; // minus sentiment per size
    [SerializeField] private float popMoneyInfluenceMultiplier = 50f; // minus money per size
    [SerializeField] private float moneyMultiplier = 1f; // Money per bubblesize per second
    [SerializeField] private float popChanceDecay = 0.5f;
    [SerializeField] private float popChanceAddPerPop = 1.5f;

    [Header("References")]
    public float sentiment = 0.5f; // Is always between 0 and 1
    public float money = 0;
    public int bubbleCount = 0;
    public float totalBubbleSize = 0f;
    public float popChance = 1f;
    public float time = 0f;

    // Private variables
    private float _currentTime = 0f;
    private bool _ended = false;

    public void PoppedBubble(float size)
    {
        sentiment -= size * popSentimentInfluenceMultiplier;
        sentiment = Mathf.Clamp01(sentiment);
        money -= size * popMoneyInfluenceMultiplier * popChance;
        popChance += popChanceAddPerPop * size;
    }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        endText.enabled = false;
    }

    private void Update()
    {
        HandleTime();
        GetBubbleInfo();
        SetValues();
        EndLogic();
    }

    private void HandleTime()
    {
        _currentTime += Time.deltaTime;
        time = _currentTime / gameTime;
        
        if (_currentTime > gameTime && !_ended)
            GameEnd();
    }

    private void GetBubbleInfo()
    {
        bubbleCount = 0;
        totalBubbleSize = 0f;
        foreach (Bubble b in bubbleParent.GetComponentsInChildren<Bubble>())
        {
            bubbleCount++;
            totalBubbleSize += b.size;
        }
    }

    private void SetValues()
    {
        money += totalBubbleSize * moneyMultiplier * Time.deltaTime;
        sentiment += sentimentGrowSpeed * Time.deltaTime;
        sentiment = Mathf.Clamp01(sentiment);

        popChance -= popChanceDecay * Time.deltaTime;
        popChance = Mathf.Max(popChance, 1f);
    }

    private void GameEnd(){
        endText.text = $"Game end\n final sentiment: {sentiment}\n Final money: {money}";
        endText.enabled = true;
        Time.timeScale = 0f;
        _ended = true;
    }

    private void EndLogic()
    {
        if ((_ended && Mouse.current.leftButton.wasPressedThisFrame) ||
            Keyboard.current.rKey.wasPressedThisFrame)
                SceneManager.LoadScene("Start", LoadSceneMode.Single);
    }
}
