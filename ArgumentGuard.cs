using System;

namespace Dreamine.MVVM.Locators
{
    internal static class ArgumentGuard
    {
        internal static void NotNull(object? value, string parameterName)
        {
#if NETSTANDARD2_1
            if (value is null)
            {
                throw new ArgumentNullException(parameterName);
            }
#else
            ArgumentNullException.ThrowIfNull(value, parameterName);
#endif
        }
    }
}
