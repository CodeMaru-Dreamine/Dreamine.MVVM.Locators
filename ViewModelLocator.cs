using Dreamine.MVVM.Interfaces.Locators;
using System.Reflection;

namespace Dreamine.MVVM.Locators
{
    /// <summary>
    /// \if KO
    /// <para>View와 ViewModel 간의 타입 매핑 및 인스턴스 생성을 이름과 네임스페이스 규칙으로 지원합니다.</para>
    /// \endif
    /// \if EN
    /// <para>Supports convention-based type mapping and instance creation between Views and ViewModels.</para>
    /// \endif
    /// </summary>
    public static class ViewModelLocator
    {
        /// <summary>
        /// \if KO
        /// <para>sync Root 값을 보관합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Stores the sync root value.</para>
        /// \endif
        /// </summary>
        private static readonly object _syncRoot = new();
        /// <summary>
        /// \if KO
        /// <para>map 값을 보관합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Stores the map value.</para>
        /// \endif
        /// </summary>
        private static readonly Dictionary<Type, Type> _map = new(32);
        /// <summary>
        /// \if KO
        /// <para>view Model Type Cache 값을 보관합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Stores the view model type cache value.</para>
        /// \endif
        /// </summary>
        private static readonly Dictionary<Type, Type?> _viewModelTypeCache = new(32);
        /// <summary>
        /// \if KO
        /// <para>view Type Cache 값을 보관합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Stores the view type cache value.</para>
        /// \endif
        /// </summary>
        private static readonly Dictionary<Type, Type?> _viewTypeCache = new(32);
        /// <summary>
        /// \if KO
        /// <para>resolver 값을 보관합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Stores the resolver value.</para>
        /// \endif
        /// </summary>
        private static IViewModelResolver? _resolver;
        /// <summary>
        /// \if KO
        /// <para>all Loadable Types Cache 값을 보관합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Stores the all loadable types cache value.</para>
        /// \endif
        /// </summary>
        private static Type[]? _allLoadableTypesCache;

        /// <summary>
        /// \if KO
        /// <para>어셈블리 로드 시 타입 검색 캐시가 초기화되도록 로케이터를 구성합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Configures the locator to clear type lookup caches when an assembly is loaded.</para>
        /// \endif
        /// </summary>
        static ViewModelLocator()
        {
            AppDomain.CurrentDomain.AssemblyLoad += (_, _) => ClearTypeCache();
        }

        /// <summary>
        /// \if KO
        /// <para>View와 ViewModel 타입 매핑을 수동으로 등록합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Manually registers a View-to-ViewModel type mapping.</para>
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
        /// <param name="viewModelType">
        /// \if KO
        /// <para>ViewModel 타입입니다.</para>
        /// \endif
        /// \if EN
        /// <para>The ViewModel type.</para>
        /// \endif
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// \if KO
        /// <para>인수 중 하나가 <see langword="null"/>인 경우 발생합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Thrown when either argument is <see langword="null"/>.</para>
        /// \endif
        /// </exception>
        public static void Register(Type viewType, Type viewModelType)
        {
            ArgumentNullException.ThrowIfNull(viewType);
            ArgumentNullException.ThrowIfNull(viewModelType);

            lock (_syncRoot)
            {
                _map[viewType] = viewModelType;
                _viewModelTypeCache[viewType] = viewModelType;
            }
        }

        /// <summary>
        /// \if KO
        /// <para>외부 ViewModel 확인자를 등록합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Registers an external ViewModel resolver.</para>
        /// \endif
        /// </summary>
        /// <param name="resolver">
        /// \if KO
        /// <para>등록할 확인자 구현입니다.</para>
        /// \endif
        /// \if EN
        /// <para>The resolver implementation to register.</para>
        /// \endif
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// \if KO
        /// <para><paramref name="resolver"/>가 <see langword="null"/>인 경우 발생합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Thrown when <paramref name="resolver"/> is <see langword="null"/>.</para>
        /// \endif
        /// </exception>
        public static void RegisterResolver(IViewModelResolver resolver)
        {
            ArgumentNullException.ThrowIfNull(resolver);

            lock (_syncRoot)
            {
                _resolver = resolver;
            }
        }

