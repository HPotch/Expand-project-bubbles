using UnityEngine;

public class XSizeToTime : MonoBehaviour
{
    private void Update()
    {
        transform.localScale = new Vector3(GameManager.Instance.time, 1f,1f);
    }
}
