using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class SetTextToMoney : MonoBehaviour
{
    private TextMeshProUGUI _tmp;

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
            _tmp.text = money.ToString("F1") + "K";
        }
        else
            _tmp.text = money.ToString("F0") + "$";
        
        if (money < 0f)
            _tmp.color = Color.red;
        else
            _tmp.color = Color.black;
        
    }
}
