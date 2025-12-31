using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class DialogueManager : MonoBehaviour
{
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI dialogueText;
    public Animator animator;
    public Button continueButton; // Button for "Continue"
    public Transform responseButtonParent; // Parent object for response buttons
    public Button responseButtonPrefab; // Prefab for player response buttons

    private string currentSentence = "";
    private Queue<string> sentences;
    private bool isTyping = false;
    private Dialogue currentDialogue; 

    public Button responseAButton;
    public Button responseBButton;


    void Start()
    {
        sentences = new Queue<string>();

        // Ensure the continue button is initially hidden
        if (continueButton != null)
        {
            continueButton.onClick.AddListener(DisplayNextSentence);
            continueButton.gameObject.SetActive(false);
        }
    }

    public void StartDialogue(Dialogue dialogue)
{
    SoundManager.instance.PlayDialogueStart();
    Debug.Log($"StartDialogue() called for: {dialogue.name}");
    Debug.Log($"Number of sentences: {dialogue.sentences.Length}");
    Debug.Log($"Number of responses: {(dialogue.responses != null ? dialogue.responses.Count : 0)}");

    currentDialogue = dialogue;

    animator.SetBool("IsOpen", true);
    FindObjectOfType<PlayerController>().canMove = false; // Disable player movement

    nameText.text = dialogue.name;
    sentences.Clear();

    foreach (string sentence in dialogue.sentences)
    {
        Debug.Log($"Adding sentence to queue: {sentence}");
        sentences.Enqueue(sentence);
    }

    DisplayNextSentence();
}



   public void DisplayNextSentence()
{
    Debug.Log("DisplayNextSentence() called."); // Debug log for method call
    if (isTyping)
    {
        Debug.Log("Currently typing, skipping."); // Debug log for skipping due to typing
        return;
    }

    // If there are no sentences left
    if (sentences.Count == 0)
    {
        Debug.Log("No sentences left in the queue."); // Debug log when sentences are finished
        // Check if there are responses
        if (currentDialogue.responses != null && currentDialogue.responses.Count > 0)
        {
            Debug.Log("Responses found, calling ShowResponses().");
            ShowResponses(); // Show response buttons
        }
        else
        {
            Debug.Log("No responses found. Ending dialogue.");
            EndDialogue(); // End dialogue normally if no responses
        }
        return;
    }

    // Display the next sentence
    string sentence = sentences.Dequeue();
    Debug.Log($"Dequeueing sentence: {sentence}"); // Debug log for dequeued sentence
    StopAllCoroutines();
    StartCoroutine(TypeSentence(sentence));
}


IEnumerator TypeSentence(string sentence)
{
    isTyping = true;
    dialogueText.text = "";
    continueButton.gameObject.SetActive(false); // Hide the continue button while typing

    foreach (char letter in sentence.ToCharArray())
    {
        dialogueText.text += letter;
        yield return new WaitForSeconds(0.02f); // Adjust typing speed as needed
    }

    isTyping = false;

    // Show the continue button if there are more sentences left
    continueButton.gameObject.SetActive(sentences.Count >= 0);

    Debug.Log($"Typing complete. Sentences remaining: {sentences.Count}");
}


   void ShowResponses()
{
    Debug.Log("ShowResponses() called."); // Debug log for method call

    continueButton.gameObject.SetActive(false); // Hide the Continue button
    ClearResponseButtons(); // Clear existing buttons

    if (currentDialogue.responses == null || currentDialogue.responses.Count == 0)
    {
        Debug.LogWarning("No responses available for this dialogue.");
        return;
    }

     // Set Button A
    responseAButton.gameObject.SetActive(true);
    responseAButton.GetComponentInChildren<TextMeshProUGUI>().text = currentDialogue.responses[0].responseText;
    responseAButton.onClick.RemoveAllListeners();
    responseAButton.onClick.AddListener(() => SelectResponse(currentDialogue.responses[0]));

    // Set Button B
    responseBButton.gameObject.SetActive(true);
    responseBButton.GetComponentInChildren<TextMeshProUGUI>().text = currentDialogue.responses[1].responseText;
    responseBButton.onClick.RemoveAllListeners();
    responseBButton.onClick.AddListener(() => SelectResponse(currentDialogue.responses[1]));
}

   void SelectResponse(Response response)
{
    Debug.Log("Response selected: " + response.responseText); // Debug log for selected response

    ClearResponseButtons(); // Clear response buttons

    if (response.nextDialogue != null)
    {
        StartDialogue(response.nextDialogue); // Start the next dialogue if available
    }
    else
    {
        EndDialogue(); // End dialogue if no next dialogue
    }
}


    void ClearResponseButtons()
    {
        // foreach (Transform child in responseButtonParent)
        // {
        //     Destroy(child.gameObject);
        // }

        responseAButton.gameObject.SetActive(false);
        responseBButton.gameObject.SetActive(false);
    }

 void EndDialogue()
{
    Debug.Log("Ending dialogue."); // Debug log for ending dialogue

    animator.SetBool("IsOpen", false); // Close the dialogue box
    FindObjectOfType<PlayerController>().canMove = true; // Re-enable player movement

     if (currentDialogue != null && currentDialogue.name == "RusselFinalDialogue")
    {
        SceneManager.LoadScene("EndCutsceneScene"); // your final scene
        return;
    }

    // Hide the Continue button
    if (continueButton != null)
    {
        continueButton.gameObject.SetActive(false);
        continueButton.onClick.RemoveAllListeners(); // Clear listeners
    }

    responseAButton.gameObject.SetActive(false);
    responseBButton.gameObject.SetActive(false);

    if (currentDialogue.nextDialogue != null)
    {
        StartDialogue(currentDialogue.nextDialogue);
        return;
    }

}



}
