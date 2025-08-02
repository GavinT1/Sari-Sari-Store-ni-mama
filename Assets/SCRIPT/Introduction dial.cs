using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class Introductiondial : MonoBehaviour
{
    public TextMeshProUGUI dialogueText;
    public GameObject dialogueBox;
    public GameObject Confirmationpanel;
    public GameObject tutorialPanel;

    [TextArea(3, 5)]
    public string[] dialogueLines;

    private int currentLine = 0;
    private bool isTyping = false;
    private Coroutine typingCoroutine;

    public float typingSpeed = 0.03f;

    void Start()
    {
        Confirmationpanel.SetActive(false); 
        tutorialPanel.SetActive(false); 
        ShowNextLine();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && dialogueBox.activeSelf)
        {
            OnDialogueBoxClicked();
        }
    }

    public void OnDialogueBoxClicked()
    {
        if (isTyping)
        {
            StopCoroutine(typingCoroutine);
            dialogueText.text = dialogueLines[currentLine];
            isTyping = false;
        }
        else
        {
            currentLine++;
            if (currentLine < dialogueLines.Length)
            {
                ShowNextLine();
            }
            else
            {
                dialogueBox.SetActive(false);
                Confirmationpanel.SetActive(true); 
            }
        }
    }

    void ShowNextLine()
    {
        typingCoroutine = StartCoroutine(TypeLine(dialogueLines[currentLine]));
    }

    IEnumerator TypeLine(string line)
    {
        isTyping = true;
        dialogueText.text = "";

        foreach (char letter in line.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
    }

    public void OnYesClicked()
    {
        dialogueBox.SetActive(false);
        Confirmationpanel.SetActive(false);
        tutorialPanel.SetActive(true);
    }

    public void OnNoClicked()
    {
        Confirmationpanel.SetActive(false);
        dialogueBox.SetActive(true);

        currentLine = dialogueLines.Length - 1;
        dialogueText.text = dialogueLines[currentLine];
    }
}
