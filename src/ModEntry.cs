using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.GameData.Objects;
using StardewValley.GameData.Shops;
using StardewValley.GameData.Tools;

namespace BentleyPlayz.PelicanPuff;

internal sealed class ModEntry : Mod
{
    private const string MailText =
        "Hello @,^Thank you so much for coming to town! I have a little gift to welcome you: a PelicanPuff gadget, with a fresh battery to go with it. " +
        "Feel free to use it if you want to. If it isn't for you, no hard feelings. Just bring it by Pierre's and I'll buy it back for 500g. " +
        "When the battery runs out, I sell replacements at the shop." +
        "^   -Pierre %item id " + PuffItem.VapeQualifiedId + " 1 %% %item id " + PuffItem.BatteryQualifiedId + " 1 %%[#]A Welcome Gift From Pierre";

    private ModConfig config = new();
    private bool wasUsingVape;

    public override void Entry(IModHelper helper)
    {
        this.config = helper.ReadConfig<ModConfig>();

        helper.Events.Content.AssetRequested += this.OnAssetRequested;
        helper.Events.GameLoop.DayStarted += this.OnDayStarted;
        helper.Events.GameLoop.UpdateTicked += this.OnUpdateTicked;
        helper.Events.Input.ButtonPressed += this.OnButtonPressed;
        helper.Events.Display.RenderedHud += this.OnRenderedHud;

        helper.ConsoleCommands.Add("pelicanpuff_give_vape", "Adds a PelicanPuff vape tool to your inventory.", this.CmdGiveVape);
        helper.ConsoleCommands.Add("pelicanpuff_give_battery", "Adds PelicanPuff batteries: pelicanpuff_give_battery [count]", this.CmdGiveBattery);
        helper.ConsoleCommands.Add("pelicanpuff_charge", "Sets the attached battery charge (0-100) of the held vape.", this.CmdCharge);

        this.Monitor.Log($"PelicanPuff {this.ModManifest.Version} loaded.", LogLevel.Info);
    }

    // ------------------------------------------------------------------ data

    private void OnAssetRequested(object? sender, AssetRequestedEventArgs e)
    {
        try
        {
            if (e.NameWithoutLocale.IsEquivalentTo("Data/Tools"))
            {
                e.Edit(asset =>
                {
                    IDictionary<string, ToolData> data = asset.AsDictionary<string, ToolData>().Data;
                    data[PuffItem.VapeId] = new ToolData
                    {
                        ClassName = "GenericTool",
                        Name = PuffItem.VapeId,
                        DisplayName = "PelicanPuff",
                        Description = "A pocket gadget powered by a replaceable battery. Pierre will buy it back for 500g.",
                        Texture = PuffItem.VapeTexture,
                        SpriteIndex = 0,
                        MenuSpriteIndex = 0,
                        SetProperties = new Dictionary<string, string> { ["IsEfficient"] = "true" }
                    };
                });
            }
            else if (e.NameWithoutLocale.IsEquivalentTo("Data/Objects"))
            {
                e.Edit(asset =>
                {
                    IDictionary<string, ObjectData> data = asset.AsDictionary<string, ObjectData>().Data;
                    data[PuffItem.BatteryId] = new ObjectData
                    {
                        Name = PuffItem.BatteryId,
                        DisplayName = "PelicanPuff Battery",
                        Description = "A replaceable battery for the PelicanPuff. It cannot be recharged.",
                        Type = "Basic",
                        Category = 0,
                        Price = 40,
                        Texture = PuffItem.BatteryTexture,
                        SpriteIndex = 0,
                        Edibility = -300,
                        ExcludeFromRandomSale = true,
                        ExcludeFromShippingCollection = true
                    };
                });
            }
            else if (e.NameWithoutLocale.IsEquivalentTo(PuffItem.VapeTexture))
            {
                e.LoadFromModFile<Texture2D>("assets/vape.png", AssetLoadPriority.Exclusive);
            }
            else if (e.NameWithoutLocale.IsEquivalentTo(PuffItem.BatteryTexture))
            {
                e.LoadFromModFile<Texture2D>("assets/battery.png", AssetLoadPriority.Exclusive);
            }
            else if (e.NameWithoutLocale.IsEquivalentTo("Data/Mail"))
            {
                e.Edit(asset => asset.AsDictionary<string, string>().Data[PuffItem.MailId] = MailText);
            }
            else if (e.NameWithoutLocale.IsEquivalentTo("Data/Shops"))
            {
                // Pierre's General Store stocks replacement batteries.
                e.Edit(asset =>
                {
                    IDictionary<string, ShopData> shops = asset.AsDictionary<string, ShopData>().Data;
                    if (shops.TryGetValue("SeedShop", out ShopData? shop))
                    {
                        shop.Items ??= new List<ShopItemData>();
                        if (!shop.Items.Any(item => item.ItemId == PuffItem.BatteryQualifiedId))
                        {
                            shop.Items.Add(new ShopItemData
                            {
                                Id = PuffItem.BatteryId,
                                ItemId = PuffItem.BatteryQualifiedId,
                                Price = PuffItem.BatteryShopPrice
                            });
                        }
                    }
                    else
                    {
                        this.Monitor.Log("Could not find the SeedShop entry in Data/Shops; Pierre will not stock batteries.", LogLevel.Warn);
                    }
                });
            }
        }
        catch (Exception ex)
        {
            this.Monitor.Log($"Asset edit for '{e.NameWithoutLocale}' failed: {ex}", LogLevel.Error);
        }
    }

