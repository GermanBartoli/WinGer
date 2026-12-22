using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace WinGer;

internal sealed class DialogoAccion : ContentDialog
{
    public DialogoAccion()
    {
        PrimaryButtonStyle = (Style)Application.Current.Resources["AccentButtonStyle"];
    }

    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (string.IsNullOrEmpty(PrimaryButtonText) ||
            GetTemplateChild("PrimaryButton") is not Button accion ||
            GetTemplateChild("CloseButton") is not Button cancelar) return;

        Grid.SetColumn(accion, Grid.GetColumn(cancelar));
        Grid.SetColumn(cancelar, 0);
        // El foco inicial permite cancelar con Enter sin resaltar el botón.
        accion.GettingFocus += RedirigirFocoInicial;
        void RedirigirFocoInicial(UIElement sender, Microsoft.UI.Xaml.Input.GettingFocusEventArgs args)
        {
            accion.GettingFocus -= RedirigirFocoInicial;
            if (args.OldFocusedElement != cancelar) args.TrySetNewFocusedElement(cancelar);
        }
    }
}
