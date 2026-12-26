using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class CharacterSelectedEvent : UnityEvent<string> { }

public class LobbyCharacterSelect : MonoBehaviour
{
    [Tooltip("Use the approved character names: Al-Saqr and Al-Barq.")]
    public string[] availableCharacters = { "الصقر", "البرق" };
    public int selectedIndex;
    public CharacterSelectedEvent onCharacterSelected;

    public string SelectedCharacter
    {
        get
        {
            if (availableCharacters == null || availableCharacters.Length == 0)
                return string.Empty;

            selectedIndex = Mathf.Clamp(selectedIndex, 0, availableCharacters.Length - 1);
            return availableCharacters[selectedIndex];
        }
    }

    public void SelectCharacter(int index)
    {
        if (availableCharacters == null || availableCharacters.Length == 0) return;
        selectedIndex = Mathf.Clamp(index, 0, availableCharacters.Length - 1);
        OmegaSaveSystem.SetSelectedCharacter(selectedIndex);
        onCharacterSelected?.Invoke(SelectedCharacter);
    }

    private void Awake()
    {
        OmegaSaveSystem.Load();
        if (availableCharacters != null && availableCharacters.Length > 0)
            selectedIndex = Mathf.Clamp(OmegaSaveSystem.SelectedCharacterIndex, 0, availableCharacters.Length - 1);
        onCharacterSelected?.Invoke(SelectedCharacter);
    }

    public void SelectSaqr() => SelectCharacter(0);
    public void SelectBarq() => SelectCharacter(1);
}
