using UnityEngine;

public class CharacterIdentity : MonoBehaviour
{
    public string characterName = "Soldier";
    [TextArea] public string roleDescription;
    public int squadNumber = 1;

    public void SetIdentity(string newName, string description, int number)
    {
        characterName = string.IsNullOrWhiteSpace(newName) ? "Soldier" : newName;
        roleDescription = description;
        squadNumber = Mathf.Max(1, number);
    }
}
