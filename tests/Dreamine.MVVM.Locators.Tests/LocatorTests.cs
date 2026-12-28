using Dreamine.MVVM.Interfaces.Locators;
using Xunit;

namespace Dreamine.MVVM.Locators.Tests
{
public sealed class LocatorTests : IDisposable
{
    public LocatorTests() => ViewModelLocator.Reset();

    public void Dispose() => ViewModelLocator.Reset();

    [Theory]
    [InlineData(typeof(Samples.Views.MainWindow), true)]
    [InlineData(typeof(Samples.Views.SettingsPage), true)]
    [InlineData(typeof(Samples.Views.StatusControl), true)]
    [InlineData(typeof(Samples.ViewModels.MainWindowViewModel), false)]
    [InlineData(typeof(Samples.AbstractDialog), false)]
    public void IsLikelyViewType_RecognizesSupportedConcreteViews(Type type, bool expected)
    {
        Assert.Equal(expected, ViewNamingConvention.IsLikelyViewType(type));
    }

    [Fact]
    public void NamingConvention_PrioritizesMatchingViewModelNamespace()
    {
        string[] candidates = ViewNamingConvention.GetViewModelTypeNameCandidates(typeof(Samples.Views.MainWindow));

        Assert.Equal("Dreamine.MVVM.Locators.Tests.Samples.Views.MainWindowViewModel", candidates[0]);
        Assert.Contains("Dreamine.MVVM.Locators.Tests.Samples.ViewModels.MainWindowViewModel", candidates);
        Assert.Equal(candidates.Length, candidates.Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public void NamingConvention_MapsViewModelBackToViewCandidates()
    {
        string[] candidates = ViewNamingConvention.GetViewTypeNameCandidates(typeof(Samples.ViewModels.MainWindowViewModel));

        Assert.Contains("Dreamine.MVVM.Locators.Tests.Samples.Views.MainWindow", candidates);
        Assert.DoesNotContain(candidates, candidate => candidate.EndsWith("ViewModel", StringComparison.Ordinal));
    }

    [Fact]
    public void StringNamingConvention_MapsStandardAndPageModelNames()
    {
        string[] standard = ViewNamingConvention.GetViewTypeNameCandidates("MyApp.ViewModels.DashboardViewModel");
        string[] pages = ViewNamingConvention.GetViewTypeNameCandidates("MyApp.PageModels.SettingsPageModel");

        Assert.Contains("MyApp.Views.Dashboard", standard);
        Assert.Contains("MyApp.Pages.SettingsPage", pages);
        Assert.Throws<ArgumentException>(() => ViewNamingConvention.GetViewTypeNameCandidates(" "));
    }

    [Fact]
    public void ReverseConvention_ReturnsNoCandidatesForNonViewModelType()
    {
        Assert.Empty(ViewNamingConvention.GetViewTypeNameCandidates(typeof(Samples.UnmatchedWidget)));
    }

    [Fact]
    public void ManualRegistration_UsesConfiguredResolver()
    {
        var expected = new Samples.ViewModels.MainWindowViewModel();
        var resolver = new StubResolver(expected);
        ViewModelLocator.Register(typeof(Samples.Views.MainWindow), typeof(Samples.ViewModels.MainWindowViewModel));
        ViewModelLocator.RegisterResolver(resolver);

        object? resolved = ViewModelLocator.Resolve(typeof(Samples.Views.MainWindow));

        Assert.Same(expected, resolved);
        Assert.Equal(typeof(Samples.ViewModels.MainWindowViewModel), resolver.LastRequestedType);
    }

    [Fact]
    public void Resolve_WithoutResolver_ExplainsRequiredConfiguration()
    {
        ViewModelLocator.Register(typeof(Samples.Views.MainWindow), typeof(Samples.ViewModels.MainWindowViewModel));

        InvalidOperationException error = Assert.Throws<InvalidOperationException>(
            () => ViewModelLocator.Resolve(typeof(Samples.Views.MainWindow)));

        Assert.Contains("no ViewModel resolver is configured", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Resolve_WhenResolverReturnsNull_ExplainsRegistrationRequirement()
    {
        ViewModelLocator.Register(typeof(Samples.Views.MainWindow), typeof(Samples.ViewModels.MainWindowViewModel));
        ViewModelLocator.RegisterResolver(new StubResolver(null));

        InvalidOperationException error = Assert.Throws<InvalidOperationException>(
            () => ViewModelLocator.Resolve(typeof(Samples.Views.MainWindow)));

        Assert.Contains("was not resolved by the configured resolver", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Resolve_ReturnsNull_WhenNoConventionMatchExists()
    {
        Assert.Null(ViewModelLocator.Resolve(typeof(Samples.UnmatchedWidget)));
    }

    [Fact]
    public void ResolveView_CreatesConventionMatchedView()
    {
        object? view = ViewModelLocator.ResolveView(typeof(Samples.ViewModels.MainWindowViewModel));

        Assert.IsType<Samples.Views.MainWindow>(view);
    }

    [Fact]
    public void Clear_KeepsResolver_WhileResetRemovesIt()
    {
        var expected = new Samples.ViewModels.MainWindowViewModel();
        ViewModelLocator.RegisterResolver(new StubResolver(expected));
        ViewModelLocator.Register(typeof(Samples.Views.MainWindow), typeof(Samples.ViewModels.MainWindowViewModel));

        ViewModelLocator.Clear();
        ViewModelLocator.Register(typeof(Samples.Views.MainWindow), typeof(Samples.ViewModels.MainWindowViewModel));
        Assert.Same(expected, ViewModelLocator.Resolve(typeof(Samples.Views.MainWindow)));

        ViewModelLocator.Reset();
        ViewModelLocator.Register(typeof(Samples.Views.MainWindow), typeof(Samples.ViewModels.MainWindowViewModel));
        Assert.Throws<InvalidOperationException>(() => ViewModelLocator.Resolve(typeof(Samples.Views.MainWindow)));
    }

    [Fact]
    public void RegisterAll_FindsConventionPairsInAssembly()
    {
        var expected = new Samples.ViewModels.MainWindowViewModel();
        ViewModelLocator.RegisterResolver(new StubResolver(expected));

        ViewModelLocator.RegisterAll(typeof(Samples.Views.MainWindow).Assembly);

        Assert.Same(expected, ViewModelLocator.Resolve(typeof(Samples.Views.MainWindow)));
    }

    /// <summary>Convention lookup caches types but delegates every instance to the current resolver.</summary>
    [Fact]
    public void ConventionCacheNeverRetainsAResolvedInstance()
    {
        var view = typeof(Samples.Views.MainWindow);
        var vm = typeof(Samples.ViewModels.MainWindowViewModel);
        var first = new Samples.ViewModels.MainWindowViewModel();
        var second = new Samples.ViewModels.MainWindowViewModel();
        ViewModelLocator.RegisterResolver(new StubResolver(first));
        Assert.Same(first, ViewModelLocator.Resolve(view));
        ViewModelLocator.ClearResolver();
        Assert.Throws<InvalidOperationException>(() => ViewModelLocator.Resolve(view));
        ViewModelLocator.RegisterResolver(new StubResolver(second));
        Assert.Same(second, ViewModelLocator.Resolve(view));
        var original = ViewModelLocator.ResolveView(vm);
        Assert.IsType<Samples.Views.MainWindow>(original);
        Assert.NotSame(original, ViewModelLocator.ResolveView(vm));
        Assert.Null(ViewModelLocator.ResolveView(typeof(Samples.UnmatchedWidget)));
        Assert.Null(ViewModelLocator.ResolveView(typeof(Samples.UnmatchedWidget)));
    }

    /// <summary>Repeated registration may not replace a manual pair or infer a missing view.</summary>
    [Fact]
    public void DiscoveryKeepsExplicitMappingsAndRepeatedMisses()
    {
        var view = typeof(Samples.Views.MainWindow);
        var alternate = typeof(Samples.UnmatchedWidget);
        var stub = new StubResolver(new Samples.UnmatchedWidget());
        ViewModelLocator.Register(view, alternate);
        ViewModelLocator.RegisterResolver(stub);
        ViewModelLocator.RegisterAll(view.Assembly);
        ViewModelLocator.RegisterAll(view.Assembly);
        Assert.IsType<Samples.UnmatchedWidget>(ViewModelLocator.Resolve(view));
        Assert.Equal(alternate, stub.LastRequestedType);
        Assert.Null(ViewModelLocator.Resolve(alternate));
        Assert.Null(ViewModelLocator.Resolve(alternate));
    }

    /// <summary>Invalid view identities should fail before a cache lookup, without corrupting the map.</summary>
    [Fact]
    public void NullArgumentsIdentifyTheInvalidContract()
    {
        var view = typeof(Samples.Views.MainWindow);
        Assert.Throws<ArgumentNullException>("viewType", () => ViewModelLocator.Register(null!, view));
        Assert.Throws<ArgumentNullException>("viewModelType", () => ViewModelLocator.Register(view, null!));
        Assert.Throws<ArgumentNullException>("resolver", () => ViewModelLocator.RegisterResolver(null!));
        Assert.Throws<ArgumentNullException>("assembly", () => ViewModelLocator.RegisterAll(null!));
        Assert.Throws<ArgumentNullException>("viewType", () => ViewModelLocator.Resolve(null!));
        Assert.Throws<ArgumentNullException>("viewModelType", () => ViewModelLocator.ResolveView(null!));
        Assert.Throws<ArgumentNullException>("type", () => ViewNamingConvention.IsLikelyViewType(null!));
        Assert.Throws<ArgumentNullException>("viewType", () => ViewNamingConvention.GetViewModelTypeNameCandidates(null!));
        Assert.Throws<ArgumentNullException>("viewModelType", () => ViewNamingConvention.GetViewTypeNameCandidates((Type)null!));
        Assert.Throws<ArgumentException>("viewModelFullName", () => ViewNamingConvention.GetViewTypeNameCandidates("  "));
    }

    /// <summary>Nested namespaces should map bidirectionally without duplicate candidates.</summary>
    [Fact]
    public void NestedViewNamespacesUseTheParallelModelNamespace()
    {
        var models = ViewNamingConvention.GetViewModelTypeNameCandidates(typeof(Samples.Views.Stock.OrderView));
        Assert.Contains(typeof(Samples.ViewModels.Stock.OrderViewViewModel).FullName, models);
        var views = ViewNamingConvention.GetViewTypeNameCandidates(typeof(Samples.ViewModels.Stock.OrderViewViewModel));
        Assert.Contains(typeof(Samples.Views.Stock.OrderView).FullName, views);
        Assert.Equal(views.Distinct(StringComparer.Ordinal), views);
        Assert.Equal(models.Distinct(StringComparer.Ordinal), models);
    }

    private sealed class StubResolver(object? instance) : IViewModelResolver
    {
        public Type? LastRequestedType { get; private set; }

        public object? Resolve(Type viewModelType)
        {
            LastRequestedType = viewModelType;
            return instance;
        }
    }
}
}

namespace Dreamine.MVVM.Locators.Tests.Samples.Views
{
    public sealed class MainWindow;
    public sealed class SettingsPage;
    public sealed class StatusControl;
}

namespace Dreamine.MVVM.Locators.Tests.Samples.ViewModels
{
    public sealed class MainWindowViewModel;
}

namespace Dreamine.MVVM.Locators.Tests.Samples
{
    public abstract class AbstractDialog;
    public sealed class UnmatchedWidget;
}

namespace Dreamine.MVVM.Locators.Tests.Samples.Views.Stock
{
    /// <summary>A view in a nested feature namespace.</summary>
    public sealed class OrderView;
}

namespace Dreamine.MVVM.Locators.Tests.Samples.ViewModels.Stock
{
    /// <summary>The corresponding model in the parallel feature namespace.</summary>
    public sealed class OrderViewViewModel;
}
