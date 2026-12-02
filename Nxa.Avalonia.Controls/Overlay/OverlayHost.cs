
using Avalonia.Controls;
using Avalonia.Markup.Declarative;
using CommunityToolkit.Mvvm.ComponentModel;
using Avalonia.Data;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia;
using Nxa.Avalonia.Provider;

namespace Nxa.Avalonia.Controls;

public partial class OverlayHost : ViewBase<OverlayHost.State>
{
    public OverlayHost() : base(new State())
    {
        Controller = new(this);
        provider.RegisterValue(Controller);
    }

    public class OverlayController(OverlayHost host)
    {
        public async Task Show(Control control, OverlayOptions options)
        {
            // Implement
        }

        public async Task Hide(Control control, OverlayOptions options)
        {
            // Implement
        }
    }

    public class OverlayOptions
    {
        public int Width { get; set; }
        public int Height { get; set; }
    }

    public partial class State : ObservableObject
    {
        [ObservableProperty]
        public partial List<(Control, OverlayOptions)> Overlays { get; set; }
    }

    protected override void OnAttachedToLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnAttachedToLogicalTree(e);
        // Registration of handlers
    }

    protected override void OnDetachedFromLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromLogicalTree(e);
        // Unregister handlers
    }

    protected override object Build(State vm)
    {
        return provider.Content(
            new Grid().Children([
                new Panel(),
                OverlayLayer.Children([
                    new Button()
                        .Margin(20, 0, 0, 0)
                        .Content("overlay?")
                ])
            ])
        );
    }

    protected override StyleGroup? BuildStyles()
    {
        return base.BuildStyles();
    }

    private ProviderHost provider = new();
    private Panel OverlayLayer { get; } = new();
    private OverlayController Controller { get; }
}
