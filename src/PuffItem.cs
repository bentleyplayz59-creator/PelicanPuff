using System;
using StardewValley;

namespace BentleyPlayz.PelicanPuff;

/// <summary>Shared IDs and battery helpers for the PelicanPuff vape tool and battery item.</summary>
internal static class PuffItem
{
    public const string VapeId = "BentleyPlayz.PelicanPuff_Vape";
    public const string VapeQualifiedId = "(T)" + VapeId;
    public const string BatteryId = "BentleyPlayz.PelicanPuff_Battery";
    public const string BatteryQualifiedId = "(O)" + BatteryId;
    public const string MailId = "BentleyPlayz.PelicanPuff_PierreIntro";
    public const string VapeTexture = "Mods/BentleyPlayz.PelicanPuff/Vape";
    public const string BatteryTexture = "Mods/BentleyPlayz.PelicanPuff/Battery";

    /// <summary>Stored on the vape: present = a battery is attached; value = its remaining charge 0-100.</summary>
    public const string ChargeKey = "BentleyPlayz.PelicanPuff/BatteryCharge";

    public const int MaxCharge = 100;
    public const int BatteryShopPrice = 150;
    public const int SellBackPrice = 500;

    public static bool IsVape(Item? item)
    {
        return item is not null && item.QualifiedItemId == VapeQualifiedId;
    }

    public static bool IsBattery(Item? item)
    {
        return item is not null && item.QualifiedItemId == BatteryQualifiedId;
    }

    public static bool HasBattery(Item vape)
    {
        return vape.modData.ContainsKey(ChargeKey);
    }

    /// <summary>Remaining charge of the attached battery (0 if none is attached).</summary>
    public static int GetCharge(Item vape)
    {
        if (vape.modData.TryGetValue(ChargeKey, out string raw) && int.TryParse(raw, out int value))
            return Math.Clamp(value, 0, MaxCharge);
        return 0;
    }

    public static void SetCharge(Item vape, int value)
    {
        vape.modData[ChargeKey] = Math.Clamp(value, 0, MaxCharge).ToString();
    }

    /// <summary>Total spare batteries in the player's inventory.</summary>
    public static int CountBatteries(Farmer player)
    {
        int total = 0;
        foreach (Item? item in player.Items)
        {
            if (IsBattery(item))
                total += item!.Stack;
        }
        return total;
    }

    /// <summary>Remove one battery item from the inventory. Returns false if there is none.</summary>
    public static bool ConsumeBattery(Farmer player)
    {
        foreach (Item? item in player.Items)
        {
            if (!IsBattery(item))
                continue;

            item!.Stack--;
            if (item.Stack <= 0)
                player.removeItemFromInventory(item);
            return true;
        }
        return false;
    }
}
