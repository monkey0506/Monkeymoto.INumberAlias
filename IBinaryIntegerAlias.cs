using System;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Monkeymoto.INumberAlias
{
    public interface IBinaryIntegerAlias<TSelf, TValue> :
        IBinaryInteger<TSelf>,
        IBinaryNumberAlias<TSelf, TValue>
        where TSelf : IBinaryIntegerAlias<TSelf, TValue>
        where TValue : IBinaryInteger<TValue>
    {
        static TSelf IBinaryInteger<TSelf>.PopCount(TSelf value)
        {
            return TSelf.FromValue(TValue.PopCount(TSelf.ToValue(value)));
        }

        static TSelf IBinaryInteger<TSelf>.TrailingZeroCount(TSelf value)
        {
            return TSelf.FromValue(TValue.TrailingZeroCount(TSelf.ToValue(value)));
        }

        static bool IBinaryInteger<TSelf>.TryReadBigEndian(ReadOnlySpan<byte> source, bool isUnsigned, out TSelf value)
        {
            if (TValue.TryReadBigEndian(source, isUnsigned, out var valueResult))
            {
                value = TSelf.FromValue(valueResult);
                return true;
            }
            Unsafe.SkipInit(out value);
            return false;
        }

        static bool IBinaryInteger<TSelf>.TryReadLittleEndian(ReadOnlySpan<byte> source, bool isUnsigned, out TSelf value)
        {
            if (TValue.TryReadLittleEndian(source, isUnsigned, out var valueResult))
            {
                value = TSelf.FromValue(valueResult);
                return true;
            }
            Unsafe.SkipInit(out value);
            return false;
        }

        int IBinaryInteger<TSelf>.GetByteCount()
        {
            return TSelf.ToValue((TSelf)this).GetByteCount();
        }

        int IBinaryInteger<TSelf>.GetShortestBitLength()
        {
            return TSelf.ToValue((TSelf)this).GetShortestBitLength();
        }

        bool IBinaryInteger<TSelf>.TryWriteBigEndian(Span<byte> destination, out int bytesWritten)
        {
            return TSelf.ToValue((TSelf)this).TryWriteBigEndian(destination, out bytesWritten);
        }

        bool IBinaryInteger<TSelf>.TryWriteLittleEndian(Span<byte> destination, out int bytesWritten)
        {
            return TSelf.ToValue((TSelf)this).TryWriteLittleEndian(destination, out bytesWritten);
        }

        static TSelf IShiftOperators<TSelf, int, TSelf>.operator <<(TSelf value, int shiftAmount)
        {
            return TSelf.FromValue(TSelf.ToValue(value) << shiftAmount);
        }

        static TSelf IShiftOperators<TSelf, int, TSelf>.operator >>(TSelf value, int shiftAmount)
        {
            return TSelf.FromValue(TSelf.ToValue(value) >> shiftAmount);
        }

        static TSelf IShiftOperators<TSelf, int, TSelf>.operator >>>(TSelf value, int shiftAmount)
        {
            return TSelf.FromValue(TSelf.ToValue(value) >>> shiftAmount);
        }
    }
}
