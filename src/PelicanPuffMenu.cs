using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewValley;
using StardewValley.Menus;

namespace BentleyPlayz.PelicanPuff;

/// <summary>Status panel opened by using the device: shows the charge meter and a Sparkle action.</summary>
internal sealed class PelicanPuffMenu : IClickableMenu
{
    private readonly Item device;
    private ClickableComponent sparkleButton = new(new Rectangle(0, 0, 1, 1), "sparkle");

    public PelicanPuffMenu(Item device)
        : base(0, 0, 0, 0, true)
    {
        this.device = device;
        this.Layout();
    }

    private void Layout()
    {
        this.width = Math.Min(700, Game1.uiViewport.Width - 64);
        this.height = 420;
        this.xPositionOnScreen = (Game1.uiViewport.Width - this.width) / 2;
        this.yPositionOnScreen = (Game1.uiViewport.Height - this.height) / 2;
        this.upperRightCloseButton = new ClickableTextureComponent(
            new Rectangle(this.xPositionOnScreen + this.width - 36, this.yPositionOnScreen - 8, 48, 48),
            Game1.mouseCursors,
            new Rectangle(337, 494, 12, 12),
            4f);
        this.sparkleButton = new ClickableComponent(
            new Rectangle(this.xPositionOnScreen + (this.width - 280) / 2, this.yPositionOnScreen + this.height - 112, 280, 72),
            "sparkle");
    }

    public override void gameWindowSizeChanged(Rectangle oldBounds, Rectangle newBounds)
    {
        this.Layout();
    }

    public override void receiveLeftClick(int x, int y, bool playSound = true)
    {
        if (this.upperRightCloseButton != null && this.upperRightCloseButton.containsPoint(x, y))
        {
            if (playSound)
                Game1.playSound("bigDeSelect");
            this.exitThisMenu();
            return;
        }

        if (this.sparkleButton.containsPoint(x, y))
            this.DoSparkle();
    }

    public override void receiveRightClick(int x, int y, bool playSound = true)
    {
    }

    public override void receiveKeyPress(Keys key)
    {
        if (key == Keys.Escape)
        {
            this.exitThisMenu();
            return;
        }
        base.receiveKeyPress(key);
    }

    /// <summary>A harmless cosmetic action that spends charge: a sound and a happy emote.</summary>
    private void DoSparkle()
    {
        int charge = PuffItem.GetCharge(this.device);
        if (charge < PuffItem.SparkleCost)
        {
            Game1.playSound("cancel");
            Game1.addHUDMessage(new HUDMessage("Out of charge. It recharges over time and overnight.", 3));
            return;
        }

        PuffItem.SetCharge(this.device, charge - PuffItem.SparkleCost);
        Game1.playSound("dwoop");
        Game1.player.doEmote(20);
    }

    public override void draw(SpriteBatch b)
    {
        b.Draw(Game1.fadeToBlackRect, new Rectangle(0, 0, Game1.uiViewport.Width, Game1.uiViewport.Height), Color.Black * 0.5f);
        Game1.drawDialogueBox(this.xPositionOnScreen, this.yPositionOnScreen, this.width, this.height, false, true);

        this.device.drawInMenu(b, new Vector2(this.xPositionOnScreen + 56, this.yPositionOnScreen + 56), 1f);
        Utility.drawTextWithShadow(b, "PelicanPuff", Game1.dialogueFont, new Vector2(this.xPositionOnScreen + 140, this.yPositionOnScreen + 64), Game1.textColor);

        int charge = PuffItem.GetCharge(this.device);
        Utility.drawTextWithShadow(b, "Charge: " + charge + "%", Game1.smallFont, new Vector2(this.xPositionOnScreen + 56, this.yPositionOnScreen + 170), Game1.textColor);
        PuffHud.DrawBar(b, new Rectangle(this.xPositionOnScreen + 56, this.yPositionOnScreen + 212, this.width - 112, 32), charge / (float)PuffItem.MaxCharge);

        IClickableMenu.drawTextureBox(b, Game1.menuTexture, new Rectangle(0, 256, 60, 60), this.sparkleButton.bounds.X, this.sparkleButton.bounds.Y, this.sparkleButton.bounds.Width, this.sparkleButton.bounds.Height, Color.White, 4f, false);
        string label = "Sparkle (-" + PuffItem.SparkleCost + ")";
        Vector2 size = Game1.dialogueFont.MeasureString(label);
        Utility.drawTextWithShadow(b, label, Game1.dialogueFont, new Vector2(this.sparkleButton.bounds.Center.X - size.X / 2f, this.sparkleButton.bounds.Center.Y - size.Y / 2f), Game1.textColor);

        this.upperRightCloseButton?.draw(b);
        this.drawMouse(b);
    }
}
