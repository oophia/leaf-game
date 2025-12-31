using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

[System.Serializable]
public class EndCutsceneLine
{
    public string speaker;
    [TextArea(2, 4)]
    public string line;
}

public class EndCutsceneManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject blackScreenPanel;
    public GameObject dialoguePanel;
    public GameObject endScreenPanel;

    [Header("UI Elements")]
    public TextMeshProUGUI speakerText;
    public TextMeshProUGUI dialogueText;
    public Button continueButton;

    [Header("Dialogue")]
    public CutsceneLine[] lines;
    public float typingSpeed = 0.03f;

    private int index = 0;
    private bool isTyping = false;
    private Coroutine typingCoroutine;

    void Start()
    {
        blackScreenPanel.SetActive(true);
        dialoguePanel.SetActive(false);
        endScreenPanel.SetActive(false);

        StartCoroutine(BeginCutscene());
    }

    IEnumerator BeginCutscene()
    {
        yield return new WaitForSeconds(1f); // black screen pause

        blackScreenPanel.SetActive(false);
        dialoguePanel.SetActive(true);

        continueButton.onClick.AddListener(NextLine);
        typingCoroutine = StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        isTyping = true;
        dialogueText.text = "";
        speakerText.text = lines[index].speaker;

        foreach (char c in lines[index].line)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
    }

    public void NextLine()
    {
        if (isTyping)
        {
            StopCoroutine(typingCoroutine);
            dialogueText.text = lines[index].line;
            speakerText.text = lines[index].speaker;
            isTyping = false;
            return;
        }

        index++;

        if (index < lines.Length)
        {
            typingCoroutine = StartCoroutine(TypeLine());
        }
        else
        {
            StartCoroutine(ShowEndScreen());
        }
    }

    IEnumerator ShowEndScreen()
    {
        dialoguePanel.SetActive(false);
        yield return new WaitForSeconds(1f);
        endScreenPanel.SetActive(true);
    }

    public void ReturnToTitle()
    {
        SceneManager.LoadScene("TitleScreen");
    }
}
