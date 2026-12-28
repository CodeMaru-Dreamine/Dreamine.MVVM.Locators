using System;
using System.Collections.Generic;
using System.Linq;
using Dreamine.MVVM.Interfaces.Locators;
using System.Reflection;

namespace Dreamine.MVVM.Locators
{
    /// <summary>
    /// View 와 ViewModel 간의 타입 매핑 및 인스턴스 생성을 지원합니다.
    /// 플랫폼 종속 타입에 의존하지 않으며, 이름 및 네임스페이스 규칙 기반으로 동작합니다.
    /// </summary>
    public static class ViewModelLocator
    {
        private static readonly object _syncRoot = new object();
        private static readonly Dictionary<Type, Type> _map = new Dictionary<Type, Type>(32);
        private static readonly Dictionary<Type, Type?> _viewModelTypeCache = new Dictionary<Type, Type?>(32);
        private static readonly Dictionary<Type, Type?> _viewTypeCache = new Dictionary<Type, Type?>(32);
        private static IViewModelResolver? _resolver;
        private static Type[]? _allLoadableTypesCache;

        static ViewModelLocator()
        {
            AppDomain.CurrentDomain.AssemblyLoad += (sender, args) => ClearTypeCache();
        }

        /// <summary>
        /// View 와 ViewModel 타입 매핑을 수동 등록합니다.
        /// </summary>
        /// <param name="viewType">View 타입입니다.</param>
        /// <param name="viewModelType">ViewModel 타입입니다.</param>
        public static void Register(Type viewType, Type viewModelType)
        {
            if (viewType is null) throw new ArgumentNullException(nameof(viewType));
            if (viewModelType is null) throw new ArgumentNullException(nameof(viewModelType));

            lock (_syncRoot)
            {
                _map[viewType] = viewModelType;
                _viewModelTypeCache[viewType] = viewModelType;
            }
        }

        /// <summary>
        /// 외부 ViewModel Resolver 를 등록합니다.
        /// </summary>
        /// <param name="resolver">Resolver 구현체입니다.</param>
        public static void RegisterResolver(IViewModelResolver resolver)
        {
            if (resolver is null) throw new ArgumentNullException(nameof(resolver));

            lock (_syncRoot)
            {
                _resolver = resolver;
            }
        }

        /// <summary>
        /// Removes the configured ViewModel resolver.
        /// </summary>
        public static void ClearResolver()
        {
            lock (_syncRoot)
            {
                _resolver = null;
            }
        }

        /// <summary>
        /// Clears registered mappings and type lookup caches, but keeps the configured resolver.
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
        /// Clears all locator state, including registered mappings, cached type lookups, and the configured resolver.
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
        /// View 타입에 대응하는 ViewModel 인스턴스를 반환합니다.
        /// </summary>
        /// <param name="viewType">View 타입입니다.</param>
        /// <returns>생성된 ViewModel 인스턴스입니다. 찾지 못한 경우 null 입니다.</returns>
        public static object? Resolve(Type viewType)
        {
            if (viewType is null) throw new ArgumentNullException(nameof(viewType));

            Type? mappedType;
            lock (_syncRoot)
            {
                _map.TryGetValue(viewType, out mappedType);
            }

            if (!(mappedType is null))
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
        /// ViewModel 타입에 대응하는 View 인스턴스를 생성합니다.
        /// </summary>
        /// <param name="viewModelType">ViewModel 타입입니다.</param>
        /// <returns>생성된 View 인스턴스입니다. 찾지 못한 경우 null 입니다.</returns>
        public static object? ResolveView(Type viewModelType)
        {
            if (viewModelType is null) throw new ArgumentNullException(nameof(viewModelType));

            Type? viewType = FindViewType(viewModelType);
            return viewType != null
                ? Activator.CreateInstance(viewType)
                : null;
        }

        /// <summary>
        /// 지정된 어셈블리에서 View 와 ViewModel 매핑을 자동 등록합니다.
        /// </summary>
        /// <param name="assembly">검색 대상 어셈블리입니다.</param>
        public static void RegisterAll(Assembly assembly)
        {
            if (assembly is null) throw new ArgumentNullException(nameof(assembly));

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
        /// View 타입에 대응하는 ViewModel 타입을 찾습니다.
        /// </summary>
        /// <param name="viewType">View 타입입니다.</param>
        /// <param name="cachedTypes">미리 확보한 타입 목록입니다.</param>
        /// <returns>대응되는 ViewModel 타입이며, 찾지 못한 경우 null 입니다.</returns>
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
        /// 현재 AppDomain에 로드된 모든 Assembly에서 로드 가능한 타입을 가져옵니다.
        /// </summary>
        /// <returns>로드 가능한 타입 목록입니다.</returns>
        private static Type[] GetAllLoadableTypes()
        {
            lock (_syncRoot)
            {
                if (!(_allLoadableTypesCache is null))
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
        /// 지정한 Assembly에서 로드 가능한 타입만 가져옵니다.
        /// </summary>
        /// <param name="assembly">검색 대상 Assembly입니다.</param>
        /// <returns>로드 가능한 타입 목록입니다.</returns>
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
        /// ViewModel 타입에 대응하는 View 타입을 찾습니다.
        /// </summary>
        /// <param name="viewModelType">ViewModel 타입입니다.</param>
        /// <returns>대응되는 View 타입이며, 찾지 못한 경우 null 입니다.</returns>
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
        /// 지정한 타입의 인스턴스를 생성합니다.
        /// </summary>
        /// <param name="type">생성 대상 타입입니다.</param>
        /// <returns>생성된 인스턴스입니다.</returns>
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
            if (!(resolved is null))
            {
                return resolved;
            }

            throw new InvalidOperationException(
                $"Cannot resolve ViewModel [{type.FullName}]. " +
                "The type was not resolved by the configured resolver. " +
                "Register the ViewModel in the configured container or replace the ViewModelLocator resolver.");
        }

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
