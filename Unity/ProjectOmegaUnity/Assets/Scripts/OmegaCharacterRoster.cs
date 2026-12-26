using System;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Inspector-wired roster for the two approved PROJECT OMEGA heroes.
/// Assign the original character prefabs and portrait sprites in Unity.
/// </summary>
[Serializable]
public class OmegaCharacterSlot
{
    public string characterId;
    public string displayName;
    [TextArea] public string roleDescription;
    public int squadNumber;
    public GameObject characterRoot;
    public CharacterIdentity identity;
    public Sprite portrait;

    public void Apply()
    {
        if (characterRoot != null) characterRoot.SetActive(true);
        if (identity != null)
            identity.SetIdentity(displayName, roleDescription, squadNumber);
    }
}

[Serializable]
public class OmegaCharacterChangedEvent : UnityEvent<int, string> { }

public class OmegaCharacterRoster : MonoBehaviour
{
    [Header("Assign the original 3D character prefabs and portraits here")]
    public OmegaCharacterSlot[] characters =
    {
        new OmegaCharacterSlot {
            characterId = "saqr",
            displayName = "الصقر",
            roleDescription = "قائد الفريق",
            squadNumber = 1
        },
        new OmegaCharacterSlot {
            characterId = "barq",
            displayName = "البرق",
            roleDescription = "مساعد القائد",
            squadNumber = 2
        }
    };

    [Min(0)] public int selectedIndex;\n    [Tooltip("Keep both heroes visible together in the lobby showcase.")]\n    public bool showAllCharactersInLobby = true;
    public OmegaCharacterChangedEvent onCharacterChanged;

    public OmegaCharacterSlot Selected
    {
        get
        {
            if (characters == null || characters.Length == 0) return null;
            selectedIndex = Mathf.Clamp(selectedIndex, 0, characters.Length - 1);
            return characters[selectedIndex];
        }
    }

    private void Awake()
    {
        ApplySelection(selectedIndex);
    }

    public void SelectSaqr() => ApplySelection(0);
    public void SelectBarq() => ApplySelection(1);

    public void ApplySelection(int index)
    {
        if (characters == null || characters.Length == 0) return;
        selectedIndex = Mathf.Clamp(index, 0, characters.Length - 1);

        for (int i = 0; i < characters.Length; i++)
        {
            OmegaCharacterSlot slot = characters[i];
            if (slot == null) continue;
            if (slot.characterRoot != null)
                slot.characterRoot.SetActive(showAllCharactersInLobby || i == selectedIndex);
        }

        OmegaCharacterSlot selected = Selected;
        if (selected == null) return;
        selected.Apply();
        onCharacterChanged?.Invoke(selectedIndex, selected.displayName);
    }
}
