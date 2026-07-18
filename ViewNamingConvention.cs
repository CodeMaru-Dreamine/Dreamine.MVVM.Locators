using System;
using System.Collections.Generic;
using System.Linq;

namespace Dreamine.MVVM.Locators
{
    /// <summary>
    /// \if KO
    /// <para>View 및 ViewModel 타입 이름을 확인하기 위한 공통 명명 규칙을 제공합니다.</para>
    /// \endif
    /// \if EN
    /// <para>Provides shared naming rules for resolving View and ViewModel type names.</para>
    /// \endif
    /// </summary>
    public static class ViewNamingConvention
    {
        /// <summary>
        /// \if KO
        /// <para>View Models Token 값을 보관합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Stores the view models token value.</para>
        /// \endif
        /// </summary>
        private const string ViewModelsToken = "ViewModels";
        /// <summary>
        /// \if KO
        /// <para>View Model Token 값을 보관합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Stores the view model token value.</para>
        /// \endif
        /// </summary>
        private const string ViewModelToken = "ViewModel";
        /// <summary>
        /// \if KO
        /// <para>Views Token 값을 보관합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Stores the views token value.</para>
        /// \endif
        /// </summary>
        private const string ViewsToken = "Views";
        /// <summary>
        /// \if KO
        /// <para>View Token 값을 보관합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Stores the view token value.</para>
        /// \endif
        /// </summary>
        private const string ViewToken = "View";
        /// <summary>
        /// \if KO
        /// <para>Pages Token 값을 보관합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Stores the pages token value.</para>
        /// \endif
        /// </summary>
        private const string PagesToken = "Pages";
        /// <summary>
        /// \if KO
        /// <para>Page Models Token 값을 보관합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Stores the page models token value.</para>
        /// \endif
        /// </summary>
        private const string PageModelsToken = "PageModels";
        /// <summary>
        /// \if KO
        /// <para>Page Model Token 값을 보관합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Stores the page model token value.</para>
        /// \endif
        /// </summary>
        private const string PageModelToken = "PageModel";
        /// <summary>
        /// \if KO
        /// <para>Page Token 값을 보관합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Stores the page token value.</para>
        /// \endif
        /// </summary>
        private const string PageToken = "Page";
        /// <summary>
        /// \if KO
        /// <para>Dot View Model Token 값을 보관합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Stores the dot view model token value.</para>
        /// \endif
        /// </summary>
        private const string DotViewModelToken = ".ViewModel";
        /// <summary>
        /// \if KO
        /// <para>Empty Token 값을 보관합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Stores the empty token value.</para>
        /// \endif
        /// </summary>
        private const string EmptyToken = "";

        /// <summary>
        /// \if KO
        /// <para>지정한 타입이 알려진 View 명명 패턴에 해당하는지 판단합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Determines whether the specified type is likely to be a View type.</para>
        /// \endif
        /// </summary>
        /// <param name="type">
        /// \if KO
        /// <para>검사할 타입입니다.</para>
        /// \endif
        /// \if EN
        /// <para>The type to inspect.</para>
        /// \endif
        /// </param>
        /// <returns>
        /// \if KO
        /// <para>알려진 View 명명 패턴과 일치하면 <see langword="true"/>입니다.</para>
        /// \endif
        /// \if EN
        /// <para><see langword="true"/> when the type matches a known View naming pattern.</para>
        /// \endif
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// \if KO
        /// <para><paramref name="type"/>이 <see langword="null"/>인 경우 발생합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Thrown when <paramref name="type"/> is <see langword="null"/>.</para>
        /// \endif
        /// </exception>
        public static bool IsLikelyViewType(Type type)
        {
            ArgumentNullException.ThrowIfNull(type);

            if (!type.IsClass || type.IsAbstract)
            {
                return false;
            }

            string name = type.Name;

            return name.EndsWith("Window", StringComparison.Ordinal)
                || name.EndsWith("Page", StringComparison.Ordinal)
                || name.EndsWith("View", StringComparison.Ordinal)
                || name.EndsWith("Control", StringComparison.Ordinal)
                || name.EndsWith("Dialog", StringComparison.Ordinal)
                || name.EndsWith("Screen", StringComparison.Ordinal)
                || name.EndsWith("Panel", StringComparison.Ordinal);
        }

