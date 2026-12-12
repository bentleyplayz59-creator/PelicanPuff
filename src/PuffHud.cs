using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;

namespace BentleyPlayz.PelicanPuff;

/// <summary>
/// Extra Stardew-styled bars drawn beside the vanilla energy (and health) bar.
/// The breathing bar is a display-only meter: it never changes health, energy or any other game state.
/// </summary>
internal static class PuffHud
{
    private const int BarWidth = 48;
    private const int BarSpacing = 56;

    public static void Draw(SpriteBatch b, ModConfig config, Tool? vape)
    {
        Farmer player = Game1.player;
        Rectangle safe = Utility.getSafeArea();

        // Mirror the vanilla energy bar's geometry so our bars line up with it.
        float extraStamina = (player.MaxStamina - 270) * 0.625f;
        int barHeight = (int)(168 + extraStamina);
        int top = safe.Bottom - 224 - 16 - (int)extraStamina + config.HudOffsetY;
        int energyX = safe.Right - BarWidth - 8;

        // The vanilla health bar sits directly left of the energy bar when it is showing.
        int slot = Game1.showingHealth ? 2 : 1;

        if (config.ShowBreathBar)
        {
            Rectangle area = new(energyX - BarSpacing * slot + config.HudOffsetX, top, BarWidth, barHeight);
            DrawVerticalBar(b, area, ComputeBreath(player), Color.DeepSkyBlue, "Br");
            slot++;
        }

        if (vape is not null && config.ShowBatteryBar)
        {
            Rectangle area = new(energyX - BarSpacing * slot + config.HudOffsetX, top, BarWidth, barHeight);
            bool attached = PuffItem.HasBattery(vape);
            float pct = attached ? PuffItem.GetCharge(vape) / (float)PuffItem.MaxCharge : 0f;
            DrawVerticalBar(b, area, pct, ChargeColor(pct), attached ? "Bt" : "--");

            string spares = "x" + PuffItem.CountBatteries(Game1.player);
            Vector2 size = Game1.smallFont.MeasureString(spares);
            Utility.drawTextWithShadow(b, spares, Game1.smallFont, new Vector2(area.Center.X - size.X / 2f, area.Y - size.Y - 8), Game1.textColor);
        }
    }

    /// <summary>Slowly pulsing value loosely following the player's energy; purely cosmetic.</summary>
    private static float ComputeBreath(Farmer player)
    {
        float energy = player.Stamina / Math.Max(1f, player.MaxStamina);
        float pulse = (float)Math.Sin(Game1.currentGameTime.TotalGameTime.TotalSeconds * 1.2) * 0.04f;
        return Math.Clamp(0.55f + 0.45f * energy + pulse, 0f, 1f);
    }

    public static Color ChargeColor(float pct)
    {
        return pct > 0.5f
            ? Color.Lerp(Color.Gold, Color.LimeGreen, (pct - 0.5f) * 2f)
            : Color.Lerp(Color.Red, Color.Gold, pct * 2f);
    }

    private static void DrawVerticalBar(SpriteBatch b, Rectangle area, float pct, Color fill, string label)
    {
        pct = Math.Clamp(pct, 0f, 1f);
        b.Draw(Game1.staminaRect, new Rectangle(area.X - 4, area.Y - 4, area.Width + 8, area.Height + 8), new Color(43, 29, 20));
        b.Draw(Game1.staminaRect, area, new Color(90, 60, 40));
        int fillHeight = (int)(area.Height * pct);
        if (fillHeight > 0)
            b.Draw(Game1.staminaRect, new Rectangle(area.X, area.Bottom - fillHeight, area.Width, fillHeight), fill);

        Vector2 size = Game1.smallFont.MeasureString(label);
        Utility.drawTextWithShadow(b, label, Game1.smallFont, new Vector2(area.Center.X - size.X / 2f, area.Bottom - size.Y - 4), Color.White);
    }

    /// <summary>Horizontal battery-style bar, used by the status menu.</summary>
    public static void DrawBar(SpriteBatch b, Rectangle area, float pct)
    {
        pct = Math.Clamp(pct, 0f, 1f);
        b.Draw(Game1.staminaRect, new Rectangle(area.X - 4, area.Y - 4, area.Width + 8, area.Height + 8), new Color(43, 29, 20));
        b.Draw(Game1.staminaRect, area, new Color(90, 60, 40));
        int fillWidth = (int)(area.Width * pct);
        if (fillWidth > 0)
            b.Draw(Game1.staminaRect, new Rectangle(area.X, area.Y, fillWidth, area.Height), ChargeColor(pct));
    }
}
