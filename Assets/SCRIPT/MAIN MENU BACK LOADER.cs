using UnityEngine;
using UnityEngine.SceneManagement;

public class MAINMENUBACKLOADER : MonoBehaviour
{
    public void LoadMainMenu()
    {
        SceneManager.LoadScene("SampleScene");
    }
}

