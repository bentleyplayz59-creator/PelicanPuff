using System;
using StardewValley;

namespace BentleyPlayz.PelicanPuff;

/// <summary>Shared IDs and charge helpers for the PelicanPuff device item.</summary>
internal static class PuffItem
{
    public const string ItemId = "BentleyPlayz.PelicanPuff_Device";
    public const string QualifiedId = "(O)" + ItemId;
    public const string MailId = "BentleyPlayz.PelicanPuff_PierreIntro";
    public const string TextureAsset = "Mods/BentleyPlayz.PelicanPuff/Device";
    public const string ChargeKey = "BentleyPlayz.PelicanPuff/Charge";
    public const int MaxCharge = 100;
    public const int SparkleCost = 10;

    public static bool IsDevice(Item? item)
    {
        return item is not null && item.QualifiedItemId == QualifiedId;
    }

    /// <summary>Items with no stored charge are treated as fully charged.</summary>
    public static int GetCharge(Item item)
    {
        if (item.modData.TryGetValue(ChargeKey, out string raw) && int.TryParse(raw, out int value))
            return Math.Clamp(value, 0, MaxCharge);
        return MaxCharge;
    }

    public static void SetCharge(Item item, int value)
    {
        item.modData[ChargeKey] = Math.Clamp(value, 0, MaxCharge).ToString();
    }
}
