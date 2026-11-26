#region

using Overseer.Interface.Common;
using Overseer.Interface.OverseerUI.Windows.ArenaControl.Widgets;
using Overseer.Types;
using UnityEngine;

#endregion

namespace Overseer.Interface.OverseerUI.Windows.ArenaControl;

internal class GameControlWindow : OverseerWindow
{
    protected override void InitWindow()
    {
        InitQuotaAndCredits();

        RegisterWidget<GameSettings>(transform, "Left");
    }

    protected override void OnThemeUpdate(ImpTheme themeUpdate)
    {
        ImpThemeManager.Style(
            themeUpdate,
            transform,
            new StyleOverride("Left", Variant.DARKER)
        );
    }

    private void InitQuotaAndCredits()
    {
        ImpInput.Bind(
            "Right/GroupCurrency",
            transform,
            Overseer.GameManager.GroupCurrency,
            min: 0,
            theme: theme
        );

        ImpInput.Bind(
            "Right/TotalHaul",
            transform,
            Overseer.GameManager.TotalHaul,
            min: 0,
            theme: theme
        );

        ImpToggle.Bind(
            "Right/LowHaul",
            transform,
            Overseer.GameManager.LowHaul,
            theme: theme
        );

        ImpButton.Bind(
            "Right/ShopButtons/BuyItems",
            transform,
            () =>
            {
                StatsManager.instance.BuyAllItems();
                SemiFunc.StatSyncAll();
            },
            theme: theme,
            tooltipDefinition: new TooltipDefinition
            {
                Title = "Buy All Items",
                Description = "Caution! Requires a level reload.",
                Tooltip = tooltip
            }
        );
    }
}