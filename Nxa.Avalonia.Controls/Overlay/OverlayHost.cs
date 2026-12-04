using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Markup.Declarative;
using Nxa.Avalonia.Provider;

namespace Nxa.Avalonia.Controls;

public partial class OverlayHost : ContentControl
{
    /// <summary>
    /// Provider host to keep controller
    /// </summary>
    private readonly ProviderHost _provider = new();
    /// <summary>
    /// Fast Reference to the layer where the overlay will be applied
    /// </summary>
    private readonly Panel _overlayLayer = new();
    /// <summary>
    /// Controller Reference that will be used to control overlays from client
    /// </summary>
    private readonly OverlayController _controller;
    /// <summary>
    /// MainContent Property this is the "page" that wil be display normally
    /// </summary>
    public static readonly StyledProperty<Control?> MainContentProperty =
        AvaloniaProperty.Register<OverlayHost, Control?>(nameof(MainContent));
    /// <summary>
    /// this is the actual property
    /// </summary>
    public Control? MainContent
    {
        get => GetValue(MainContentProperty);
        set => SetValue(MainContentProperty, value);
    }
    public OverlayHost()
    {
        _controller = new(this);

        _provider.RegisterValue(_controller);
        _provider.RegisterValue(7);

        var presenter = new ContentPresenter();

        presenter.Bind(
            ContentPresenter.ContentProperty,
            this[!MainContentProperty]
        );

        var grid = new Grid()
            .Children(presenter, _overlayLayer);

        _provider.Content(grid);
        base.Content = _provider;
    }
    internal void Show(Control control)
    {
        if (_overlayLayer.Children.Contains(control))
            return;

        _overlayLayer.Children.Add(control);
    }

    internal void Hide(Control control)
    {
        _overlayLayer.Children.Remove(control);
    }
    public class OverlayController(OverlayHost host)
    {
        public Task Show(Control control, OverlayOptions options)
        {
            host.Show(control);
            return Task.CompletedTask;
        }

        public Task Hide(Control control, OverlayOptions options)
        {
            host.Hide(control);
            return Task.CompletedTask;
        }
    }

    public class OverlayOptions
    {
        public int Width { get; set; }
        public int Height { get; set; }
    }
}