        /// <summary>
        /// \if KO
        /// <para>구성된 ViewModel 확인자를 제거합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Removes the configured ViewModel resolver.</para>
        /// \endif
        /// </summary>
        public static void ClearResolver()
        {
            lock (_syncRoot)
            {
                _resolver = null;
            }
        }

        /// <summary>
        /// \if KO
        /// <para>구성된 확인자는 유지하고 등록된 매핑과 타입 검색 캐시를 지웁니다.</para>
        /// \endif
        /// \if EN
        /// <para>Clears registered mappings and type lookup caches while retaining the configured resolver.</para>
        /// \endif
        /// </summary>
        public static void Clear()
        {
            lock (_syncRoot)
            {
                _map.Clear();
                _viewModelTypeCache.Clear();
                _viewTypeCache.Clear();
                _allLoadableTypesCache = null;
            }
        }

        /// <summary>
        /// \if KO
        /// <para>등록된 매핑, 타입 검색 캐시 및 확인자를 포함한 모든 로케이터 상태를 초기화합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Clears all locator state, including mappings, type lookup caches, and the configured resolver.</para>
        /// \endif
        /// </summary>
        public static void Reset()
        {
            lock (_syncRoot)
            {
                _map.Clear();
                _viewModelTypeCache.Clear();
                _viewTypeCache.Clear();
                _allLoadableTypesCache = null;
                _resolver = null;
            }
        }

        /// <summary>
        /// \if KO
        /// <para>View 타입에 대응하는 ViewModel 인스턴스를 확인합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Resolves the ViewModel instance corresponding to a View type.</para>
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
        /// <para>확인된 ViewModel 인스턴스이며, 타입을 찾지 못하면 <see langword="null"/>입니다.</para>
        /// \endif
        /// \if EN
        /// <para>The resolved ViewModel instance, or <see langword="null"/> when no matching type is found.</para>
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
        /// <exception cref="InvalidOperationException">
        /// \if KO
        /// <para>확인자가 없거나 일치하는 인스턴스를 만들지 못한 경우 발생합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Thrown when no resolver is configured or it cannot create the matching instance.</para>
        /// \endif
        /// </exception>
        public static object? Resolve(Type viewType)
        {
            ArgumentNullException.ThrowIfNull(viewType);

            Type? mappedType;
            lock (_syncRoot)
            {
                _map.TryGetValue(viewType, out mappedType);
            }

            if (mappedType is not null)
            {
                return CreateInstance(mappedType);
            }

            Type? resolvedType = FindViewModelType(viewType);
            if (resolvedType is null)
            {
                return null;
            }

            Register(viewType, resolvedType);
            return CreateInstance(resolvedType);
        }

        /// <summary>
        /// \if KO
        /// <para>ViewModel 타입에 대응하는 View 인스턴스를 생성합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Creates the View instance corresponding to a ViewModel type.</para>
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
        /// <para>생성된 View 인스턴스이며, 타입을 찾지 못하면 <see langword="null"/>입니다.</para>
        /// \endif
        /// \if EN
        /// <para>The created View instance, or <see langword="null"/> when no matching type is found.</para>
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
        public static object? ResolveView(Type viewModelType)
        {
            ArgumentNullException.ThrowIfNull(viewModelType);

            Type? viewType = FindViewType(viewModelType);
            return viewType != null
                ? Activator.CreateInstance(viewType)
                : null;
        }

        /// <summary>
        /// \if KO
        /// <para>지정된 어셈블리에서 View와 ViewModel 매핑을 자동으로 등록합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Automatically registers View-to-ViewModel mappings from the specified assembly.</para>
        /// \endif
        /// </summary>
        /// <param name="assembly">
        /// \if KO
        /// <para>검색할 어셈블리입니다.</para>
        /// \endif
        /// \if EN
        /// <para>The assembly to search.</para>
        /// \endif
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// \if KO
        /// <para><paramref name="assembly"/>가 <see langword="null"/>인 경우 발생합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Thrown when <paramref name="assembly"/> is <see langword="null"/>.</para>
        /// \endif
        /// </exception>
        public static void RegisterAll(Assembly assembly)
        {
            ArgumentNullException.ThrowIfNull(assembly);

            Type[] allTypes = GetLoadableTypes(assembly)
                .Where(t => t is { IsClass: true, IsAbstract: false })
                .ToArray();

            IEnumerable<Type> viewCandidates = allTypes.Where(ViewNamingConvention.IsLikelyViewType);

            foreach (Type viewType in viewCandidates)
            {
                bool alreadyRegistered;
                lock (_syncRoot)
                {
                    alreadyRegistered = _map.ContainsKey(viewType);
                }

                if (alreadyRegistered)
                {
                    continue;
                }

                Type? viewModelType = FindViewModelType(viewType, allTypes);
                if (viewModelType != null)
                {
                    Register(viewType, viewModelType);
                }
            }
        }

