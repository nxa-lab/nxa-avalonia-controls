using Avalonia.Controls;
using Avalonia.Markup.Declarative;
using CommunityToolkit.Mvvm.ComponentModel;
using Avalonia.Data;
using Avalonia.LogicalTree;
using Nxa.Avalonia.Controls;
using Nxa.Avalonia.Provider;

namespace MyApp.Components;

public partial class TestOverlay() : ViewBase<TestOverlay.State>(new State())
{
    public partial class State: ObservableObject
    {
        [ObservableProperty]
        public partial int Value {get;set;} = 0;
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
    protected override object Build(State vm){

        return new OverlayHost().Child(new OverlayClient());
    }

    protected override StyleGroup? BuildStyles()
    {
        return base.BuildStyles();
    }
}