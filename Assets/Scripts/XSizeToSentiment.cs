using UnityEngine;

public class XSizeToSentiment : MonoBehaviour
{
    private void Update()
    {
        transform.localScale = new Vector3(GameManager.Instance.sentiment, 1f,1f);
    }
}
