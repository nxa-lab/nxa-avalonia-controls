using Avalonia.Controls;
using Avalonia.Markup.Declarative;
using CommunityToolkit.Mvvm.ComponentModel;
using Avalonia.Data;
using Avalonia.LogicalTree;
using Nxa.Avalonia.Provider;
using Nxa.Avalonia.Controls;

namespace MyApp.Components;

public partial class OverlayClient() : ViewBase<OverlayClient.State>(new State())
{
    public partial class State : ObservableObject
    {
        [ObservableProperty]
        public partial int Value { get; set; } = 0;
    }
    protected override void OnAttachedToLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnAttachedToLogicalTree(e);
        // Registration of handlers
        var overlay = this.TryFetchProvidedValue<OverlayHost.OverlayController>();
        Console.WriteLine($"Overlay Controller is Null {overlay==null}");
    }
    protected override void OnDetachedFromLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromLogicalTree(e);
        // Unregister handlers
    }
    protected override object Build(State vm)
    {

        return new StackPanel()
            .Children(
                new TextBlock()
                    .Text("OverlayClient"),
                new TextBlock()
                    .BindValue(TextBlock.TextProperty, new Binding(nameof(State.Value))
                    {
                        Source = vm,
                        Mode = BindingMode.OneWay
                    })
            );
    }

    protected override StyleGroup? BuildStyles()
    {
        return base.BuildStyles();
    }
}