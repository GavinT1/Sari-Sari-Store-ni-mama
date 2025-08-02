using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class AfterShow : MonoBehaviour
{
    public GameObject playNowButton;

    void Start()
    {
        playNowButton.SetActive(false);
        StartCoroutine(ShowButtonAfterDelay());
    }

    IEnumerator ShowButtonAfterDelay()
    {
        yield return new WaitForSeconds(10f);
        playNowButton.SetActive(true);
    }

    public void LoadGameplay()
    {
        SceneManager.LoadScene("TrialRun");
    }
}
