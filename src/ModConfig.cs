using StardewModdingAPI;

namespace BentleyPlayz.PelicanPuff;

/// <summary>Player-editable settings (config.json is created beside the DLL on first launch).</summary>
internal sealed class ModConfig
{
    /// <summary>Show the breathing bar next to the vanilla energy/health bars.</summary>
    public bool ShowBreathBar { get; set; } = true;

    /// <summary>Show the battery bar beside the breathing bar while the vape is held.</summary>
    public bool ShowBatteryBar { get; set; } = true;

    /// <summary>Move the extra bars horizontally (pixels, UI scale).</summary>
    public int HudOffsetX { get; set; } = 0;

    /// <summary>Move the extra bars vertically (pixels, UI scale).</summary>
    public int HudOffsetY { get; set; } = 0;

    /// <summary>Battery percent drained by each use of the vape.</summary>
    public int ChargePerUse { get; set; } = 5;

    /// <summary>On saves already past Day 1, mail Pierre's welcome gift for tomorrow.</summary>
    public bool DeliverOnExistingSaves { get; set; } = true;

    /// <summary>Keyboard shortcut that opens the status panel while holding the vape.</summary>
    public SButton OpenMenuKey { get; set; } = SButton.V;
}
