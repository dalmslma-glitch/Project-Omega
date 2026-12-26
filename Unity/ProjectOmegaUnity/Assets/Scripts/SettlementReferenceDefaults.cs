using System.Collections.Generic;
using UnityEngine;

public static class SettlementReferenceDefaults
{
    // Selected major settlement anchors to begin map planning.
    // This is intentionally not represented as a complete gazetteer.
    public static List<RealWorldMapManifest.SettlementRecord> CreateSyrianStarterList()
    {
        return new List<RealWorldMapManifest.SettlementRecord>
        {
            Item("damascus-city", "damascus", "دمشق", "Damascus", 33.5138f, 36.2765f, RealWorldMapManifest.SettlementType.Capital, "Old city, Umayyad Mosque, dense historic fabric and modern districts."),
            Item("douma", "rif-dimashq", "دوما", "Douma", 33.5718f, 36.4020f, RealWorldMapManifest.SettlementType.City, "Damascus countryside urban fabric."),
            Item("zabadani", "rif-dimashq", "الزبداني", "Al-Zabadani", 33.7249f, 36.1000f, RealWorldMapManifest.SettlementType.Town, "Mountain valley and orchards."),
            Item("aleppo-city", "aleppo", "حلب", "Aleppo", 36.2021f, 37.1343f, RealWorldMapManifest.SettlementType.City, "Citadel, historic souks and dense urban quarters."),
            Item("manbij", "aleppo", "منبج", "Manbij", 36.5281f, 37.9549f, RealWorldMapManifest.SettlementType.City, "Northern Syrian inland town."),
            Item("homs-city", "homs", "حمص", "Homs", 34.7324f, 36.7137f, RealWorldMapManifest.SettlementType.City, "Central city and surrounding plains."),
            Item("palmyra", "homs", "تدمر", "Palmyra", 34.5570f, 38.2760f, RealWorldMapManifest.SettlementType.Landmark, "Oasis and archaeological desert landscape."),
            Item("hama-city", "hama", "حماة", "Hama", 35.1318f, 36.7515f, RealWorldMapManifest.SettlementType.City, "Orontes river and historic norias."),
            Item("latakia-city", "latakia", "اللاذقية", "Latakia", 35.5317f, 35.7901f, RealWorldMapManifest.SettlementType.City, "Mediterranean waterfront and coastal hills."),
            Item("tartus-city", "tartus", "طرطوس", "Tartus", 34.8890f, 35.8866f, RealWorldMapManifest.SettlementType.City, "Mediterranean harbor and coastal neighborhoods."),
            Item("idlib-city", "idlib", "إدلب", "Idlib", 35.9306f, 36.6339f, RealWorldMapManifest.SettlementType.City, "Northwestern agricultural region."),
            Item("raqqa-city", "raqqa", "الرقة", "Ar-Raqqah", 35.9528f, 39.0079f, RealWorldMapManifest.SettlementType.City, "Euphrates river city."),
            Item("deir-ez-zor-city", "deir-ez-zor", "دير الزور", "Deir ez-Zor", 35.3359f, 40.1408f, RealWorldMapManifest.SettlementType.City, "Euphrates riverbanks and desert edge."),
            Item("hasakah-city", "hasakah", "الحسكة", "Al-Hasakah", 36.4897f, 40.7500f, RealWorldMapManifest.SettlementType.City, "Jazira plain and river corridors."),
            Item("qamishli", "hasakah", "القامشلي", "Qamishli", 37.0521f, 41.2310f, RealWorldMapManifest.SettlementType.City, "Northeastern city near the border."),
            Item("daraa-city", "daraa", "درعا", "Daraa", 32.6189f, 36.1021f, RealWorldMapManifest.SettlementType.City, "Hauran plateau and basalt architecture."),
            Item("suweida-city", "as-suwayda", "السويداء", "As-Suwayda", 32.7089f, 36.5695f, RealWorldMapManifest.SettlementType.City, "Volcanic highlands and dark basalt buildings."),
            Item("quneitra-town", "quneitra", "القنيطرة", "Quneitra", 33.1250f, 35.8240f, RealWorldMapManifest.SettlementType.Town, "Golan highland landscape; use verified mapping and current access restrictions.")
        };
    }

    private static RealWorldMapManifest.SettlementRecord Item(string id, string region,
        string ar, string en, float lat, float lon,
        RealWorldMapManifest.SettlementType type, string notes)
    {
        return new RealWorldMapManifest.SettlementRecord
        {
            id = id, regionId = region, nameArabic = ar, nameEnglish = en,
            latitudeLongitude = new Vector2(lat, lon), type = type, visualNotes = notes
        };
    }
}
