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