    // ------------------------------------------------------------- day start

    private void OnDayStarted(object? sender, DayStartedEventArgs e)
    {
        try
        {
            Farmer player = Game1.player;
            if (player.hasOrWillReceiveMail(PuffItem.MailId))
                return;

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
        catch (Exception ex)
        {
            this.Monitor.Log($"DayStarted handler failed: {ex}", LogLevel.Error);
        }
    }

    // ------------------------------------------------------------- tool use

    private void OnUpdateTicked(object? sender, UpdateTickedEventArgs e)
    {
        if (!Context.IsWorldReady)
        {
            this.wasUsingVape = false;
            return;
        }

        Farmer player = Game1.player;
        Tool? tool = player.CurrentTool;
        bool usingVape = player.UsingTool && PuffItem.IsVape(tool);
        if (usingVape && !this.wasUsingVape)
            this.OnVapeUsed(player, tool!);
        this.wasUsingVape = usingVape;
    }

    /// <summary>Runs once each time the player starts using the vape tool (vanilla tool-use button).</summary>
    private void OnVapeUsed(Farmer player, Tool vape)
    {
        try
        {
            if (!PuffItem.HasBattery(vape) || PuffItem.GetCharge(vape) <= 0)
            {
                if (!PuffItem.ConsumeBattery(player))
                {
                    player.completelyStopAnimatingOrDoingAction();
                    player.forceCanMove();
                    Game1.playSound("cancel");
                    Game1.addHUDMessage(new HUDMessage("The PelicanPuff needs a battery. Pierre's store sells them.", 3));
                    return;
                }

                PuffItem.SetCharge(vape, PuffItem.MaxCharge);
                Game1.playSound("button1");
                Game1.addHUDMessage(new HUDMessage("Inserted a fresh battery."));
            }

            int remaining = PuffItem.GetCharge(vape) - Math.Max(0, this.config.ChargePerUse);
            PuffItem.SetCharge(vape, remaining);
            Game1.playSound("dwoop");
            if (remaining <= 0)
                Game1.addHUDMessage(new HUDMessage("The battery is depleted. Use it again with a spare battery to swap it.", 3));
        }
        catch (Exception ex)
        {
            this.Monitor.Log($"Vape use handler failed: {ex}", LogLevel.Error);
        }
    }

    // --------------------------------------------------------------- input

    private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
    {
        if (!Context.IsWorldReady || !Context.IsPlayerFree)
            return;

        try
        {
            Item? held = Game1.player.CurrentItem;

            // Status panel.
            if (e.Button == this.config.OpenMenuKey && PuffItem.IsVape(held))
            {
                this.Helper.Input.Suppress(e.Button);
                Game1.activeClickableMenu = new PelicanPuffMenu(held!);
                return;
            }

            // Hold a battery and use it to attach it to a vape that has no usable battery.
            if (e.Button.IsUseToolButton() && PuffItem.IsBattery(held))
            {
                this.Helper.Input.Suppress(e.Button);
                this.AttachHeldBattery();
                return;
            }

            // Talk to Pierre while holding the vape to sell it back.
            if (e.Button.IsActionButton() && PuffItem.IsVape(held) && Game1.currentLocation?.NameOrUniqueName == "SeedShop")
            {
                NPC? npc = Game1.currentLocation.isCharacterAtTile(e.Cursor.GrabTile);
                if (npc is not null && npc.Name == "Pierre")
                {
                    this.Helper.Input.Suppress(e.Button);
                    Game1.currentLocation.createQuestionDialogue(
                        "Want to sell your PelicanPuff back for " + PuffItem.SellBackPrice + "g?",
                        new Response[] { new Response("sell", "Sell it (" + PuffItem.SellBackPrice + "g)"), new Response("keep", "Keep it") },
                        (who, answer) =>
                        {
                            if (answer == "sell")
                                this.SellBack(who);
                        },
                        npc);
                }
            }
        }
        catch (Exception ex)
        {
            this.Monitor.Log($"Button handler failed: {ex}", LogLevel.Error);
        }
    }

    private void AttachHeldBattery()
    {
        Farmer player = Game1.player;
        Tool? vape = player.Items.OfType<Tool>().FirstOrDefault(tool => PuffItem.IsVape(tool));
        if (vape is null)
        {
            Game1.addHUDMessage(new HUDMessage("You need a PelicanPuff to use this battery.", 3));
            return;
        }

        if (PuffItem.HasBattery(vape) && PuffItem.GetCharge(vape) > 0)
        {
            Game1.addHUDMessage(new HUDMessage("The attached battery still has charge.", 3));
            return;
        }

        PuffItem.SetCharge(vape, PuffItem.MaxCharge);
        player.reduceActiveItemByOne();
        Game1.playSound("button1");
        Game1.addHUDMessage(new HUDMessage("Battery attached to the PelicanPuff."));
    }

    private void SellBack(Farmer who)
    {
        Tool? vape = PuffItem.IsVape(who.CurrentTool)
            ? who.CurrentTool
            : who.Items.OfType<Tool>().FirstOrDefault(tool => PuffItem.IsVape(tool));
        if (vape is null)
            return;

        who.removeItemFromInventory(vape);
        who.Money += PuffItem.SellBackPrice;
        Game1.playSound("purchaseClick");
        Game1.addHUDMessage(new HUDMessage("Sold the PelicanPuff for " + PuffItem.SellBackPrice + "g."));
    }

    // ----------------------------------------------------------------- HUD

    private void OnRenderedHud(object? sender, RenderedHudEventArgs e)
    {
        if (!Context.IsWorldReady || !Game1.displayHUD || Game1.activeClickableMenu != null || Game1.eventUp)
            return;
        if (!this.config.ShowBreathBar && !this.config.ShowBatteryBar)
            return;

        try
        {
            Tool? tool = Game1.player.CurrentTool;
            PuffHud.Draw(e.SpriteBatch, this.config, PuffItem.IsVape(tool) ? tool : null);
        }
        catch (Exception ex)
        {
            this.Monitor.Log($"HUD draw failed: {ex}", LogLevel.Error);
        }
    }

    // ------------------------------------------------------------ commands

    private void CmdGiveVape(string command, string[] args)
    {
        if (!Context.IsWorldReady)
        {
            this.Monitor.Log("Load a save first.", LogLevel.Warn);
            return;
        }

        Item item = ItemRegistry.Create(PuffItem.VapeQualifiedId);
        this.Monitor.Log(Game1.player.addItemToInventoryBool(item) ? "Added a PelicanPuff vape." : "Inventory is full.", LogLevel.Info);
    }

    private void CmdGiveBattery(string command, string[] args)
    {
        if (!Context.IsWorldReady)
        {
            this.Monitor.Log("Load a save first.", LogLevel.Warn);
            return;
        }

        int count = 1;
        if (args.Length > 0 && !int.TryParse(args[0], out count))
            count = 1;

        Item item = ItemRegistry.Create(PuffItem.BatteryQualifiedId, Math.Max(1, count));
        this.Monitor.Log(Game1.player.addItemToInventoryBool(item) ? "Added battery." : "Inventory is full.", LogLevel.Info);
    }

    private void CmdCharge(string command, string[] args)
    {
        if (!Context.IsWorldReady)
        {
            this.Monitor.Log("Load a save first.", LogLevel.Warn);
            return;
        }

        Tool? held = Game1.player.CurrentTool;
        if (!PuffItem.IsVape(held))
        {
            this.Monitor.Log("Hold a PelicanPuff vape first.", LogLevel.Warn);
            return;
        }

        if (args.Length < 1 || !int.TryParse(args[0], out int value))
        {
            this.Monitor.Log("Usage: pelicanpuff_charge <0-100>", LogLevel.Warn);
            return;
        }

        PuffItem.SetCharge(held!, value);
        this.Monitor.Log($"Battery charge set to {PuffItem.GetCharge(held!)}%.", LogLevel.Info);
    }
}
