using Avalonia.Markup.Declarative;
using Nxa.Avalonia.Provider;

[assembly: GenerateMarkupExtensionsForAvalonia(true)]
// TODO remove this when 0.1.3 go live
[assembly: GenerateMarkupExtensionsForAssembly(typeof(ProviderHost))]