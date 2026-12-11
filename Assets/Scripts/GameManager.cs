using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;

public class GameManager : MonoBehaviour
{
    // Instance
    public static GameManager Instance;

    [Header("Settings")]
    [SerializeField] private float gameTime = 90f; // In seconds
    [SerializeField] private Transform bubbleParent; // Transform that contains all bubbles
    [SerializeField] private TextMeshProUGUI endText;
    [SerializeField] private Volume gradientVolume;
    [SerializeField] private float gradientMaxPopChance = 15f;
    [SerializeField] private float sentimentGrowSpeed = 0.08f; // sentiment per second
    [SerializeField] private float popSentimentInfluenceMultiplier = 0.333f; // minus sentiment per size
    [SerializeField] private float popMoneyInfluenceMultiplier = 50f; // minus money per size
    [SerializeField] private float moneyMultiplier = 1f; // Money per bubblesize per second
    [SerializeField] private float popChanceDecay = 0.5f;
    [SerializeField] private float popChanceAddPerPop = 1.5f;
    [SerializeField] private float maxPopChance = 20f;
    public float timeMultiplier = 1f;

    [Header("References")]
    public float sentiment = 0.5f; // Is always between 0 and 1
    public float money = 0;
    public int bubbleCount = 0;
    public float totalBubbleSize = 0f;
    public float popChance = 1f;
    public float time = 0f;
    public Bubble previousPoppedBubble = null;
    public bool ended = false;

    // Private variables
    private float _currentTime = 0f;

    public void PoppedBubble(Bubble b)
    {
        sentiment -= b.size * popSentimentInfluenceMultiplier;
        sentiment = Mathf.Clamp01(sentiment);
        money -= b.size * popMoneyInfluenceMultiplier * popChance;
        popChance += popChanceAddPerPop * b.size;
        previousPoppedBubble = b;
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
        SetGradient();
        EndLogic();
    }

    private void HandleTime()
    {
        _currentTime += Time.deltaTime * timeMultiplier;
        time = _currentTime / gameTime;
        
        if (_currentTime > gameTime && !ended)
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
        money += totalBubbleSize * moneyMultiplier * Time.deltaTime * timeMultiplier;
        sentiment += sentimentGrowSpeed * Time.deltaTime * timeMultiplier;
        sentiment = Mathf.Clamp01(sentiment);

        popChance -= popChanceDecay * Time.deltaTime * timeMultiplier;
        popChance = Mathf.Clamp(popChance, 1f, maxPopChance);
    }

    private void SetGradient()
    {
        gradientVolume.weight = ended ? 0f : popChance / gradientMaxPopChance;
    }

    private void GameEnd(){
        endText.text = $"Game end\n Final sentiment: {sentiment}\n Final money: {money}";
        endText.enabled = true;
        Time.timeScale = 0f;
        ended = true;
    }

    private void EndLogic()
    {
        if ((ended && Mouse.current.leftButton.wasPressedThisFrame) ||
            Keyboard.current.rKey.wasPressedThisFrame)
                SceneManager.LoadScene("Start", LoadSceneMode.Single);
    }
}