        /// <summary>
        /// \if KO
        /// <para>지정한 View 타입에 대응하는 ViewModel 전체 타입 이름 후보를 만듭니다.</para>
        /// \endif
        /// \if EN
        /// <para>Creates full type-name candidates for a ViewModel corresponding to the specified View type.</para>
        /// \endif
        /// </summary>
        /// <param name="viewType">
        /// \if KO
        /// <para>View 타입입니다.</para>
        /// \endif
        /// \if EN
        /// <para>The View type.</para>
        /// \endif
        /// </param>
        /// <returns>
        /// \if KO
        /// <para>구체적인 순서대로 정렬되고 중복이 제거된 ViewModel 전체 이름 후보입니다.</para>
        /// \endif
        /// \if EN
        /// <para>Distinct ViewModel full-name candidates ordered from most to least specific.</para>
        /// \endif
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// \if KO
        /// <para><paramref name="viewType"/>이 <see langword="null"/>인 경우 발생합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Thrown when <paramref name="viewType"/> is <see langword="null"/>.</para>
        /// \endif
        /// </exception>
        public static string[] GetViewModelTypeNameCandidates(Type viewType)
        {
            ArgumentNullException.ThrowIfNull(viewType);

            string viewName = viewType.Name;
            string viewNamespace = viewType.Namespace ?? string.Empty;
            string rootNamespace = GetRootNamespace(viewNamespace);
            string candidateViewModelName = $"{viewName}ViewModel";

            List<string> results = [];

            foreach (string ns in BuildViewModelCandidateNamespaces(viewNamespace, rootNamespace))
            {
                AddIfNotEmpty(results, string.IsNullOrWhiteSpace(ns)
                    ? candidateViewModelName
                    : $"{ns}.{candidateViewModelName}");
            }

            AddIfNotEmpty(results, candidateViewModelName);

            return [.. results.Distinct(StringComparer.Ordinal)];
        }

        /// <summary>
        /// \if KO
        /// <para>지정한 ViewModel 타입에 대응하는 View 전체 타입 이름 후보를 만듭니다.</para>
        /// \endif
        /// \if EN
        /// <para>Creates full type-name candidates for a View corresponding to the specified ViewModel type.</para>
        /// \endif
        /// </summary>
        /// <param name="viewModelType">
        /// \if KO
        /// <para>ViewModel 타입입니다.</para>
        /// \endif
        /// \if EN
        /// <para>The ViewModel type.</para>
        /// \endif
        /// </param>
        /// <returns>
        /// \if KO
        /// <para>구체적인 순서대로 정렬된 View 전체 이름 후보이며 명명 규칙이 맞지 않으면 빈 배열입니다.</para>
        /// \endif
        /// \if EN
        /// <para>View full-name candidates ordered from most to least specific, or an empty array when the naming rule does not match.</para>
        /// \endif
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// \if KO
        /// <para><paramref name="viewModelType"/>이 <see langword="null"/>인 경우 발생합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Thrown when <paramref name="viewModelType"/> is <see langword="null"/>.</para>
        /// \endif
        /// </exception>
        public static string[] GetViewTypeNameCandidates(Type viewModelType)
        {
            ArgumentNullException.ThrowIfNull(viewModelType);

            string viewModelName = viewModelType.Name;
            if (!viewModelName.EndsWith(ViewModelToken, StringComparison.Ordinal))
            {
                return [];
            }

            string viewName = viewModelName[..^ViewModelToken.Length];
            string viewModelNamespace = viewModelType.Namespace ?? string.Empty;
            string rootNamespace = GetRootNamespace(viewModelNamespace);

            List<string> results = [];

            foreach (string ns in BuildViewCandidateNamespaces(viewModelNamespace, rootNamespace))
            {
                AddIfNotEmpty(results, string.IsNullOrWhiteSpace(ns)
                    ? viewName
                    : $"{ns}.{viewName}");
            }

            AddIfNotEmpty(results, viewName);

            return [.. results.Distinct(StringComparer.Ordinal)];
        }

