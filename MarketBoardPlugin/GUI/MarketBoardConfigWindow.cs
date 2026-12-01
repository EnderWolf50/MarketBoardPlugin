// <copyright file="MarketBoardConfigWindow.cs" company="Florian Maunier">
// Copyright (c) Florian Maunier. All rights reserved.
// </copyright>

namespace MarketBoardPlugin
{
  using System;
  using System.Numerics;
  using Dalamud.Interface.Windowing;
  using Dalamud.Bindings.ImGui;
  using MarketBoardPlugin.Helpers;

  /// <summary>
  /// The market board config window.
  /// </summary>
  public class MarketBoardConfigWindow : Window
  {
    /// <summary>
    /// Initializes a new instance of the <see cref="MarketBoardConfigWindow"/> class.
    /// </summary>
    /// <param name="plugin">The <see cref="MBPlugin"/>.</param>
    public MarketBoardConfigWindow(MBPlugin plugin)
      : base(Loc.T("Market Board Config###Market Board Config"))
    {
      this.Flags = ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoResize;
      this.Size = new Vector2(0, 0);

      this.Plugin = plugin ?? throw new ArgumentNullException(nameof(plugin));
    }

    private MBPlugin Plugin { get; init; }

    /// <inheritdoc/>
    public override void Draw()
    {
      this.Checkbox(Loc.T("Context menu integration"), Loc.T("Toggles whether context menu integration is enabled"), this.Plugin.Config.ContextMenuIntegration, (v) => this.Plugin.Config.ContextMenuIntegration = v);

      this.Checkbox(Loc.T("Gil Icon Shown"), Loc.T("Toggles whether the Gil icon is shown"), this.Plugin.Config.PriceIconShown, (v) => this.Plugin.Config.PriceIconShown = v);

      this.Checkbox(Loc.T("No Gil Sales Tax"), Loc.T("Toggles whether the Gil Sales Tax is included"), this.Plugin.Config.NoGilSalesTax, (v) =>
      {
        this.Plugin.Config.NoGilSalesTax = v;
        this.Plugin.PluginInterface.SavePluginConfig(this.Plugin.Config);
        this.Plugin.ResetMarketData();
      });

      this.Checkbox(Loc.T("Disable Recent History"), Loc.T("Toggles whether the recent history is disabled"), this.Plugin.Config.RecentHistoryDisabled, (v) => this.Plugin.Config.RecentHistoryDisabled = v);

      this.Checkbox(Loc.T("Watch for hovered item"), Loc.T("Automatically select the item hovered in any of the in-game inventory window after 1 second."), this.Plugin.Config.WatchForHovered, (v) => this.Plugin.Config.WatchForHovered = v);

      this.Checkbox(Loc.T("Hide Ko-Fi button"), Loc.T("Toggles whether the Ko-Fi button should be hidden"), this.Plugin.Config.KofiHidden, (v) => this.Plugin.Config.KofiHidden = v);

      var itemRefreshTimeout = this.Plugin.Config.ItemRefreshTimeout;
      ImGui.Text(Loc.T("Item buffer Timeout (ms) :"));
      ImGui.InputInt("###refreshTimeout", ref itemRefreshTimeout);
      if (this.Plugin.Config.ItemRefreshTimeout != itemRefreshTimeout)
      {
        this.Plugin.Config.ItemRefreshTimeout = itemRefreshTimeout;
        this.Plugin.PluginInterface.SavePluginConfig(this.Plugin.Config);
      }

      var listingCount = this.Plugin.Config.ListingCount;
      ImGui.Text(Loc.T("Listing count :"));
      ImGui.InputInt("###listingCount", ref listingCount);
      if (this.Plugin.Config.ListingCount != listingCount)
      {
        this.Plugin.Config.ListingCount = listingCount;
        this.Plugin.PluginInterface.SavePluginConfig(this.Plugin.Config);
      }

      var historyCount = this.Plugin.Config.HistoryCount;
      ImGui.Text(Loc.T("History count :"));
      ImGui.InputInt("###historyCount", ref historyCount);
      if (this.Plugin.Config.HistoryCount != historyCount)
      {
        this.Plugin.Config.HistoryCount = historyCount;
        this.Plugin.PluginInterface.SavePluginConfig(this.Plugin.Config);
      }
    }

    private void Checkbox(string label, string description, bool oldValue, Action<bool> setter)
    {
      if (Utilities.Checkbox(label, description, oldValue, setter))
      {
        this.Plugin.PluginInterface.SavePluginConfig(this.Plugin.Config);
      }
    }
  }
}
