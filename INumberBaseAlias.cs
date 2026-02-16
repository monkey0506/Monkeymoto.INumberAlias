using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Monkeymoto.INumberAlias
{
    public interface INumberBaseAlias<TSelf, TValue> : INumberBase<TSelf>
        where TSelf : INumberBaseAlias<TSelf, TValue>
        where TValue : INumberBase<TValue>
    {
        protected internal static abstract TSelf FromValue(TValue value);
        protected static abstract TValue ToValue(TSelf value);

        static TSelf INumberBase<TSelf>.One => TSelf.FromValue(TValue.One);
        static int INumberBase<TSelf>.Radix => TValue.Radix;
        static TSelf INumberBase<TSelf>.Zero => TSelf.FromValue(TValue.Zero);
        static TSelf IAdditiveIdentity<TSelf, TSelf>.AdditiveIdentity => TSelf.FromValue(TValue.AdditiveIdentity);
        static TSelf IMultiplicativeIdentity<TSelf, TSelf>.MultiplicativeIdentity => TSelf.FromValue(TValue.MultiplicativeIdentity);

        static TSelf INumberBase<TSelf>.Abs(TSelf value)
        {
            return TSelf.FromValue(TValue.Abs(TSelf.ToValue(value)));
        }

        static bool INumberBase<TSelf>.IsCanonical(TSelf value)
        {
            return TValue.IsCanonical(TSelf.ToValue(value));
        }

        static bool INumberBase<TSelf>.IsComplexNumber(TSelf value)
        {
            return TValue.IsComplexNumber(TSelf.ToValue(value));
        }

        static bool INumberBase<TSelf>.IsEvenInteger(TSelf value)
        {
            return TValue.IsEvenInteger(TSelf.ToValue(value));
        }

        static bool INumberBase<TSelf>.IsFinite(TSelf value)
        {
            return TValue.IsFinite(TSelf.ToValue(value));
        }

        static bool INumberBase<TSelf>.IsImaginaryNumber(TSelf value)
        {
            return TValue.IsImaginaryNumber(TSelf.ToValue(value));
        }

        static bool INumberBase<TSelf>.IsInfinity(TSelf value)
        {
            return TValue.IsInfinity(TSelf.ToValue(value));
        }

        static bool INumberBase<TSelf>.IsInteger(TSelf value)
        {
            return TValue.IsInteger(TSelf.ToValue(value));
        }

        static bool INumberBase<TSelf>.IsNaN(TSelf value)
        {
            return TValue.IsNaN(TSelf.ToValue(value));
        }

        static bool INumberBase<TSelf>.IsNegative(TSelf value)
        {
            return TValue.IsNegative(TSelf.ToValue(value));
        }

        static bool INumberBase<TSelf>.IsNegativeInfinity(TSelf value)
        {
            return TValue.IsNegativeInfinity(TSelf.ToValue(value));
        }

        static bool INumberBase<TSelf>.IsNormal(TSelf value)
        {
            return TValue.IsNormal(TSelf.ToValue(value));
        }

        static bool INumberBase<TSelf>.IsOddInteger(TSelf value)
        {
            return TValue.IsOddInteger(TSelf.ToValue(value));
        }

        static bool INumberBase<TSelf>.IsPositive(TSelf value)
        {
            return TValue.IsPositive(TSelf.ToValue(value));
        }

        static bool INumberBase<TSelf>.IsPositiveInfinity(TSelf value)
        {
            return TValue.IsPositiveInfinity(TSelf.ToValue(value));
        }

        static bool INumberBase<TSelf>.IsRealNumber(TSelf value)
        {
            return TValue.IsRealNumber(TSelf.ToValue(value));
        }

        static bool INumberBase<TSelf>.IsSubnormal(TSelf value)
        {
            return TValue.IsSubnormal(TSelf.ToValue(value));
        }

        static bool INumberBase<TSelf>.IsZero(TSelf value)
        {
            return TValue.IsZero(TSelf.ToValue(value));
        }

        static TSelf INumberBase<TSelf>.MaxMagnitude(TSelf x, TSelf y)
        {
            return TSelf.FromValue(TValue.MaxMagnitude(TSelf.ToValue(x), TSelf.ToValue(y)));
        }

        static TSelf INumberBase<TSelf>.MaxMagnitudeNumber(TSelf x, TSelf y)
        {
            return TSelf.FromValue(TValue.MaxMagnitudeNumber(TSelf.ToValue(x), TSelf.ToValue(y)));
        }

        static TSelf INumberBase<TSelf>.MinMagnitude(TSelf x, TSelf y)
        {
            return TSelf.FromValue(TValue.MinMagnitude(TSelf.ToValue(x), TSelf.ToValue(y)));
        }

        static TSelf INumberBase<TSelf>.MinMagnitudeNumber(TSelf x, TSelf y)
        {
            return TSelf.FromValue(TValue.MinMagnitudeNumber(TSelf.ToValue(x), TSelf.ToValue(y)));
        }

        static TSelf INumberBase<TSelf>.Parse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider)
        {
            return TSelf.FromValue(TValue.Parse(s, style, provider));
        }

        static TSelf INumberBase<TSelf>.Parse(string s, NumberStyles style, IFormatProvider? provider)
        {
            return TSelf.FromValue(TValue.Parse(s, style, provider));
        }

        static TSelf ISpanParsable<TSelf>.Parse(ReadOnlySpan<char> s, IFormatProvider? provider)
        {
            return TSelf.FromValue(TValue.Parse(s, provider));
        }

        static TSelf IParsable<TSelf>.Parse(string s, IFormatProvider? provider)
        {
            return TSelf.FromValue(TValue.Parse(s, provider));
        }

        static bool INumberBase<TSelf>.TryConvertFromChecked<TOther>(TOther value, out TSelf result)
        {
            if (TValue.TryConvertFromChecked(value, out var valueResult))
            {
                result = TSelf.FromValue(valueResult);
                return true;
            }
            Unsafe.SkipInit(out result);
            return false;
        }

        static bool INumberBase<TSelf>.TryConvertFromSaturating<TOther>(TOther value, out TSelf result)
        {
            if (TValue.TryConvertFromSaturating(value, out var valueResult))
            {
                result = TSelf.FromValue(valueResult);
                return true;
            }
            Unsafe.SkipInit(out result);
            return false;
        }

        static bool INumberBase<TSelf>.TryConvertFromTruncating<TOther>(TOther value, out TSelf result)
        {
            if (TValue.TryConvertFromTruncating(value, out var valueResult))
            {
                result = TSelf.FromValue(valueResult);
                return true;
            }
            Unsafe.SkipInit(out result);
            return false;
        }

        static bool INumberBase<TSelf>.TryConvertToChecked<TOther>(TSelf value, [MaybeNullWhen(false)] out TOther result)
        {
            return TValue.TryConvertToChecked(TSelf.ToValue(value), out result);
        }

        static bool INumberBase<TSelf>.TryConvertToSaturating<TOther>(TSelf value, [MaybeNullWhen(false)] out TOther result)
        {
            return TValue.TryConvertToSaturating(TSelf.ToValue(value), out result);
        }

        static bool INumberBase<TSelf>.TryConvertToTruncating<TOther>(TSelf value, [MaybeNullWhen(false)] out TOther result)
        {
            return TValue.TryConvertToTruncating(TSelf.ToValue(value), out result);
        }

        static bool INumberBase<TSelf>.TryParse
        (
            ReadOnlySpan<char> s,
            NumberStyles style,
            IFormatProvider? provider,
            out TSelf result
        )
        {
            if (TValue.TryParse(s, style, provider, out var valueResult))
            {
                result = TSelf.FromValue(valueResult);
                return true;
            }
            Unsafe.SkipInit(out result);
            return false;
        }

        static bool INumberBase<TSelf>.TryParse(string? s, NumberStyles style, IFormatProvider? provider, out TSelf result)
        {
            if (TValue.TryParse(s, style, provider, out var valueResult))
            {
                result = TSelf.FromValue(valueResult);
                return true;
            }
            Unsafe.SkipInit(out result);
            return false;
        }

        static bool ISpanParsable<TSelf>.TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out TSelf result)
        {
            if (TValue.TryParse(s, provider, out var valueResult))
            {
                result = TSelf.FromValue(valueResult);
                return true;
            }
            Unsafe.SkipInit(out result);
            return false;
        }

        static bool IParsable<TSelf>.TryParse(string? s, IFormatProvider? provider, out TSelf result)
        {
            if (TValue.TryParse(s, provider, out var valueResult))
            {
                result = TSelf.FromValue(valueResult);
                return true;
            }
            Unsafe.SkipInit(out result);
            return false;
        }

        bool IEquatable<TSelf>.Equals(TSelf? other)
        {
            return TSelf.ToValue((TSelf)this).Equals(other is not null ? TSelf.ToValue(other) : default);
        }

        string IFormattable.ToString(string? format, IFormatProvider? formatProvider)
        {
            return TSelf.ToValue((TSelf)this).ToString(format, formatProvider);
        }

        bool ISpanFormattable.TryFormat
        (
            Span<char> destination,
            out int charsWritten,
            ReadOnlySpan<char> format,
            IFormatProvider? provider
        )
        {
            return TSelf.ToValue((TSelf)this).TryFormat(destination, out charsWritten, format, provider);
        }

        static TSelf IUnaryPlusOperators<TSelf, TSelf>.operator +(TSelf value)
        {
            return TSelf.FromValue(+TSelf.ToValue(value));
        }

        static TSelf IAdditionOperators<TSelf, TSelf, TSelf>.operator +(TSelf left, TSelf right)
        {
            return TSelf.FromValue(TSelf.ToValue(left) + TSelf.ToValue(right));
        }

        static TSelf IUnaryNegationOperators<TSelf, TSelf>.operator -(TSelf value)
        {
            return TSelf.FromValue(-TSelf.ToValue(value));
        }

        static TSelf ISubtractionOperators<TSelf, TSelf, TSelf>.operator -(TSelf left, TSelf right)
        {
            return TSelf.FromValue(TSelf.ToValue(left) - TSelf.ToValue(right));
        }

        static TSelf IIncrementOperators<TSelf>.operator ++(TSelf value)
        {
            return TSelf.FromValue(TSelf.ToValue(value) + TValue.One);
        }

        static TSelf IDecrementOperators<TSelf>.operator --(TSelf value)
        {
            return TSelf.FromValue(TSelf.ToValue(value) - TValue.One);
        }

        static TSelf IMultiplyOperators<TSelf, TSelf, TSelf>.operator *(TSelf left, TSelf right)
        {
            return TSelf.FromValue(TSelf.ToValue(left) * TSelf.ToValue(right));
        }

        static TSelf IDivisionOperators<TSelf, TSelf, TSelf>.operator /(TSelf left, TSelf right)
        {
            return TSelf.FromValue(TSelf.ToValue(left) / TSelf.ToValue(right));
        }

        static bool IEqualityOperators<TSelf, TSelf, bool>.operator ==(TSelf? left, TSelf? right)
        {
            // don't assume implementation of TValue.operator ==
            return left is not null ?
                right is not null && (TSelf.ToValue(left) == TSelf.ToValue(right)) :
                right is null;
        }

        static bool IEqualityOperators<TSelf, TSelf, bool>.operator !=(TSelf? left, TSelf? right)
        {
            // don't assume implementation of TValue.operator !=
            return left is not null ?
                right is null || (TSelf.ToValue(left) != TSelf.ToValue(right)) :
                right is not null;
        }
    }
}
