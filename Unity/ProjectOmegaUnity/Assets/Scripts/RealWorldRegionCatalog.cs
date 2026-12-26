using System;
using UnityEngine;

[CreateAssetMenu(fileName = "RealWorldRegionCatalog", menuName = "Project Omega/Real World Region Catalog")]
public class RealWorldRegionCatalog : ScriptableObject
{
    [Serializable]
    public class RegionEntry
    {
        public string id;
        public string displayNameArabic;
        public string displayNameEnglish;
        public string country;
        public string administrativeArea;
        public string environmentProfileId;
        [TextArea] public string referenceNotes;
        public Vector2 mapCenterLatitudeLongitude;
        [Min(0.1f)] public float suggestedWorldScale = 1f;
    }

    [Header("Catalog entries — create one entry per playable district/city")]
    public RegionEntry[] regions;

    public RegionEntry FindById(string id)
    {
        if (regions == null || string.IsNullOrWhiteSpace(id)) return null;
        foreach (RegionEntry region in regions)
            if (region != null && string.Equals(region.id, id, StringComparison.OrdinalIgnoreCase))
                return region;
        return null;
    }

    public RegionEntry[] FindByCountry(string country)
    {
        if (regions == null) return Array.Empty<RegionEntry>();
        return Array.FindAll(regions, r => r != null &&
            string.Equals(r.country, country, StringComparison.OrdinalIgnoreCase));
    }
}
