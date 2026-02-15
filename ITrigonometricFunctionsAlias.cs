using System.Numerics;

namespace Monkeymoto.INumberAlias
{
    public interface ITrigonometricFunctionsAlias<TSelf, TValue> :
        ITrigonometricFunctions<TSelf>,
        IFloatingPointConstantsAlias<TSelf, TValue>
        where TSelf : ITrigonometricFunctionsAlias<TSelf, TValue>
        where TValue : ITrigonometricFunctions<TValue>
    {
        static TSelf ITrigonometricFunctions<TSelf>.Acos(TSelf x)
        {
            return TSelf.FromValue(TValue.Acos(TSelf.ToValue(x)));
        }

        static TSelf ITrigonometricFunctions<TSelf>.AcosPi(TSelf x)
        {
            return TSelf.FromValue(TValue.AcosPi(TSelf.ToValue(x)));
        }

        static TSelf ITrigonometricFunctions<TSelf>.Asin(TSelf x)
        {
            return TSelf.FromValue(TValue.Asin(TSelf.ToValue(x)));
        }

        static TSelf ITrigonometricFunctions<TSelf>.AsinPi(TSelf x)
        {
            return TSelf.FromValue(TValue.AsinPi(TSelf.ToValue(x)));
        }

        static TSelf ITrigonometricFunctions<TSelf>.Atan(TSelf x)
        {
            return TSelf.FromValue(TValue.Atan(TSelf.ToValue(x)));
        }

        static TSelf ITrigonometricFunctions<TSelf>.AtanPi(TSelf x)
        {
            return TSelf.FromValue(TValue.AtanPi(TSelf.ToValue(x)));
        }

        static TSelf ITrigonometricFunctions<TSelf>.Cos(TSelf x)
        {
            return TSelf.FromValue(TValue.Cos(TSelf.ToValue(x)));
        }

        static TSelf ITrigonometricFunctions<TSelf>.CosPi(TSelf x)
        {
            return TSelf.FromValue(TValue.CosPi(TSelf.ToValue(x)));
        }

        static TSelf ITrigonometricFunctions<TSelf>.Sin(TSelf x)
        {
            return TSelf.FromValue(TValue.Sin(TSelf.ToValue(x)));
        }

        static (TSelf Sin, TSelf Cos) ITrigonometricFunctions<TSelf>.SinCos(TSelf x)
        {
            var (sin, cos) = TValue.SinCos(TSelf.ToValue(x));
            return (TSelf.FromValue(sin), TSelf.FromValue(cos));
        }

        static (TSelf SinPi, TSelf CosPi) ITrigonometricFunctions<TSelf>.SinCosPi(TSelf x)
        {
            var (sinPi, cosPi) = TValue.SinCosPi(TSelf.ToValue(x));
            return (TSelf.FromValue(sinPi), TSelf.FromValue(cosPi));
        }

        static TSelf ITrigonometricFunctions<TSelf>.SinPi(TSelf x)
        {
            return TSelf.FromValue(TValue.SinPi(TSelf.ToValue(x)));
        }

        static TSelf ITrigonometricFunctions<TSelf>.Tan(TSelf x)
        {
            return TSelf.FromValue(TValue.Tan(TSelf.ToValue(x)));
        }

        static TSelf ITrigonometricFunctions<TSelf>.TanPi(TSelf x)
        {
            return TSelf.FromValue(TValue.TanPi(TSelf.ToValue(x)));
        }
    }
}
