
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Markup.Declarative;
using Avalonia.Media;
using Nxa.Avalonia.Provider;

namespace Nxa.Avalonia.Controls;

public partial class OverlayHost : ContentControl
{
    private readonly ProviderHost _provider = new();
    private readonly Grid _overlayLayer = new();
    private readonly OverlayController _controller;

    private readonly Dictionary<Control, OverlayOptions> _overlays = new();
    private readonly List<Control> _overlayOrder = new();
    private readonly Dictionary<Control, IModalSession> _modalSessions = new();

    private readonly Border _backdrop = new()
    {
        Background = Brushes.White,
        Opacity = 0.4,
        IsVisible = false,
        IsHitTestVisible = false
    };

    public static readonly StyledProperty<Control?> MainContentProperty =
        AvaloniaProperty.Register<OverlayHost, Control?>(
            nameof(MainContent));

    public Control? MainContent
    {
        get => GetValue(MainContentProperty);
        set => SetValue(MainContentProperty, value);
    }

    public OverlayHost()
    {
        _controller = new(this);
        _provider.RegisterValue(_controller);

        var presenter = new ContentPresenter();

        presenter.Bind(
            ContentPresenter.ContentProperty,
            this[!MainContentProperty]);

        _overlayLayer.Children.Add(_backdrop);

        _backdrop.PointerPressed += OnBackdropPointerPressed;

        var grid = new Grid()
            .Children(presenter, _overlayLayer);

        _provider.Content(grid);
        base.Content = _provider;
    }

    internal void Show(Control control, OverlayOptions options)
    {
        if (_overlays.ContainsKey(control))
            throw new InvalidOperationException(
                "This control is already displayed.");

        if (options.Width > 0)
            control.Width = options.Width;

        if (options.Height > 0)
            control.Height = options.Height;

        control.HorizontalAlignment = HorizontalAlignment.Center;
        control.VerticalAlignment = VerticalAlignment.Center;

        _overlays.Add(control, options);
        _overlayOrder.Add(control);

        try
        {
            _overlayLayer.Children.Add(control);
            UpdateBackdrop();
        }
        catch
        {
            _overlays.Remove(control);
            _overlayOrder.Remove(control);
            UpdateBackdrop();
            throw;
        }
    }

    internal void Hide(Control control)
    {
        RemoveOverlay(control);

        if (_modalSessions.Remove(control, out var session))
            session.Cancel();
    }

    internal Task<TResult> ShowModal<TResult>(
        Control control,
        OverlayOptions options)
    {
        if (_modalSessions.ContainsKey(control))
            throw new InvalidOperationException(
                "This control already has an active modal session.");

        var session = new ModalSession<TResult>();

        _modalSessions.Add(control, session);

        try
        {
            Show(control, options);
        }
        catch
        {
            _modalSessions.Remove(control);
            throw;
        }

        return session.Task;
    }

    internal void Close<TResult>(Control control, TResult result)
    {
        if (!_modalSessions.TryGetValue(control, out var session))
            throw new InvalidOperationException(
                "This control does not have an active modal session.");

        session.Complete(result);

        _modalSessions.Remove(control);
        RemoveOverlay(control);
    }

    private void RemoveOverlay(Control control)
    {
        if (!_overlays.Remove(control))
            return;

        _overlayOrder.Remove(control);
        _overlayLayer.Children.Remove(control);

        UpdateBackdrop();
    }

    private void UpdateBackdrop()
    {
        OverlayOptions? backdropOptions = null;

        for (var i = _overlayOrder.Count - 1; i >= 0; i--)
        {
            var options = _overlays[_overlayOrder[i]];

            if (!options.ShowBackdrop)
                continue;

            backdropOptions = options;
            break;
        }

        _backdrop.IsVisible = backdropOptions is not null;
        _backdrop.IsHitTestVisible = backdropOptions is not null;

        if (backdropOptions is not null)
        {
            _backdrop.Opacity =
                Math.Clamp(backdropOptions.BackdropOpacity, 0, 1);
        }
    }

    private void OnBackdropPointerPressed(
        object? sender,
        PointerPressedEventArgs e)
    {
        e.Handled = true;

        for (var i = _overlayOrder.Count - 1; i >= 0; i--)
        {
            var control = _overlayOrder[i];
            var options = _overlays[control];

            if (!options.ShowBackdrop)
                continue;

            if (options.CloseOnBackdropClick)
                Hide(control);

            break;
        }
    }

    public class OverlayController(OverlayHost host)
    {
        public Task Show(
            Control control,
            OverlayOptions? options = null)
        {
            host.Show(control, options ?? new OverlayOptions());
            return Task.CompletedTask;
        }

        public Task Hide(Control control)
        {
            host.Hide(control);
            return Task.CompletedTask;
        }

        public Task<TResult> ShowModal<TResult>(
            Control control,
            OverlayOptions? options = null)
        {
            return host.ShowModal<TResult>(
                control,
                options ?? new OverlayOptions());
        }

        public void Close<TResult>(Control control, TResult result)
        {
            host.Close(control, result);
        }
    }

    public class OverlayOptions
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public bool ShowBackdrop { get; set; }
        public double BackdropOpacity { get; set; } = 0.4;
        public bool CloseOnBackdropClick { get; set; } = true;
    }

    private interface IModalSession
    {
        void Complete(object? result);
        void Cancel();
    }

    private sealed class ModalSession<TResult> : IModalSession
    {
        private readonly TaskCompletionSource<TResult> _completion = new(
            TaskCreationOptions.RunContinuationsAsynchronously);

        public Task<TResult> Task => _completion.Task;

        public void Complete(object? result)
        {
            _completion.TrySetResult((TResult)result!);
        }

        public void Cancel()
        {
            _completion.TrySetCanceled();
        }
    }
}
