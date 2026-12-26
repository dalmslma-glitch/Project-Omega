using System;
using UnityEngine;

[CreateAssetMenu(fileName = "RealWorldMapManifest", menuName = "Project Omega/Real World Map Manifest")]
public class RealWorldMapManifest : ScriptableObject
{
    [Serializable]
    public class SettlementRecord
    {
        public string id;
        public string regionId;
        public string nameArabic;
        public string nameEnglish;
        public Vector2 latitudeLongitude;
        public SettlementType type;
        [TextArea] public string visualNotes;
    }

    public enum SettlementType { Capital, City, Town, Village, Landmark, MilitaryArea }

    public string countryName;
    public SettlementRecord[] settlements;

    public SettlementRecord FindSettlement(string id)
    {
        if (settlements == null) return null;
        foreach (SettlementRecord item in settlements)
            if (item != null && item.id == id) return item;
        return null;
    }
}
