using Avalonia.Controls;
using Avalonia.Markup.Declarative;
using CommunityToolkit.Mvvm.ComponentModel;
using Avalonia.Data;
using Avalonia.LogicalTree;
using Nxa.Avalonia.Provider;
using Nxa.Avalonia.Controls;
using static Nxa.Avalonia.Controls.OverlayHost;

namespace Playground.Declarative;

public partial class OverlayClient() : ViewBase<OverlayClient.State>(new State())
{
    private OverlayController overlay;
    public partial class State : ObservableObject
    {
        [ObservableProperty]
        public partial int Value { get; set; } = 0;
    }
    protected override void OnAttachedToLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        // Registration of handlers
        base.OnAttachedToLogicalTree(e);
        var intValue = this.FetchProvidedValue<int>();
        Console.WriteLine($"Provided Value = {intValue}");
        this.overlay = this.FetchProvidedValue<OverlayController>();
        Console.WriteLine($"Overlay Controller is Null {overlay == null}");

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
                    .BindValue(
                        TextBlock.TextProperty,
                        new Binding(nameof(State.Value))
                        {
                            Source = vm,
                            Mode = BindingMode.OneWay
                        }),

                new Button()
                    .Content("Show overlay")
                    .OnClick(async (_) =>
                    {
                        await overlay!.Show(
                            new Border()
                                .Padding(20)
                                .Child(
                                    new TextBlock()
                                        .Text("Hello from the overlay!")
                                )
                        );
                    })
            );
    }

    protected override StyleGroup? BuildStyles()
    {
        return base.BuildStyles();
    }
}