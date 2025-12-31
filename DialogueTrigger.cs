using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    public List<Dialogue> dialogues; // List of dialogues for the NPC
    public float interactionDistance = 2f; // Distance to trigger dialogue
    private Transform player;
    private bool playerInRange = false;
    private int currentDialogueIndex = 0; // Track the current dialogue set

    public GameObject worldTalkPrompt; // drag in the floating GameObject

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform; // Ensure player has "Player" tag
    }

    void Update()
    {
        if (player == null) return;

        // Check if the player is within the interaction distance
        float distance = Vector3.Distance(transform.position, player.position);
        playerInRange = distance <= interactionDistance;

        // Show or hide the floating prompt
        if (worldTalkPrompt != null)
        {
            worldTalkPrompt.SetActive(playerInRange);
        }

        if (playerInRange && Input.GetKeyDown(KeyCode.E)) // Press 'E' to interact
        {
            TriggerDialogue();
        }
    }

    public void TriggerDialogue()
{
    if (dialogues == null || dialogues.Count == 0) 
    {
        Debug.LogWarning($"{gameObject.name} has no assigned dialogues!");
        return;
    }

    Dialogue currentDialogue = dialogues[currentDialogueIndex]; // Get the current dialogue

    Debug.Log($"Triggering dialogue with: {currentDialogue.name}");

    // Check if this dialogue requires an item
    if (currentDialogue.requiredItem != null) // Now checking if requiredItem (Item) is set
    {
        Debug.Log($"Checking for required item: {currentDialogue.requiredItem.itemName}");

        if (!InventoryManager.Instance.HasItem(currentDialogue.requiredItem)) // Pass an Item instead of a string
        {
            // If the player doesn't have the required item, show the alternative dialogue
            if (currentDialogue.itemMissingDialogue != null)
            {
                Debug.Log("Player is missing the required item. Switching to missing item dialogue.");
                currentDialogue = currentDialogue.itemMissingDialogue;
            }
            else
            {
                Debug.Log("No item-missing dialogue available. Ending interaction.");
                return;
            }
        }
        else
        {
            if (currentDialogue.itemHasDialogue != null)
            {
                currentDialogue = currentDialogue.itemHasDialogue;
            }
        }
    }

    // ✅ Give reward if one exists (regardless of required item logic)
    if (currentDialogue.rewardItem != null)
    {
        Debug.Log($"Giving player: {currentDialogue.rewardItem.itemName}");
        InventoryManager.Instance.AddItem(currentDialogue.rewardItem);
    }

    FindObjectOfType<DialogueManager>().StartDialogue(currentDialogue);
    currentDialogueIndex = (currentDialogueIndex + 1) % dialogues.Count;
}



    void OnDrawGizmosSelected()
    {
        // Optional: Visualize the interaction radius in the editor
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, interactionDistance);
    }
}
