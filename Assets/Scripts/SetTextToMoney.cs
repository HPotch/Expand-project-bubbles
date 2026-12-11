using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class SetTextToMoney : MonoBehaviour
{
    [SerializeField] private Color goodColor = Color.green, badColor = Color.red, inRedColor;
    [SerializeField] private float colorSmoothness = 30f;
        
    private TextMeshProUGUI _tmp;
    private float _prevMoney = 0f;
    private Color targetColor = Color.black;

    private void Awake()
    {
        _tmp = GetComponent<TextMeshProUGUI>();
    }

    private void Update()
    {
        float money = GameManager.Instance.money;
        if (money >= 1000)
        {
            money = money / 1000f;
            _tmp.text = money.ToString("F2") + "K";
        }
        else
            _tmp.text = money.ToString("F0") + "$";

        if (money < _prevMoney) targetColor = badColor;
        targetColor = Color.Lerp(targetColor, goodColor, colorSmoothness * Time.deltaTime);
        _tmp.color = targetColor + (money < 0f ? inRedColor : Color.clear);

        _prevMoney = money;
    }
}
