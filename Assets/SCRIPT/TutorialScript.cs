using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TutorialScript : MonoBehaviour
{
    [TextArea(3, 5)]
    public string[] tutorialSteps;
    public TextMeshProUGUI tutorialText;
    public GameObject tutorialPanel;
    public Button nextButton;

    private int currentStep = 0;

    void Start()
    {
        if (tutorialSteps.Length > 0)
        {
            ShowStep(0);
            tutorialPanel.SetActive(true);
        }

        nextButton.onClick.AddListener(NextStep);
    }

    void ShowStep(int index)
    {
        tutorialText.text = tutorialSteps[index];
    }

    public void NextStep()
    {
        currentStep++;
        if (currentStep < tutorialSteps.Length)
        {
            ShowStep(currentStep);
        }
        else
        {
            tutorialPanel.SetActive(false); 
        }
    }
}