        /// <summary>
        /// \if KO
        /// <para>ViewModel 전체 타입 이름에서 View 전체 타입 이름 후보를 만듭니다.</para>
        /// \endif
        /// \if EN
        /// <para>Creates full type-name candidates for a View from a ViewModel full type name.</para>
        /// \endif
        /// </summary>
        /// <param name="viewModelFullName">
        /// \if KO
        /// <para>ViewModel의 전체 타입 이름입니다.</para>
        /// \endif
        /// \if EN
        /// <para>The full type name of the ViewModel.</para>
        /// \endif
        /// </param>
        /// <returns>
        /// \if KO
        /// <para>중복과 원래 이름이 제거된 View 전체 이름 후보입니다.</para>
        /// \endif
        /// \if EN
        /// <para>View full-name candidates with duplicates and the original name removed.</para>
        /// \endif
        /// </returns>
        /// <exception cref="ArgumentException">
        /// \if KO
        /// <para><paramref name="viewModelFullName"/>이 비어 있거나 공백인 경우 발생합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Thrown when <paramref name="viewModelFullName"/> is empty or whitespace.</para>
        /// \endif
        /// </exception>
        public static string[] GetViewTypeNameCandidates(string viewModelFullName)
        {
            if (string.IsNullOrWhiteSpace(viewModelFullName))
            {
                throw new ArgumentException("ViewModel full name must not be empty.", nameof(viewModelFullName));
            }

            string[] candidates =
            [
                viewModelFullName.Replace(ViewModelsToken, ViewsToken).Replace(ViewModelToken, ViewToken),
                viewModelFullName.Replace(ViewModelsToken, ViewsToken).Replace(ViewModelToken, EmptyToken),
                viewModelFullName.Replace(ViewModelsToken, PagesToken).Replace(ViewModelToken, ViewToken),
                viewModelFullName.Replace(ViewModelsToken, PagesToken).Replace(ViewModelToken, EmptyToken),
                viewModelFullName.Replace(DotViewModelToken, EmptyToken),
                viewModelFullName.Replace(DotViewModelToken, ViewToken),
                viewModelFullName.Replace(PageModelsToken, PagesToken).Replace(PageModelToken, PageToken),
                viewModelFullName.Replace(PageModelsToken, PagesToken).Replace(PageModelToken, EmptyToken)
            ];

            return candidates
                .Where(candidate => !string.IsNullOrWhiteSpace(candidate))
                .Where(candidate => !string.Equals(candidate, viewModelFullName, StringComparison.Ordinal))
                .Where(candidate => !candidate.EndsWith(ViewModelToken, StringComparison.Ordinal))
                .Distinct(StringComparer.Ordinal)
                .ToArray();
        }

