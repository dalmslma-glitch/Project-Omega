using System.Collections.Generic;
using UnityEngine;

public static class RealWorldRegionDefaults
{
    // Approximate city/region reference coordinates for map indexing only.
    // They are not surveyed boundaries or finished playable map data.
    public static List<RealWorldRegionCatalog.RegionEntry> CreateStarterEntries()
    {
        return new List<RealWorldRegionCatalog.RegionEntry>
        {
            Syria("damascus", "دمشق", "Damascus", "SY01", "Urban", 33.5138f, 36.2765f),
            Syria("rif-dimashq", "ريف دمشق", "Rif Dimashq", "SY03", "Rural and mountain", 33.4520f, 36.3900f),
            Syria("aleppo", "حلب", "Aleppo", "SY02", "Historic urban and semi-arid", 36.2021f, 37.1343f),
            Syria("homs", "حمص", "Homs", "SY04", "Urban and steppe", 34.7324f, 36.7137f),
            Syria("hama", "حماة", "Hama", "SY05", "River city and agricultural plain", 35.1318f, 36.7515f),
            Syria("latakia", "اللاذقية", "Latakia", "SY06", "Mediterranean coast and mountains", 35.5317f, 35.7901f),
            Syria("tartus", "طرطوس", "Tartus", "SY10", "Mediterranean coast", 34.8890f, 35.8866f),
            Syria("idlib", "إدلب", "Idlib", "SY07", "Northwestern hills and farmland", 35.9306f, 36.6339f),
            Syria("raqqa", "الرقة", "Ar-Raqqah", "SY11", "Euphrates river and semi-arid plain", 35.9528f, 39.0079f),
            Syria("deir-ez-zor", "دير الزور", "Deir ez-Zor", "SY09", "Euphrates river and desert", 35.3359f, 40.1408f),
            Syria("hasakah", "الحسكة", "Al-Hasakah", "SY08", "Jazira plains and river valleys", 36.4897f, 40.7500f),
            Syria("daraa", "درعا", "Daraa", "SY12", "Hauran basalt plateau and farmland", 32.6189f, 36.1021f),
            Syria("as-suwayda", "السويداء", "As-Suwayda", "SY13", "Volcanic highlands", 32.7089f, 36.5695f),
            Syria("quneitra", "القنيطرة", "Quneitra", "SY14", "Golan highlands", 33.1250f, 35.8240f),

            London("london-greater", "لندن الكبرى", "Greater London", "Greater London region", 51.5072f, -0.1276f),
            London("westminster", "وستمنستر", "Westminster", "Central London historic district", 51.4975f, -0.1357f),
            London("city-of-london", "مدينة لندن", "City of London", "Historic financial district", 51.5155f, -0.0922f),
            London("camden", "كامدن", "Camden", "Urban and canal district", 51.5290f, -0.1255f),
            London("greenwich", "غرينتش", "Greenwich", "Riverfront and historic district", 51.4826f, 0.0077f),
            London("southwark", "ساوثوارك", "Southwark", "South bank urban district", 51.5035f, -0.0804f),
            London("tower-hamlets", "تاور هامليتس", "Tower Hamlets", "East London and docklands", 51.5203f, -0.0293f),
            London("kensington-chelsea", "كينسينغتون وتشيلسي", "Kensington and Chelsea", "Historic residential district", 51.4991f, -0.1938f),
            London("hackney", "هاكني", "Hackney", "Inner East London district", 51.5450f, -0.0553f),
            London("hammersmith-fulham", "هامرسميث وفولهام", "Hammersmith and Fulham", "West London riverside district", 51.4927f, -0.2339f)
        };
    }

    private static RealWorldRegionCatalog.RegionEntry Syria(string id, string ar, string en,
        string code, string landscape, float lat, float lon)
    {
        return new RealWorldRegionCatalog.RegionEntry
        {
            id = id, displayNameArabic = ar, displayNameEnglish = en,
            country = "Syria", administrativeArea = code,
            environmentProfileId = landscape,
            referenceNotes = "Starter geographic index only. Import verified local road, building, terrain and landmark datasets for accurate reconstruction.",
            mapCenterLatitudeLongitude = new Vector2(lat, lon),
            suggestedWorldScale = 1f
        };
    }

    private static RealWorldRegionCatalog.RegionEntry London(string id, string ar, string en,
        string area, float lat, float lon)
    {
        return new RealWorldRegionCatalog.RegionEntry
        {
            id = id, displayNameArabic = ar, displayNameEnglish = en,
            country = "United Kingdom", administrativeArea = area,
            environmentProfileId = "Temperate urban",
            referenceNotes = "Starter geographic index only. Import verified local road, building, terrain and landmark datasets for accurate reconstruction.",
            mapCenterLatitudeLongitude = new Vector2(lat, lon),
            suggestedWorldScale = 1f
        };
    }
}
