using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewValley;
using StardewValley.Menus;

namespace BentleyPlayz.PelicanPuff;

/// <summary>Read-only status panel for the vape: battery state, charge and spare batteries.</summary>
internal sealed class PelicanPuffMenu : IClickableMenu
{
    private readonly Item vape;

    public PelicanPuffMenu(Item vape)
        : base(0, 0, 0, 0, true)
    {
        this.vape = vape;
        this.Layout();
    }

    private void Layout()
    {
        this.width = Math.Min(700, Game1.uiViewport.Width - 64);
        this.height = 460;
        this.xPositionOnScreen = (Game1.uiViewport.Width - this.width) / 2;
        this.yPositionOnScreen = (Game1.uiViewport.Height - this.height) / 2;
        this.upperRightCloseButton = new ClickableTextureComponent(
            new Rectangle(this.xPositionOnScreen + this.width - 36, this.yPositionOnScreen - 8, 48, 48),
            Game1.mouseCursors,
            new Rectangle(337, 494, 12, 12),
            4f);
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
        }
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

    public override void draw(SpriteBatch b)
    {
        b.Draw(Game1.fadeToBlackRect, new Rectangle(0, 0, Game1.uiViewport.Width, Game1.uiViewport.Height), Color.Black * 0.5f);
        Game1.drawDialogueBox(this.xPositionOnScreen, this.yPositionOnScreen, this.width, this.height, false, true);

        int left = this.xPositionOnScreen + 56;
        int top = this.yPositionOnScreen + 56;
        this.vape.drawInMenu(b, new Vector2(left, top), 1f);
        Utility.drawTextWithShadow(b, "PelicanPuff", Game1.dialogueFont, new Vector2(left + 84, top + 8), Game1.textColor);

        bool attached = PuffItem.HasBattery(this.vape);
        int charge = PuffItem.GetCharge(this.vape);
        string status = !attached ? "No battery attached" : charge <= 0 ? "Battery depleted" : "Battery: " + charge + "%";
        Utility.drawTextWithShadow(b, status, Game1.smallFont, new Vector2(left, top + 110), Game1.textColor);
        PuffHud.DrawBar(b, new Rectangle(left, top + 150, this.width - 112, 32), attached ? charge / (float)PuffItem.MaxCharge : 0f);

        Utility.drawTextWithShadow(b, "Spare batteries: " + PuffItem.CountBatteries(Game1.player), Game1.smallFont, new Vector2(left, top + 206), Game1.textColor);

        string help = Game1.parseText("Use it like any tool. When the battery is depleted, using it again swaps in a spare battery from your inventory. Pierre's store sells replacements.", Game1.smallFont, this.width - 112);
        Utility.drawTextWithShadow(b, help, Game1.smallFont, new Vector2(left, top + 250), Game1.textColor);

        this.upperRightCloseButton?.draw(b);
        this.drawMouse(b);
    }
}
