using System.Diagnostics.CodeAnalysis;
using System.Runtime.ExceptionServices;

namespace Trarizon.Library.Functional;

internal static class Polyfills
{
#if NETSTANDARD2_0

    extension<T>(Task<T> task)
    {
        public bool IsCompletedSuccessfully => task.Status == TaskStatus.RanToCompletion;
    }

    extension(ExceptionDispatchInfo)
    {
#pragma warning disable CS8763 // A method marked [DoesNotReturn] should not return.
        [DoesNotReturn]
        public static void Throw(Exception exception) => ExceptionDispatchInfo.Capture(exception).Throw();
#pragma warning restore CS8763 // A method marked [DoesNotReturn] should not return.
    }

#endif

#if EXT_VALUE_TASK && NETSTANDARD2_1

    extension(ValueTask)
    {
        public static ValueTask CompletedTask => default;
        public static ValueTask<T> FromResult<T>(T value) => new(value);
    }

#endif
}
