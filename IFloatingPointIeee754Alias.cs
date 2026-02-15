using System.Numerics;

namespace Monkeymoto.INumberAlias
{
    public interface IFloatingPointIeee754Alias<TSelf, TValue> :
        IFloatingPointIeee754<TSelf>,
        IExponentialFunctionsAlias<TSelf, TValue>,
        IFloatingPointAlias<TSelf, TValue>,
        IHyperbolicFunctionsAlias<TSelf, TValue>,
        ILogarithmicFunctionsAlias<TSelf, TValue>,
        IPowerFunctionsAlias<TSelf, TValue>,
        IRootFunctionsAlias<TSelf, TValue>,
        ITrigonometricFunctionsAlias<TSelf, TValue>
        where TSelf : IFloatingPointIeee754Alias<TSelf, TValue>
        where TValue : IFloatingPointIeee754<TValue>
    {
        static TSelf IFloatingPointIeee754<TSelf>.Epsilon => TSelf.FromValue(TValue.Epsilon);
        static TSelf IFloatingPointIeee754<TSelf>.NaN => TSelf.FromValue(TValue.NaN);
        static TSelf IFloatingPointIeee754<TSelf>.NegativeInfinity => TSelf.FromValue(TValue.NegativeInfinity);
        static TSelf IFloatingPointIeee754<TSelf>.NegativeZero => TSelf.FromValue(TValue.NegativeZero);
        static TSelf IFloatingPointIeee754<TSelf>.PositiveInfinity => TSelf.FromValue(TValue.PositiveInfinity);

        static TSelf IFloatingPointIeee754<TSelf>.Atan2(TSelf y, TSelf x)
        {
            return TSelf.FromValue(TValue.Atan2(TSelf.ToValue(y), TSelf.ToValue(x)));
        }

        static TSelf IFloatingPointIeee754<TSelf>.Atan2Pi(TSelf y, TSelf x)
        {
            return TSelf.FromValue(TValue.Atan2Pi(TSelf.ToValue(y), TSelf.ToValue(x)));
        }

        static TSelf IFloatingPointIeee754<TSelf>.BitDecrement(TSelf x)
        {
            return TSelf.FromValue(TValue.BitDecrement(TSelf.ToValue(x)));
        }

        static TSelf IFloatingPointIeee754<TSelf>.BitIncrement(TSelf x)
        {
            return TSelf.FromValue(TValue.BitIncrement(TSelf.ToValue(x)));
        }

        static TSelf IFloatingPointIeee754<TSelf>.FusedMultiplyAdd(TSelf left, TSelf right, TSelf addend)
        {
            return TSelf.FromValue(TValue.FusedMultiplyAdd(TSelf.ToValue(left), TSelf.ToValue(right), TSelf.ToValue(addend)));
        }

        static TSelf IFloatingPointIeee754<TSelf>.Ieee754Remainder(TSelf left, TSelf right)
        {
            return TSelf.FromValue(TValue.Ieee754Remainder(TSelf.ToValue(left), TSelf.ToValue(right)));
        }

        static int IFloatingPointIeee754<TSelf>.ILogB(TSelf x)
        {
            return TValue.ILogB(TSelf.ToValue(x));
        }

        static TSelf IFloatingPointIeee754<TSelf>.ScaleB(TSelf x, int n)
        {
            return TSelf.FromValue(TValue.ScaleB(TSelf.ToValue(x), n));
        }
    }
}
