#region

using System;
using Overseer.Interface.OverseerUI;
using Overseer.Types;
using JetBrains.Annotations;
using Librarium.Binding;
using UnityEngine;

#endregion

namespace Overseer.Interface;

public abstract class ImpWidget : MonoBehaviour
{
    protected IBinding<ImpTheme> theme;
    protected event Action onOpen;
    protected event Action onClose;
    protected ImpTooltip tooltip { get; private set; }

    private OverseerUI.OverseerUI parent;
    [CanBeNull] protected OverseerWindow window;

    internal void Init(IBinding<ImpTheme> themeBinding, ImpTooltip tooltipReference)
    {
        theme = themeBinding;
        tooltip = tooltipReference;
        theme.OnUpdate += OnThemeUpdate;

        InitWidget();
    }

    internal void Init(
        IBinding<ImpTheme> themeBinding,
        ImpTooltip tooltipReference,
        ref Action onOpenAction,
        ref Action onCloseAction,
        OverseerUI.OverseerUI widgetParent,
        OverseerWindow widgetWindow
    )
    {
        parent = widgetParent;
        window = widgetWindow;

        onOpenAction += () => onOpen?.Invoke();
        onCloseAction += () => onClose?.Invoke();

        onOpenAction += OnOpen;
        onCloseAction += OnClose;

        Init(themeBinding, tooltipReference);
    }

    protected void RegisterElement(string elementPath)
    {
    }

    protected void CloseParent() => parent?.Close();

    protected virtual void OnOpen()
    {
    }

    protected virtual void OnClose()
    {
    }

    protected virtual void InitWidget()
    {
    }

    protected virtual void OnThemeUpdate(ImpTheme themeUpdate)
    {
    }
}