        /// <summary>
        /// \if KO
        /// <para>View 네임스페이스에서 ViewModel 검색용 네임스페이스 후보를 만듭니다.</para>
        /// \endif
        /// \if EN
        /// <para>Builds namespace candidates for locating a ViewModel from a View namespace.</para>
        /// \endif
        /// </summary>
        /// <param name="viewNamespace">
        /// \if KO
        /// <para>원본 View 네임스페이스입니다.</para>
        /// \endif
        /// \if EN
        /// <para>The source View namespace.</para>
        /// \endif
        /// </param>
        /// <param name="rootNamespace">
        /// \if KO
        /// <para>루트 네임스페이스입니다.</para>
        /// \endif
        /// \if EN
        /// <para>The root namespace.</para>
        /// \endif
        /// </param>
        /// <returns>
        /// \if KO
        /// <para>중복이 제거된 네임스페이스 후보 배열입니다.</para>
        /// \endif
        /// \if EN
        /// <para>A distinct array of namespace candidates.</para>
        /// \endif
        /// </returns>
        private static string[] BuildViewModelCandidateNamespaces(string viewNamespace, string rootNamespace)
        {
            List<string> results = [];

            AddIfNotEmpty(results, viewNamespace);

            foreach (string candidate in BuildNamespaceReplacementCandidates(viewNamespace, ViewModelsToken))
            {
                AddIfNotEmpty(results, candidate);
            }

            foreach (string parentNs in ExpandParentNamespaces(viewNamespace))
            {
                AddIfNotEmpty(results, $"{parentNs}.ViewModels");
                AddIfNotEmpty(results, parentNs);
            }

            AddIfNotEmpty(results, $"{rootNamespace}.ViewModels");
            AddIfNotEmpty(results, rootNamespace);

            return [.. results.Distinct(StringComparer.Ordinal)];
        }

        /// <summary>
        /// \if KO
        /// <para>ViewModel 네임스페이스에서 View 검색용 네임스페이스 후보를 만듭니다.</para>
        /// \endif
        /// \if EN
        /// <para>Builds namespace candidates for locating a View from a ViewModel namespace.</para>
        /// \endif
        /// </summary>
        /// <param name="viewModelNamespace">
        /// \if KO
        /// <para>원본 ViewModel 네임스페이스입니다.</para>
        /// \endif
        /// \if EN
        /// <para>The source ViewModel namespace.</para>
        /// \endif
        /// </param>
        /// <param name="rootNamespace">
        /// \if KO
        /// <para>루트 네임스페이스입니다.</para>
        /// \endif
        /// \if EN
        /// <para>The root namespace.</para>
        /// \endif
        /// </param>
        /// <returns>
        /// \if KO
        /// <para>중복이 제거된 네임스페이스 후보 배열입니다.</para>
        /// \endif
        /// \if EN
        /// <para>A distinct array of namespace candidates.</para>
        /// \endif
        /// </returns>
        private static string[] BuildViewCandidateNamespaces(string viewModelNamespace, string rootNamespace)
        {
            List<string> results = [];

            AddIfNotEmpty(results, viewModelNamespace);

            foreach (string candidate in BuildViewNamespaceCandidatesFromViewModel(viewModelNamespace))
            {
                AddIfNotEmpty(results, candidate);
            }

            foreach (string parentNs in ExpandParentNamespaces(viewModelNamespace))
            {
                AddIfNotEmpty(results, $"{parentNs}.Views");
                AddIfNotEmpty(results, $"{parentNs}.View");
                AddIfNotEmpty(results, $"{parentNs}.Pages");
                AddIfNotEmpty(results, $"{parentNs}.GUI");
                AddIfNotEmpty(results, $"{parentNs}.GUIs");
                AddIfNotEmpty(results, $"{parentNs}.Dialogs");
                AddIfNotEmpty(results, $"{parentNs}.Screens");
                AddIfNotEmpty(results, parentNs);
            }

            AddIfNotEmpty(results, $"{rootNamespace}.Views");
            AddIfNotEmpty(results, $"{rootNamespace}.View");
            AddIfNotEmpty(results, $"{rootNamespace}.Pages");
            AddIfNotEmpty(results, $"{rootNamespace}.GUI");
            AddIfNotEmpty(results, $"{rootNamespace}.GUIs");
            AddIfNotEmpty(results, $"{rootNamespace}.Dialogs");
            AddIfNotEmpty(results, $"{rootNamespace}.Screens");
            AddIfNotEmpty(results, rootNamespace);

            return [.. results.Distinct(StringComparer.Ordinal)];
        }

