#region

using Overseer.Interface.Common;

#endregion

namespace Overseer.Interface.OverseerUI.Windows.SaveEditor;

internal class ConfirmationWindow : OverseerWindow
{
    protected override void InitWindow()
    {
        ImpButton.Bind("Content/Back", transform, Close, theme: theme);

        // Unthemed button, as it is red in all themes
        ImpButton.Bind("Content/Confirm", transform, () => Overseer.Interface.Open<SaveEditorWindow>());
    }

    protected override void OnOpen()
    {
        // RoundManager.PlayRandomClip(Overseer.HUDManager.UIAudio, Overseer.HUDManager.warningSFX, randomize: false);
    }
}