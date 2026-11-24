namespace Trarizon.Library.Functional;

public interface IResult<out T, out TError>
#if NET9_0_OR_GREATER
    where T : allows ref struct
    where TError : allows ref struct
#endif
{
    bool IsSuccess { get; }
    T Value { get; }
    bool IsFailure { get; }
    TError Error { get; }
}


#if NET7_0_OR_GREATER

internal interface IResultFactory<TResult, in T, in TError>
#if NET9_0_OR_GREATER
    where TResult : allows ref struct
    where T : allows ref struct
    where TError : allows ref struct
#endif
{
    static abstract TResult Success(T value);
    static abstract TResult Failure(TError error);
}

internal interface IResult<T, TError, TSelf> : IResult<T, TError>, IResultFactory<TSelf, T, TError>
#if NET9_0_OR_GREATER
    where T : allows ref struct
    where TError : allows ref struct
    where TSelf : allows ref struct
#endif
{ }

#else

internal interface IResultFactory<TResult, in T, in TError>
{
    TResult Success(T value);
    TResult Failure(TError error);
}

internal interface IResult<T, TError, TSelf> : IResult<T, TError>, IResultFactory<TSelf, T, TError>
    where TSelf : struct, IResult<T, TError, TSelf>
{ }

#endif
