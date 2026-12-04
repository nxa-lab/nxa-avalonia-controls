using Playground.Declarative;
using Nxa.Avalonia.Controls;

namespace Playground.Declarative;

public class MainView() : ViewBase
{
    protected override object Build()
        => ViewFactory.Create<TestOverlay>()
            .Name("MainView", Scope);
}