using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewDialogue", menuName = "Dialogue System/Dialogue")]
public class Dialogue : ScriptableObject
{
    public string name;

    [TextArea(3, 10)]
    public string[] sentences;

    public List<Response> responses; // List of player responses for branching

    public Item requiredItem; // Item required for special dialogue
    public Dialogue itemMissingDialogue;
    public Dialogue itemHasDialogue;

    public Dialogue nextDialogue;

    public Item rewardItem; // Item the player gets after completing the quest
}

[System.Serializable]
public class Response
{
    public string responseText; // Text for the player's response
    public Dialogue nextDialogue; // The next dialogue to trigger
}
