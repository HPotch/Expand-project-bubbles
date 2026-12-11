using System.Collections;
using UnityEngine;

public class ChainTrail : MonoBehaviour
{
    public Vector2 startPos, endPos;

    [SerializeField] private float time = 0.3f, waitTime = 0.5f;
    [SerializeField] private AnimationCurve curve;

    private void Awake()
    {
        StartCoroutine(AnimatePosRoutine());
    }

    private IEnumerator AnimatePosRoutine()
    {
        float timer = 0f;

        while (timer < time)
        {
            timer += Time.deltaTime;

            transform.position = Vector2.Lerp(startPos, endPos, curve.Evaluate(timer / time));

            yield return null;
        }

        yield return new WaitForSeconds(waitTime);
        Destroy(gameObject);
    }
}
