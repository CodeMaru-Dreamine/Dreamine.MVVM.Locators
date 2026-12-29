# Dreamine.MVVM.Locators

[![CI](https://github.com/CodeMaru-Dreamine/Dreamine.MVVM.Locators/actions/workflows/ci.yml/badge.svg)](https://github.com/CodeMaru-Dreamine/Dreamine.MVVM.Locators/actions/workflows/ci.yml)
[![Quality Gate](https://sonarcloud.io/api/project_badges/measure?project=CodeMaru-Dreamine_Dreamine.MVVM.Locators&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=CodeMaru-Dreamine_Dreamine.MVVM.Locators)
[![Security](https://sonarcloud.io/api/project_badges/measure?project=CodeMaru-Dreamine_Dreamine.MVVM.Locators&metric=security_rating)](https://sonarcloud.io/summary/new_code?id=CodeMaru-Dreamine_Dreamine.MVVM.Locators)
[![Coverage](https://sonarcloud.io/api/project_badges/measure?project=CodeMaru-Dreamine_Dreamine.MVVM.Locators&metric=coverage)](https://sonarcloud.io/summary/new_code?id=CodeMaru-Dreamine_Dreamine.MVVM.Locators)
[![License](https://img.shields.io/github/license/CodeMaru-Dreamine/Dreamine.MVVM.Locators)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-8-512BD4)](https://dotnet.microsoft.com/)
[![NuGet](https://img.shields.io/nuget/v/Dreamine.MVVM.Locators)](https://www.nuget.org/packages/Dreamine.MVVM.Locators)
[![Downloads](https://img.shields.io/nuget/dt/Dreamine.MVVM.Locators)](https://www.nuget.org/packages/Dreamine.MVVM.Locators)
![.NET Standard 2.1](https://img.shields.io/badge/.NET%20Standard-2.1-512BD4.svg)

[![Docs](https://img.shields.io/badge/Docs-dreamine.kr-2496ED)](https://dreamine.kr/libraries?lang=en)
[![Guide](https://img.shields.io/badge/Guide-dreamine.kr-2496ED)](https://dreamine.kr/guide?lang=en)
[![Playground](https://img.shields.io/badge/Playground-dreamine.kr-6F42C1)](https://dreamine.kr/playground?lang=en)
[![Book](https://img.shields.io/badge/Book-MVVM%20Architecture-black)](https://bookk.co.kr/bookStore/69c0f1b41461ec1ae849a0f6)

View ↔ ViewModel mapping infrastructure for the Dreamine MVVM framework.

This library provides a lightweight ViewModel locator that supports convention-based resolution, manual registration, reverse view resolution, and Dependency Injection integration.

It is designed as a **platform-agnostic mapping engine**. It focuses on finding the correct ViewModel type from a View type, or the correct View type from a ViewModel type, using naming and namespace conventions.

WPF-specific concerns such as `DataContext`, `FrameworkElement`, and `Loaded` event wiring should be handled outside this library.

[➡️ 한국어 문서 보기](./README_ko.md)

## Install 1.1.0 and try it

This branch targets net8.0 + netstandard2.1. Build the .NET Standard target with C# 8. SDK 9 and 10 applications consume the compatible .NET 8 asset.

Check that your configured source contains the version below. Before publication, use a local feed containing the build. The NuGet badge links to the published versions.

```sh
dotnet add package Dreamine.MVVM.Locators --version 1.1.0
```

### Example

```csharp
using Dreamine.MVVM.Locators;

internal static class OrderRoutes
{
    internal static string[] Candidates() =>
        ViewNamingConvention.GetViewTypeNameCandidates("Shop.ViewModels.OrderViewModel");
}
```

```mermaid
flowchart LR
    Host --> Locators --> Interfaces
```

### Upgrade and release notes

The .NET Standard dependency floor for Interfaces is 1.1.0. The convention locates types. The configured resolver chooses the instance and its owner controls disposal.

No public member was removed. Check the following when migrating.

### Troubleshooting

If names collide, use an explicit mapping. Verify the view namespace before relying on convention lookup. Preserve reflected types in trimmed applications.

## Features

- Convention-based View ↔ ViewModel mapping
- Manual ViewModel registration
- Optional DI resolver integration
- Automatic assembly scanning
- Reverse View resolution from ViewModel
- Reset and cache clearing APIs for tests and application reconfiguration
- Root namespace lookup support
- Nested namespace and subfolder lookup support
- Flexible namespace candidate expansion for structures such as:
  - `Views`
  - `View`
  - `Pages`
  - `Windows`
  - `Dialogs`
  - `GUI`
  - `GUIs`
  - `Screens`
  - `Controls`

## Design Goal

`Dreamine.MVVM.Locators` is not intended to be tied directly to WPF-only types.

Its responsibility is:

- resolve ViewModel types from View types
- resolve View types from ViewModel types
- provide a consistent convention engine
- support manual overrides and DI-based creation

Its responsibility is **not**:

- setting `DataContext`
- subscribing to `Loaded` events
- checking `Window`, `Page`, or `UserControl` inheritance

Those platform-specific behaviors should be implemented in a separate WPF-focused layer.

## Mapping Behavior

The locator resolves types in the following order.

### View → ViewModel

1. Manual registration map
2. Convention-based namespace candidates
3. Parent namespace expansion
4. Root namespace lookup
5. Assembly-wide fallback by type name

Example candidates for a View named `MainWindow`:

- `MyApp.ViewModels.MainWindowViewModel`
- `MyApp.Views.Admin.MainWindow` → `MyApp.ViewModels.Admin.MainWindowViewModel`
- `MyApp.GUI.Login.MainWindow` → `MyApp.ViewModels.Login.MainWindowViewModel`
- `MyApp.MainWindowViewModel`

### ViewModel → View

1. Convention-based namespace candidates
2. Parent namespace expansion
3. Root namespace lookup
4. Assembly-wide fallback by type name

## Supported Structure Examples

### Root namespace

```csharp
namespace MyApp;

public partial class MainWindow
{
}

public sealed class MainWindowViewModel
{
}
```

### Standard Views / ViewModels structure

```csharp
namespace MyApp.Views;

public partial class MainWindow
{
}

namespace MyApp.ViewModels;

public sealed class MainWindowViewModel
{
}
```

### Nested folders

```csharp
namespace MyApp.Views.Admin;

public partial class MainWindow
{
}

namespace MyApp.ViewModels.Admin;

public sealed class MainWindowViewModel
{
}
```

### Alternative folder names

```csharp
namespace MyApp.GUI.Account;

public partial class LoginDialog
{
}

namespace MyApp.ViewModels.Account;

public sealed class LoginDialogViewModel
{
}
```

## Dependency Injection Support

ViewModel instances are created through a registered resolver.

```csharp
resolver.Resolve(vmType)
```

There is no `Activator.CreateInstance` fallback for ViewModel creation. If no resolver is registered, or if the resolver returns `null`, `Resolve(...)` throws an `InvalidOperationException` with a message that distinguishes those two cases.

## Usage

### Register Resolver

```csharp
ViewModelLocator.RegisterResolver(new MyResolver());
```

### Clear Locator State

```csharp
ViewModelLocator.Clear();         // clears mappings and lookup caches, keeps resolver
ViewModelLocator.ClearResolver(); // removes the resolver only
ViewModelLocator.Reset();         // clears mappings, lookup caches, and resolver
```

`Reset()` is useful for unit-test isolation. `Clear()` is useful when mappings should be rebuilt while keeping the same DI strategy.

### Manual Mapping

```csharp
ViewModelLocator.Register(typeof(MainWindow), typeof(MainWindowViewModel));
```

### Resolve ViewModel

```csharp
var vm = ViewModelLocator.Resolve(typeof(MainWindow));
```

### Resolve View

```csharp
var view = ViewModelLocator.ResolveView(typeof(MainWindowViewModel));
```

### Auto Register

```csharp
ViewModelLocator.RegisterAll(Assembly.GetExecutingAssembly());
```

## Recommended Convention

The locator supports broad matching, but the recommended structure is still:

- `Views`
- `ViewModels`

This keeps projects predictable and reduces ambiguity when multiple candidates share the same type name.

## Notes

- Broad matching improves flexibility, but duplicate type names can cause ambiguous fallback resolution.
- When multiple candidates may exist, prefer manual registration.
- Use this library for mapping and creation, not for platform event wiring.
- AppDomain type scans are cached and invalidated when a new assembly is loaded or when `Clear()` / `Reset()` is called.

## License

MIT License
