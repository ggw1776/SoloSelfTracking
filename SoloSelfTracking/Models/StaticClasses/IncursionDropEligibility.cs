using SoloSelfTracking.Models;
using SoloSelfTracking.Utilities;

namespace SoloSelfTracking.Models.StaticClasses;

public static class IncursionDropEligibility
{
    private static readonly Dictionary<string, Func<IncursionRecord, bool>>
        Rules = new(StringComparer.OrdinalIgnoreCase)
        {
            //atziri

            ["Atziri's Promise"] = IsNormalAtziri,
            ["Atziri's Step"] = IsNormalAtziri,
            ["Doryani's Invitation"] = IsNormalAtziri,
            ["Doryani's Catalyst"] = IsNormalAtziri,
            ["Pledge of Hands"] = IsNormalAtziri,

            //uber
            ["Atziri's Disfavour"] = IsUberAtziri,
            ["Atziri's Acuity"] = IsUberAtziri,
            ["Atziri's Splendour"] = IsUberAtziri,
            ["Atziri's Reflection"] = IsUberAtziri,
            ["Atziri's Rule"] = IsUberAtziri,
            ["The Vertex"] = IsUberAtziri,
            ["Beauty"] = IsUberAtziri,
            ["Greater Spell Echo Support"] = IsUberAtziri,

            ["Triumvirate Authority"] = CanAccessAtziri,
            ["Chasing Risk"] = CanAccessAtziri,
            ["Sacrificial Garb"] = CanAccessAtziri,

            ["Apep's Slumber"] = temple =>
                IsNormalRoom(temple, "Toxic Grove"),

            ["Apep's Supremacy"] = temple =>
                IsUpgradedRoom(temple, "Toxic Grove"),

            ["Coward's Chains"] = temple =>
                IsNormalRoom(temple, "Hybridisation Chamber"),

            ["Coward's Legacy"] = temple =>
                IsUpgradedRoom(temple, "Hybridisation Chamber"),

            ["Architect's Hand"] = temple =>
                IsNormalRoom(temple, "Defense Research Lab"),

            ["Slavedriver's Hand"] = temple =>
                IsUpgradedRoom(temple, "Defense Research Lab"),

            ["Story of the Vaal"] = temple =>
                IsNormalRoom(temple, "Crucible of Flame"),

            ["Fate of the Vaal"] = temple =>
                IsUpgradedRoom(temple, "Crucible of Flame"),

            ["Mask of the Spirit Drinker"] = temple =>
                IsNormalRoom(temple, "Sanctum of Immortality"),

            ["Mask of the Stitched Demon"] = temple =>
                IsUpgradedRoom(temple, "Sanctum of Immortality"),

            ["Dance of the Offered"] = temple =>
                IsNormalRoom(temple, "Conduit of Lightning"),

            ["Omeyocan"] = temple =>
                IsUpgradedRoom(temple, "Conduit of Lightning"),

            ["Soul Catcher"] = temple =>
                IsNormalRoom(temple, "Museum of Artefacts"),

            ["Soul Ripper"] = temple =>
                IsUpgradedRoom(temple, "Museum of Artefacts"),

            ["Sacrificial Heart"] = temple =>
                IsNormalRoom(temple, "Glittering Halls"),

            ["Zerphi's Heart"] = temple =>
                IsUpgradedRoom(temple, "Glittering Halls"),

            ["Tempered Flesh"] = temple =>
                IsNormalRoom(temple, "Glittering Halls"),

            ["Transcendent Flesh"] = temple =>
                IsUpgradedRoom(temple, "Glittering Halls"),

            ["Tempered Mind"] = temple =>
                IsNormalRoom(temple, "Glittering Halls"),

            ["Transcendent Mind"] = temple =>
                IsUpgradedRoom(temple, "Glittering Halls"),

            ["Tempered Spirit"] = temple =>
                IsNormalRoom(temple, "Glittering Halls"),

            ["Transcendent Spirit"] = temple =>
                IsUpgradedRoom(temple, "Glittering Halls"),

            ["Royal Visage"] = temple =>
                CanAccessAtziri(temple) &&
                temple.AreaLevel >= 81,

            ["Soul Core of Instability"] = temple =>
                CanAccessAtziri(temple) &&
                temple.AreaLevel >= 80,

            ["Soul Core of Intellect"] = temple =>
                IsUberAtziri(temple),

            ["Soul Core of Might"] = temple =>
                IsUberAtziri(temple),

            ["Soul Core of Finesse"] = temple =>
                IsUberAtziri(temple),

            // need these or else old records don't play nice
            ["String of Servitude"] = _ => false,
            ["Ambition"] = _ => false,

            ["Vial of Awakening"] = _ => false,
            ["Vial of Consequence"] = _ => false,
            ["Vial of Dominance"] = _ => false,
            ["Vial of Fate"] = _ => false,
            ["Vial of the Ghost"] = _ => false,
            ["Vial of the Ritual"] = _ => false,
            ["Vial of Sacrifice"] = _ => false,
            ["Vial of Summoning"] = _ => false,
            ["Vial of Transcendence"] = _ => false
        };

    public static bool? IsEligible(KillRecord record, string itemName)
    {
        if (record is not IncursionRecord temple)
            return null;

        if (temple.AreaLevel <= 0)
            return null;

        if (Rules.TryGetValue(itemName, out var rule))
            return rule(temple);

        var item = ItemIndex.FindItem(itemName);

        if (item == null || item is Unique)
            return null;

        return true;
    }

    private static bool IsUberTemple(IncursionRecord temple)
    {
        return temple.AreaLevel >= 84 &&
               HasRoom(temple, "Cradle of Creation");
    }

    private static bool CanAccessAtziri(IncursionRecord temple)
    {
        return HasOpenRoom(temple, "Apex of Atzoatl");
    }

    private static bool IsNormalAtziri(IncursionRecord temple)
    {
        return CanAccessAtziri(temple) &&
               !IsUberTemple(temple);
    }

    private static bool IsUberAtziri(IncursionRecord temple)
    {
        return CanAccessAtziri(temple) &&
               IsUberTemple(temple);
    }


    private static bool IsNormalRoom(
        IncursionRecord temple,
        string roomName)
    {
        return !IsUberTemple(temple) &&
               HasOpenRoom(temple, roomName);
    }

    private static bool IsUpgradedRoom(
        IncursionRecord temple,
        string roomName)
    {
        return IsUberTemple(temple) &&
               HasOpenRoom(temple, roomName);
    }

    private static bool HasOpenRoom(
        IncursionRecord temple,
        string roomName)
    {
        return temple.OpenRooms.Any(room =>
            string.Equals(
                room.Name,
                roomName,
                StringComparison.OrdinalIgnoreCase));
    }

    private static bool HasRoom(
        IncursionRecord temple,
        string roomName)
    {
        return temple.OpenRooms
            .Concat(temple.ObstructedRooms)
            .Any(room =>
                string.Equals(
                    room.Name,
                    roomName,
                    StringComparison.OrdinalIgnoreCase));
    }
}