        /// <summary>
        /// \if KO
        /// <para>이름 규칙과 선택적 타입 목록을 사용해 View에 대응하는 ViewModel 타입을 찾습니다.</para>
        /// \endif
        /// \if EN
        /// <para>Finds the ViewModel type corresponding to a View using naming conventions and an optional type set.</para>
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
        /// <param name="cachedTypes">
        /// \if KO
        /// <para>선택적으로 미리 확보한 검색 타입 목록입니다.</para>
        /// \endif
        /// \if EN
        /// <para>An optional preloaded set of types to search.</para>
        /// \endif
        /// </param>
        /// <returns>
        /// \if KO
        /// <para>대응하는 ViewModel 타입이며, 찾지 못하면 <see langword="null"/>입니다.</para>
        /// \endif
        /// \if EN
        /// <para>The matching ViewModel type, or <see langword="null"/> when none is found.</para>
        /// \endif
        /// </returns>
        private static Type? FindViewModelType(Type viewType, Type[]? cachedTypes = null)
        {
            if (cachedTypes is null)
            {
                lock (_syncRoot)
                {
                    if (_viewModelTypeCache.TryGetValue(viewType, out Type? cachedViewModelType))
                    {
                        return cachedViewModelType;
                    }
                }
            }

            Type[] allTypes = cachedTypes ?? GetAllLoadableTypes();
            string[] candidateNames = ViewNamingConvention.GetViewModelTypeNameCandidates(viewType);

            foreach (string candidateName in candidateNames)
            {
                Type? match = allTypes.FirstOrDefault(t =>
                    t.FullName == candidateName ||
                    t.Name == candidateName);

                if (match != null)
                {
                    if (cachedTypes is null)
                    {
                        lock (_syncRoot)
                        {
                            _viewModelTypeCache[viewType] = match;
                        }
                    }

                    return match;
                }
            }

            if (cachedTypes is null)
            {
                lock (_syncRoot)
                {
                    _viewModelTypeCache[viewType] = null;
                }
            }

            return null;
        }

        /// <summary>
        /// \if KO
        /// <para>현재 AppDomain의 모든 비동적 어셈블리에서 로드 가능한 구체 클래스 타입을 가져옵니다.</para>
        /// \endif
        /// \if EN
        /// <para>Gets loadable concrete class types from all non-dynamic assemblies in the current AppDomain.</para>
        /// \endif
        /// </summary>
        /// <returns>
        /// \if KO
        /// <para>캐시된 로드 가능 타입 배열입니다.</para>
        /// \endif
        /// \if EN
        /// <para>The cached array of loadable types.</para>
        /// \endif
        /// </returns>
        private static Type[] GetAllLoadableTypes()
        {
            lock (_syncRoot)
            {
                if (_allLoadableTypesCache is not null)
                {
                    return _allLoadableTypesCache;
                }
            }

            Type[] types = AppDomain.CurrentDomain
                    .GetAssemblies()
                    .Where(assembly => !assembly.IsDynamic)
                    .SelectMany(GetLoadableTypes)
                    .Where(type => type is { IsClass: true, IsAbstract: false })
                    .ToArray();

            lock (_syncRoot)
            {
                _allLoadableTypesCache ??= types;
                return _allLoadableTypesCache;
            }
        }

        /// <summary>
        /// \if KO
        /// <para>지정한 어셈블리에서 로드 가능한 타입만 가져옵니다.</para>
        /// \endif
        /// \if EN
        /// <para>Gets only the types that can be loaded from the specified assembly.</para>
        /// \endif
        /// </summary>
        /// <param name="assembly">
        /// \if KO
        /// <para>검색할 어셈블리입니다.</para>
        /// \endif
        /// \if EN
        /// <para>The assembly to inspect.</para>
        /// \endif
        /// </param>
        /// <returns>
        /// \if KO
        /// <para>로드 가능한 타입 시퀀스이며, 조회 실패 시 빈 시퀀스입니다.</para>
        /// \endif
        /// \if EN
        /// <para>The loadable type sequence, or an empty sequence when inspection fails.</para>
        /// \endif
        /// </returns>
        private static IEnumerable<Type> GetLoadableTypes(Assembly assembly)
        {
            try
            {
                return assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                return ex.Types.Where(type => type != null)!;
            }
            catch
            {
                return Array.Empty<Type>();
            }
        }

