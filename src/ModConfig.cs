using StardewModdingAPI;

namespace BentleyPlayz.PelicanPuff;

/// <summary>Player-editable settings (config.json is created beside the DLL on first launch).</summary>
internal sealed class ModConfig
{
    /// <summary>Show the charge panel while the device is the held item.</summary>
    public bool ShowHud { get; set; } = true;

    /// <summary>Move the charge panel horizontally (pixels, UI scale).</summary>
    public int HudOffsetX { get; set; } = 0;

    /// <summary>Move the charge panel vertically (pixels, UI scale).</summary>
    public int HudOffsetY { get; set; } = 0;

    /// <summary>On saves that are already past Day 1, mail Pierre's welcome gift for tomorrow.</summary>
    public bool DeliverOnExistingSaves { get; set; } = true;

    /// <summary>Slowly recharge while the device is in the inventory.</summary>
    public bool RechargeInInventory { get; set; } = true;

    /// <summary>Keyboard shortcut that opens the status panel while holding the device.</summary>
    public SButton OpenMenuKey { get; set; } = SButton.V;
}
