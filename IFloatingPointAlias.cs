using System;
using System.Numerics;

namespace Monkeymoto.INumberAlias
{
    public interface IFloatingPointAlias<TSelf, TValue> :
        IFloatingPoint<TSelf>,
        IFloatingPointConstantsAlias<TSelf, TValue>,
        INumberAlias<TSelf, TValue>,
        ISignedNumberAlias<TSelf, TValue>
        where TSelf : IFloatingPointAlias<TSelf, TValue>
        where TValue : IFloatingPoint<TValue>
    {
        static TSelf IFloatingPoint<TSelf>.Round(TSelf x, int digits, MidpointRounding mode)
        {
            return TSelf.FromValue(TValue.Round(TSelf.ToValue(x), digits, mode));
        }

        int IFloatingPoint<TSelf>.GetExponentByteCount()
        {
            return TSelf.ToValue((TSelf)this).GetExponentByteCount();
        }

        int IFloatingPoint<TSelf>.GetExponentShortestBitLength()
        {
            return TSelf.ToValue((TSelf)this).GetExponentShortestBitLength();
        }

        int IFloatingPoint<TSelf>.GetSignificandBitLength()
        {
            return TSelf.ToValue((TSelf)this).GetSignificandBitLength();
        }

        int IFloatingPoint<TSelf>.GetSignificandByteCount()
        {
            return TSelf.ToValue((TSelf)this).GetSignificandByteCount();
        }

        bool IFloatingPoint<TSelf>.TryWriteExponentBigEndian(Span<byte> destination, out int bytesWritten)
        {
            return TSelf.ToValue((TSelf)this).TryWriteExponentBigEndian(destination, out bytesWritten);
        }

        bool IFloatingPoint<TSelf>.TryWriteExponentLittleEndian(Span<byte> destination, out int bytesWritten)
        {
            return TSelf.ToValue((TSelf)this).TryWriteExponentLittleEndian(destination, out bytesWritten);
        }

        bool IFloatingPoint<TSelf>.TryWriteSignificandBigEndian(Span<byte> destination, out int bytesWritten)
        {
            return TSelf.ToValue((TSelf)this).TryWriteSignificandBigEndian(destination, out bytesWritten);
        }

        bool IFloatingPoint<TSelf>.TryWriteSignificandLittleEndian(Span<byte> destination, out int bytesWritten)
        {
            return TSelf.ToValue((TSelf)this).TryWriteSignificandLittleEndian(destination, out bytesWritten);
        }
    }
}
