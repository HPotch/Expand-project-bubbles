using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class IntroManager : MonoBehaviour
{
    [SerializeField] private Bubble small, big;
    [SerializeField] private TextMeshProUGUI startText;
    [SerializeField] private GameObject[] smallObjects, bigObjects;

    public void StartBig()
    {
        StartCoroutine(StartBigRoutine());
    }

    private IEnumerator StartBigRoutine()
    {
        yield return new WaitForSeconds(1f);
        big.gameObject.SetActive(true);

        foreach (GameObject go in smallObjects)
            go.SetActive(false);
        foreach (GameObject go in bigObjects)
            go.SetActive(true);
    }

    public void StartGame()
    {
        StartCoroutine(StartGameRoutine());
        StartCoroutine(ShowStartText());
    }

    private IEnumerator ShowStartText()
    {
        yield return new WaitForSeconds(0.3f);
        foreach (GameObject go in bigObjects)
            go.SetActive(false);
        
        float timer = 0f;
        startText.color = Color.clear;
        startText.enabled = true;

        while (timer < 0.5f)
        {
            timer += Time.deltaTime;
            startText.color = new Color (1,1,1, timer / 0.5f);
            yield return null;
        }
        startText.color = Color.white;
        
    }

    private IEnumerator StartGameRoutine()
    {
        yield return new WaitForSeconds(2.5f);
        SceneManager.LoadScene("Main", LoadSceneMode.Single);
    }
}
