using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[System.Serializable]
public class CutsceneLine
{
    public string speaker;
    [TextArea(2, 4)] public string line;
}

public class CutsceneManager : MonoBehaviour
{
    public GameObject cutsceneCanvas;
    public TextMeshProUGUI speakerText;
    public TextMeshProUGUI dialogueText;
    public Button continueButton;
    public CutsceneLine[] lines;
    public float typingSpeed = 0.03f;

    private int index = 0;
    private bool isTyping = false;
    private bool lineJustRevealed = false;
    private Coroutine typingCoroutine;

    void Start()
    {
        if (lines == null || lines.Length == 0)
        {
            Debug.LogError("No cutscene lines assigned!");
            return;
        }

        cutsceneCanvas.SetActive(true);
        continueButton.onClick.AddListener(NextLine);
        typingCoroutine = StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        isTyping = true;
        lineJustRevealed = false;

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
    Debug.Log("NextLine clicked!");

    if (isTyping)
    {
        StopAllCoroutines();
        dialogueText.text = lines[index].line;
        speakerText.text = lines[index].speaker;
        isTyping = false;
        return;
    }

    index++;

    // 🛑 Check BEFORE starting TypeLine
    if (index < lines.Length)
    {
        StartCoroutine(TypeLine());
    }
    else
    {
        // ✅ Stop the button from doing anything else
        continueButton.interactable = false;

        // ⏳ Wait 1 second then go to game scene
        StartCoroutine(EndCutscene());
    }
}


    IEnumerator EndCutscene()
    {
        Debug.Log("Ending cutscene...");
        yield return new WaitForSeconds(1f);

        string nextSceneName = "GameScene";

        if (Application.CanStreamedLevelBeLoaded(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.LogError("Scene '" + nextSceneName + "' not found! Add it to Build Settings.");
        }
    }
}
