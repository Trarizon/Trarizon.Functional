namespace Trarizon.Library.Functional;

public interface IOptional<out T>
#if NET9_0_OR_GREATER
    where T : allows ref struct
#endif
{
    bool HasValue { get; }
    T Value { get; }
}

#if NET7_0_OR_GREATER

internal interface IOptionalFactory<TSelf, in T>
#if NET9_0_OR_GREATER
    where TSelf : allows ref struct
    where T : allows ref struct
#endif
{
    static abstract TSelf Some(T value);
    static abstract TSelf None();
}

internal interface IOptional<T, TSelf> : IOptional<T>, IOptionalFactory<TSelf, T>
#if NET9_0_OR_GREATER   
    where T : allows ref struct
    where TSelf : allows ref struct
#endif
{ }

#else

internal interface IOptionalFactory<TOptional, in T>
{
    TOptional Some(T value);
    TOptional None();
}

internal interface IOptional<T, TSelf> : IOptional<T>, IOptionalFactory<TSelf, T>
    where TSelf : struct, IOptional<T, TSelf>
{ }

#endif
