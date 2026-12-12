using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.Menus;

namespace BentleyPlayz.PelicanPuff;

/// <summary>Stardew-styled charge panel, drawn on the HUD and reused inside the menu.</summary>
internal static class PuffHud
{
    public const int PanelWidth = 300;
    public const int PanelHeight = 104;

    /// <summary>Draw the small HUD panel for the held device.</summary>
    public static void Draw(SpriteBatch b, Item device, int offsetX, int offsetY)
    {
        int x = 32 + offsetX;
        int y = Game1.uiViewport.Height - 260 + offsetY;
        int charge = PuffItem.GetCharge(device);
        float pct = charge / (float)PuffItem.MaxCharge;

        IClickableMenu.drawTextureBox(b, Game1.menuTexture, new Rectangle(0, 256, 60, 60), x, y, PanelWidth, PanelHeight, Color.White, 4f, false);
        Utility.drawTextWithShadow(b, "Charge", Game1.smallFont, new Vector2(x + 28, y + 20), Game1.textColor);
        string label = charge + "%";
        Vector2 size = Game1.smallFont.MeasureString(label);
        Utility.drawTextWithShadow(b, label, Game1.smallFont, new Vector2(x + PanelWidth - 28 - size.X, y + 20), Game1.textColor);
        DrawBar(b, new Rectangle(x + 28, y + 56, PanelWidth - 56, 24), pct);
    }

    /// <summary>Draw a battery-style fill bar inside the given area.</summary>
    public static void DrawBar(SpriteBatch b, Rectangle area, float pct)
    {
        pct = Math.Clamp(pct, 0f, 1f);
        b.Draw(Game1.staminaRect, new Rectangle(area.X - 4, area.Y - 4, area.Width + 8, area.Height + 8), new Color(43, 29, 20));
        b.Draw(Game1.staminaRect, area, new Color(90, 60, 40));
        int fillWidth = (int)(area.Width * pct);
        if (fillWidth <= 0)
            return;
        Color fill = pct > 0.5f
            ? Color.Lerp(Color.Gold, Color.LimeGreen, (pct - 0.5f) * 2f)
            : Color.Lerp(Color.Red, Color.Gold, pct * 2f);
        b.Draw(Game1.staminaRect, new Rectangle(area.X, area.Y, fillWidth, area.Height), fill);
    }
}
