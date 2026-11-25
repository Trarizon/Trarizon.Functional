namespace Trarizon.Library.Functional;

public static partial class PropagationExtensions
{
    extension<T>(Optional<T> self) where T : IDisposable
    {
        public void Dispose()
        {
            if (self.HasValue)
                self.Value.Dispose();
        }
    }

#if EXT_ASYNC_DISPOSABLE

    extension<T>(Optional<T> self) where T : IAsyncDisposable
    {
        public ValueTask DisposeAsync()
        {
            if (self.HasValue)
                return self.Value.DisposeAsync();
            return ValueTask.CompletedTask;
        }
    }

#endif
}