        /// <summary>
        /// \if KO
        /// <para>알려진 View 관련 네임스페이스 토큰을 지정한 토큰으로 바꾼 후보를 열거합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Enumerates candidates formed by replacing known View-related namespace tokens.</para>
        /// \endif
        /// </summary>
        /// <param name="sourceNamespace">
        /// \if KO
        /// <para>원본 네임스페이스입니다.</para>
        /// \endif
        /// \if EN
        /// <para>The source namespace.</para>
        /// \endif
        /// </param>
        /// <param name="replacement">
        /// \if KO
        /// <para>적용할 대체 토큰입니다.</para>
        /// \endif
        /// \if EN
        /// <para>The replacement token.</para>
        /// \endif
        /// </param>
        /// <returns>
        /// \if KO
        /// <para>바뀐 네임스페이스 후보 시퀀스입니다.</para>
        /// \endif
        /// \if EN
        /// <para>A sequence of replaced namespace candidates.</para>
        /// \endif
        /// </returns>
        private static IEnumerable<string> BuildNamespaceReplacementCandidates(string sourceNamespace, string replacement)
        {
            if (string.IsNullOrWhiteSpace(sourceNamespace))
            {
                yield break;
            }

            string[] tokens =
            [
                "Views",
                "View",
                "Pages",
                "Page",
                "Windows",
                "Window",
                "Dialogs",
                "Dialog",
                "GUI",
                "GUIs",
                "Screens",
                "Screen",
                "Controls",
                "Control"
            ];

            foreach (string token in tokens)
            {
                foreach (string candidate in ReplaceNamespaceToken(sourceNamespace, token, replacement))
                {
                    yield return candidate;
                }
            }
        }

        /// <summary>
        /// \if KO
        /// <para>ViewModel 네임스페이스에서 여러 View 네임스페이스 후보를 열거합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Enumerates multiple View namespace candidates from a ViewModel namespace.</para>
        /// \endif
        /// </summary>
        /// <param name="sourceNamespace">
        /// \if KO
        /// <para>원본 ViewModel 네임스페이스입니다.</para>
        /// \endif
        /// \if EN
        /// <para>The source ViewModel namespace.</para>
        /// \endif
        /// </param>
        /// <returns>
        /// \if KO
        /// <para>View 네임스페이스 후보 시퀀스입니다.</para>
        /// \endif
        /// \if EN
        /// <para>A sequence of View namespace candidates.</para>
        /// \endif
        /// </returns>
        private static IEnumerable<string> BuildViewNamespaceCandidatesFromViewModel(string sourceNamespace)
        {
            if (string.IsNullOrWhiteSpace(sourceNamespace))
            {
                yield break;
            }

            string[] replacements =
            [
                "Views",
                "View",
                "Pages",
                "Page",
                "Windows",
                "Window",
                "Dialogs",
                "Dialog",
                "GUI",
                "GUIs",
                "Screens",
                "Screen",
                "Controls",
                "Control"
            ];

            foreach (string replacement in replacements)
            {
                foreach (string candidate in ReplaceNamespaceToken(sourceNamespace, ViewModelsToken, replacement))
                {
                    yield return candidate;
                }
            }
        }

        /// <summary>
        /// \if KO
        /// <para>네임스페이스의 중간 또는 마지막 토큰이 일치하면 이를 바꾼 값을 열거합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Enumerates namespace values whose matching middle or final token has been replaced.</para>
        /// \endif
        /// </summary>
        /// <param name="sourceNamespace">
        /// \if KO
        /// <para>원본 네임스페이스입니다.</para>
        /// \endif
        /// \if EN
        /// <para>The source namespace.</para>
        /// \endif
        /// </param>
        /// <param name="from">
        /// \if KO
        /// <para>찾을 토큰입니다.</para>
        /// \endif
        /// \if EN
        /// <para>The token to find.</para>
        /// \endif
        /// </param>
        /// <param name="to">
        /// \if KO
        /// <para>대체 토큰입니다.</para>
        /// \endif
        /// \if EN
        /// <para>The replacement token.</para>
        /// \endif
        /// </param>
        /// <returns>
        /// \if KO
        /// <para>토큰이 바뀐 네임스페이스 시퀀스입니다.</para>
        /// \endif
        /// \if EN
        /// <para>A sequence of namespaces with the token replaced.</para>
        /// \endif
        /// </returns>
        private static IEnumerable<string> ReplaceNamespaceToken(string sourceNamespace, string from, string to)
        {
            string middleToken = $".{from}.";
            if (sourceNamespace.Contains(middleToken, StringComparison.Ordinal))
            {
                yield return sourceNamespace.Replace(middleToken, $".{to}.", StringComparison.Ordinal);
            }

            string endToken = $".{from}";
            if (sourceNamespace.EndsWith(endToken, StringComparison.Ordinal))
            {
                yield return sourceNamespace[..^from.Length] + to;
            }
        }

