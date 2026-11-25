using System.Numerics;

namespace Trarizon.Library.Functional;

partial class PropagationExtensions
{
#if NET7_0_OR_GREATER

    extension<T>(Optional<T>) where T : IAdditionOperators<T, T, T>
    {
        public static Optional<T> operator +(Optional<T> a, Optional<T> b)
            => a.HasValue && b.HasValue ? a.Value + b.Value : Optional.None;
    }

    extension<T>(Optional<T>) where T : ISubtractionOperators<T, T, T>
    {
        public static Optional<T> operator -(Optional<T> a, Optional<T> b)
            => a.HasValue && b.HasValue ? a.Value - b.Value : Optional.None;
    }

    extension<T>(Optional<T>) where T : IMultiplyOperators<T, T, T>
    {
        public static Optional<T> operator *(Optional<T> a, Optional<T> b)
            => a.HasValue && b.HasValue ? a.Value * b.Value : Optional.None;
    }

    extension<T>(Optional<T>) where T : IDivisionOperators<T, T, T>
    {
        public static Optional<T> operator /(Optional<T> a, Optional<T> b)
            => a.HasValue && b.HasValue ? a.Value / b.Value : Optional.None;
    }

    extension<T>(Optional<T>) where T : IModulusOperators<T, T, T>
    {
        public static Optional<T> operator %(Optional<T> a, Optional<T> b)
            => a.HasValue && b.HasValue ? a.Value % b.Value : Optional.None;
    }

    extension<T>(Optional<T>) where T : IComparisonOperators<T, T, bool>
    {
        public static bool operator >(Optional<T> a, Optional<T> b)
            => a.HasValue && b.HasValue && a.Value > b.Value;

        public static bool operator <(Optional<T> a, Optional<T> b)
            => a.HasValue && b.HasValue && a.Value < b.Value;

        public static bool operator >=(Optional<T> a, Optional<T> b)
            => a.HasValue && b.HasValue && a.Value >= b.Value;

        public static bool operator <=(Optional<T> a, Optional<T> b)
            => a.HasValue && b.HasValue && a.Value <= b.Value;
    }

    extension<T>(Optional<T>) where T : IBitwiseOperators<T, T, T>
    {
        public static Optional<T> operator &(Optional<T> a, Optional<T> b)
            => a.HasValue && b.HasValue ? a.Value & b.Value : Optional.None;

        public static Optional<T> operator |(Optional<T> a, Optional<T> b)
            => a.HasValue && b.HasValue ? a.Value | b.Value : Optional.None;

        public static Optional<T> operator ^(Optional<T> a, Optional<T> b)
            => a.HasValue && b.HasValue ? a.Value ^ b.Value : Optional.None;

        public static Optional<T> operator ~(Optional<T> a)
            => a.HasValue ? ~a.Value : Optional.None;
    }
    
#endif
}
