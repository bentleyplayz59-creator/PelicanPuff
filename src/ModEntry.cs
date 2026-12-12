using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.GameData.Objects;
using StardewValley.GameData.Shops;

namespace BentleyPlayz.PelicanPuff;

internal sealed class ModEntry : Mod
{
    private const string MailText =
        "Hello @,^Thank you so much for coming to town! I have a little gift to welcome you: a PelicanPuff gadget. " +
        "Feel free to use it if you want to. If it isn't for you, no hard feelings. Just bring it by Pierre's and I'll buy it back for 500g." +
        "^   -Pierre %item id " + PuffItem.QualifiedId + " 1 %%[#]A Welcome Gift From Pierre";

    private ModConfig config = new();

    public override void Entry(IModHelper helper)
    {
        this.config = helper.ReadConfig<ModConfig>();

        helper.Events.Content.AssetRequested += this.OnAssetRequested;
        helper.Events.GameLoop.DayStarted += this.OnDayStarted;
        helper.Events.GameLoop.TimeChanged += this.OnTimeChanged;
        helper.Events.Input.ButtonPressed += this.OnButtonPressed;
        helper.Events.Display.RenderedHud += this.OnRenderedHud;

        helper.ConsoleCommands.Add("pelicanpuff_give", "Adds a PelicanPuff device to your inventory.", this.CmdGive);
        helper.ConsoleCommands.Add("pelicanpuff_charge", "Sets the charge (0-100) of the held PelicanPuff device.", this.CmdCharge);

        this.Monitor.Log($"PelicanPuff {this.ModManifest.Version} loaded.", LogLevel.Info);
    }

    private void OnAssetRequested(object? sender, AssetRequestedEventArgs e)
    {
        try
        {
            if (e.NameWithoutLocale.IsEquivalentTo("Data/Objects"))
            {
                e.Edit(asset =>
                {
                    IDictionary<string, ObjectData> data = asset.AsDictionary<string, ObjectData>().Data;
                    data[PuffItem.ItemId] = new ObjectData
                    {
                        Name = PuffItem.ItemId,
                        DisplayName = "PelicanPuff",
                        Description = "A pocket gadget with a rechargeable battery. Pierre will buy it back for 500g.",
                        Type = "Basic",
                        Category = 0,
                        Price = 500,
                        Texture = PuffItem.TextureAsset,
                        SpriteIndex = 0,
                        Edibility = -300,
                        ExcludeFromRandomSale = true,
                        ExcludeFromShippingCollection = true
                    };
                });
            }
            else if (e.NameWithoutLocale.IsEquivalentTo(PuffItem.TextureAsset))
            {
                e.LoadFromModFile<Texture2D>("assets/device.png", AssetLoadPriority.Exclusive);
            }
            else if (e.NameWithoutLocale.IsEquivalentTo("Data/Mail"))
            {
                e.Edit(asset => asset.AsDictionary<string, string>().Data[PuffItem.MailId] = MailText);
            }
            else if (e.NameWithoutLocale.IsEquivalentTo("Data/Shops"))
            {
                // Let Pierre's General Store accept the device in its sell tab (500g from the object price).
                e.Edit(asset =>
                {
                    IDictionary<string, ShopData> shops = asset.AsDictionary<string, ShopData>().Data;
                    if (shops.TryGetValue("SeedShop", out ShopData? shop))
                    {
                        shop.SalableItemTags ??= new List<string>();
                        string tag = "id_o_" + PuffItem.ItemId.ToLowerInvariant();
                        if (!shop.SalableItemTags.Contains(tag))
                            shop.SalableItemTags.Add(tag);
                    }
                    else
                    {
                        this.Monitor.Log("Could not find the SeedShop entry in Data/Shops; sell-back to Pierre will not work.", LogLevel.Warn);
                    }
                });
            }
        }
        catch (Exception ex)
        {
            this.Monitor.Log($"Asset edit for '{e.NameWithoutLocale}' failed: {ex}", LogLevel.Error);
        }
    }