        /// <summary>
        /// \if KO
        /// <para>지정한 네임스페이스의 부모 네임스페이스를 가까운 순서대로 반환합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Returns parent namespaces of the specified namespace from nearest to farthest.</para>
        /// \endif
        /// </summary>
        /// <param name="ns">
        /// \if KO
        /// <para>확장할 네임스페이스입니다.</para>
        /// \endif
        /// \if EN
        /// <para>The namespace to expand.</para>
        /// \endif
        /// </param>
        /// <returns>
        /// \if KO
        /// <para>부모 네임스페이스 시퀀스입니다.</para>
        /// \endif
        /// \if EN
        /// <para>The parent namespace sequence.</para>
        /// \endif
        /// </returns>
        private static IEnumerable<string> ExpandParentNamespaces(string? ns)
        {
            if (string.IsNullOrWhiteSpace(ns))
            {
                return Array.Empty<string>();
            }

            List<string> results = [];
            string current = ns;

            while (!string.IsNullOrWhiteSpace(current))
            {
                int lastDot = current.LastIndexOf('.');
                if (lastDot < 0)
                {
                    break;
                }

                current = current[..lastDot];
                if (!string.IsNullOrWhiteSpace(current))
                {
                    results.Add(current);
                }
            }

            return results;
        }

        /// <summary>
        /// \if KO
        /// <para>전체 네임스페이스에서 첫 번째 루트 구간을 가져옵니다.</para>
        /// \endif
        /// \if EN
        /// <para>Gets the first root segment from a full namespace.</para>
        /// \endif
        /// </summary>
        /// <param name="ns">
        /// \if KO
        /// <para>전체 네임스페이스입니다.</para>
        /// \endif
        /// \if EN
        /// <para>The full namespace.</para>
        /// \endif
        /// </param>
        /// <returns>
        /// \if KO
        /// <para>루트 구간이며 입력이 비어 있으면 빈 문자열입니다.</para>
        /// \endif
        /// \if EN
        /// <para>The root segment, or an empty string when the input is empty.</para>
        /// \endif
        /// </returns>
        private static string GetRootNamespace(string ns)
        {
            if (string.IsNullOrWhiteSpace(ns))
            {
                return string.Empty;
            }

            int index = ns.IndexOf('.');
            return index < 0 ? ns : ns[..index];
        }

        /// <summary>
        /// \if KO
        /// <para>값이 비어 있지 않을 때만 목록에 추가합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Adds a value to the list only when it is not empty or whitespace.</para>
        /// \endif
        /// </summary>
        /// <param name="list">
        /// \if KO
        /// <para>값을 추가할 목록입니다.</para>
        /// \endif
        /// \if EN
        /// <para>The destination list.</para>
        /// \endif
        /// </param>
        /// <param name="value">
        /// \if KO
        /// <para>조건부로 추가할 값입니다.</para>
        /// \endif
        /// \if EN
        /// <para>The value to add conditionally.</para>
        /// \endif
        /// </param>
        private static void AddIfNotEmpty(List<string> list, string? value)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                list.Add(value);
            }
        }
    }
}