        /// <summary>
        /// \if KO
        /// <para>이름 규칙에 따라 ViewModel 타입에 대응하는 View 타입을 찾습니다.</para>
        /// \endif
        /// \if EN
        /// <para>Finds the View type corresponding to a ViewModel type by naming convention.</para>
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
        /// <para>대응하는 View 타입이며, 찾지 못하면 <see langword="null"/>입니다.</para>
        /// \endif
        /// \if EN
        /// <para>The matching View type, or <see langword="null"/> when none is found.</para>
        /// \endif
        /// </returns>
        private static Type? FindViewType(Type viewModelType)
        {
            lock (_syncRoot)
            {
                if (_viewTypeCache.TryGetValue(viewModelType, out Type? cachedViewType))
                {
                    return cachedViewType;
                }
            }

            Type[] allTypes = GetAllLoadableTypes();
            string[] candidateNames = ViewNamingConvention.GetViewTypeNameCandidates(viewModelType);

            foreach (string candidateName in candidateNames)
            {
                Type? match = allTypes.FirstOrDefault(t =>
                    t.FullName == candidateName ||
                    t.Name == candidateName);

                if (match != null)
                {
                    lock (_syncRoot)
                    {
                        _viewTypeCache[viewModelType] = match;
                    }

                    return match;
                }
            }

            lock (_syncRoot)
            {
                _viewTypeCache[viewModelType] = null;
            }

            return null;
        }

        /// <summary>
        /// \if KO
        /// <para>구성된 확인자를 사용해 지정한 타입의 인스턴스를 생성합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Creates an instance of the specified type using the configured resolver.</para>
        /// \endif
        /// </summary>
        /// <param name="type">
        /// \if KO
        /// <para>생성할 타입입니다.</para>
        /// \endif
        /// \if EN
        /// <para>The type to create.</para>
        /// \endif
        /// </param>
        /// <returns>
        /// \if KO
        /// <para>확인자가 생성한 인스턴스입니다.</para>
        /// \endif
        /// \if EN
        /// <para>The instance created by the resolver.</para>
        /// \endif
        /// </returns>
        /// <exception cref="InvalidOperationException">
        /// \if KO
        /// <para>확인자가 구성되지 않았거나 타입을 확인하지 못한 경우 발생합니다.</para>
        /// \endif
        /// \if EN
        /// <para>Thrown when no resolver is configured or the resolver cannot resolve the type.</para>
        /// \endif
        /// </exception>
        private static object? CreateInstance(Type type)
        {
            System.Diagnostics.Debug.WriteLine($"[ViewModelLocator] CreateInstance: {type.FullName}");

            IViewModelResolver? resolver;
            lock (_syncRoot)
            {
                resolver = _resolver;
            }

            if (resolver is null)
            {
                throw new InvalidOperationException(
                    $"Cannot resolve ViewModel [{type.FullName}] because no ViewModel resolver is configured. " +
                    "Call ViewModelLocator.RegisterResolver(...) or configure DreamineAppBuilder to use the default DMContainer resolver.");
            }

            var resolved = resolver.Resolve(type);
            if (resolved is not null)
            {
                return resolved;
            }

            throw new InvalidOperationException(
                $"Cannot resolve ViewModel [{type.FullName}]. " +
                "The type was not resolved by the configured resolver. " +
                "Register the ViewModel in the configured container or replace the ViewModelLocator resolver.");
        }

        /// <summary>
        /// \if KO
        /// <para>View 및 ViewModel 타입 검색 캐시를 지웁니다.</para>
        /// \endif
        /// \if EN
        /// <para>Clears the View and ViewModel type lookup caches.</para>
        /// \endif
        /// </summary>
        private static void ClearTypeCache()
        {
            lock (_syncRoot)
            {
                _viewModelTypeCache.Clear();
                _viewTypeCache.Clear();
                _allLoadableTypesCache = null;
            }
        }
    }
}
