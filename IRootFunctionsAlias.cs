using System.Numerics;

namespace Monkeymoto.INumberAlias
{
    public interface IRootFunctionsAlias<TSelf, TValue> :
        IRootFunctions<TSelf>,
        IFloatingPointConstantsAlias<TSelf, TValue>
        where TSelf : IRootFunctionsAlias<TSelf, TValue>
        where TValue : IRootFunctions<TValue>
    {
        static TSelf IRootFunctions<TSelf>.Cbrt(TSelf x)
        {
            return TSelf.FromValue(TValue.Cbrt(TSelf.ToValue(x)));
        }

        static TSelf IRootFunctions<TSelf>.Hypot(TSelf x, TSelf y)
        {
            return TSelf.FromValue(TValue.Hypot(TSelf.ToValue(x), TSelf.ToValue(y)));
        }

        static TSelf IRootFunctions<TSelf>.RootN(TSelf x, int n)
        {
            return TSelf.FromValue(TValue.RootN(TSelf.ToValue(x), n));
        }

        static TSelf IRootFunctions<TSelf>.Sqrt(TSelf x)
        {
            return TSelf.FromValue(TValue.Sqrt(TSelf.ToValue(x)));
        }
    }
}