    private void OnDayStarted(object? sender, DayStartedEventArgs e)
    {
        try
        {
            Farmer player = Game1.player;

            // Overnight, every device in the inventory is fully recharged.
            foreach (Item? item in player.Items)
            {
                if (PuffItem.IsDevice(item))
                    PuffItem.SetCharge(item!, PuffItem.MaxCharge);
            }

            // Pierre's welcome gift: in the mailbox on Day 1.
            if (!player.hasOrWillReceiveMail(PuffItem.MailId))
            {
                if (Game1.stats.DaysPlayed <= 1)
                {
                    player.mailbox.Add(PuffItem.MailId);
                    this.Monitor.Log("Placed Pierre's welcome letter in the mailbox for Day 1.", LogLevel.Info);
                }
                else if (this.config.DeliverOnExistingSaves)
                {
                    Game1.addMailForTomorrow(PuffItem.MailId);
                    this.Monitor.Log("Existing save: queued Pierre's welcome letter for tomorrow.", LogLevel.Info);
                }
            }
        }
        catch (Exception ex)
        {
            this.Monitor.Log($"DayStarted handler failed: {ex}", LogLevel.Error);
        }
    }

    private void OnTimeChanged(object? sender, TimeChangedEventArgs e)
    {
        if (!Context.IsWorldReady || !this.config.RechargeInInventory)
            return;

        try
        {
            foreach (Item? item in Game1.player.Items)
            {
                if (PuffItem.IsDevice(item))
                {
                    int charge = PuffItem.GetCharge(item!);
                    if (charge < PuffItem.MaxCharge)
                        PuffItem.SetCharge(item!, charge + 1);
                }
            }
        }
        catch (Exception ex)
        {
            this.Monitor.Log($"Recharge tick failed: {ex}", LogLevel.Error);
        }
    }

    private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
    {
        if (!Context.IsWorldReady || !Context.IsPlayerFree)
            return;

        Item? held = Game1.player.CurrentItem;
        if (!PuffItem.IsDevice(held))
            return;

        if (e.Button.IsUseToolButton() || e.Button == this.config.OpenMenuKey)
        {
            this.Helper.Input.Suppress(e.Button);
            Game1.activeClickableMenu = new PelicanPuffMenu(held!);
        }
    }

    private void OnRenderedHud(object? sender, RenderedHudEventArgs e)
    {
        if (!this.config.ShowHud || !Context.IsWorldReady || !Game1.displayHUD || Game1.activeClickableMenu != null || Game1.eventUp)
            return;

        Item? held = Game1.player.CurrentItem;
        if (!PuffItem.IsDevice(held))
            return;

        try
        {
            PuffHud.Draw(e.SpriteBatch, held!, this.config.HudOffsetX, this.config.HudOffsetY);
        }
        catch (Exception ex)
        {
            this.Monitor.Log($"HUD draw failed: {ex}", LogLevel.Error);
        }
    }

    private void CmdGive(string command, string[] args)
    {
        if (!Context.IsWorldReady)
        {
            this.Monitor.Log("Load a save first.", LogLevel.Warn);
            return;
        }

        Item item = ItemRegistry.Create(PuffItem.QualifiedId);
        if (!Game1.player.addItemToInventoryBool(item))
            this.Monitor.Log("Inventory is full.", LogLevel.Warn);
        else
            this.Monitor.Log("Added a PelicanPuff device.", LogLevel.Info);
    }

    private void CmdCharge(string command, string[] args)
    {
        if (!Context.IsWorldReady)
        {
            this.Monitor.Log("Load a save first.", LogLevel.Warn);
            return;
        }

        Item? held = Game1.player.CurrentItem;
        if (!PuffItem.IsDevice(held))
        {
            this.Monitor.Log("Hold a PelicanPuff device first.", LogLevel.Warn);
            return;
        }

        if (args.Length < 1 || !int.TryParse(args[0], out int value))
        {
            this.Monitor.Log("Usage: pelicanpuff_charge <0-100>", LogLevel.Warn);
            return;
        }

        PuffItem.SetCharge(held!, value);
        this.Monitor.Log($"Charge set to {PuffItem.GetCharge(held!)}%.", LogLevel.Info);
    }
}
