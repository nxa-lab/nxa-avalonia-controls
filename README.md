# Nxa.Avalonia.Controls

A collection of reusable controls and UI utilities for [Avalonia UI](https://avaloniaui.net/).

## Features

### OverlayHost

`OverlayHost` provides a centralized way to display overlays on top of your main content.

- Display regular overlays.
- Display modal overlays.
- Optional backdrop with configurable opacity.
- Close overlays by clicking the backdrop.
- Return values from modal dialogs using `Task<TResult>`.
- Manage overlays through an `OverlayController` provided by `Nxa.Avalonia.Provider`.

## Installation

```bash
dotnet add package Nxa.Avalonia.Controls
```

## Usage

Wrap your main content with `OverlayHost`:

```csharp
var overlayHost = new OverlayHost
{
    MainContent = new MyPage()
};
```

Retrieve the `OverlayController` from the provider:

```csharp
var overlay = this.FetchProvidedValue<OverlayController>();
```

Display an overlay:

```csharp
await overlay.Show(
    new MyOverlay(),
    new OverlayOptions
    {
        ShowBackdrop = true,
        BackdropOpacity = 0.4,
        CloseOnBackdropClick = true
    });
```

Display a modal and receive a result:

```csharp
var result = await overlay.ShowModal<bool>(
    new MyDialog(),
    new OverlayOptions
    {
        ShowBackdrop = true
    });
```

Close the modal and return a value:

```csharp
overlay.Close(this, true);
```

## Requirements

- .NET 10.0 or later
- Avalonia UI 12.2 or later
- Nxa.Avalonia.Provider

## License

MIT