using System.Numerics;

namespace Monkeymoto.INumberAlias
{
    public interface IExponentialFunctionsAlias<TSelf, TValue> :
        IExponentialFunctions<TSelf>,
        IFloatingPointConstantsAlias<TSelf, TValue>
        where TSelf : IExponentialFunctionsAlias<TSelf, TValue>
        where TValue : IExponentialFunctions<TValue>
    {
        static TSelf IExponentialFunctions<TSelf>.Exp(TSelf x)
        {
            return TSelf.FromValue(TValue.Exp(TSelf.ToValue(x)));
        }

        static TSelf IExponentialFunctions<TSelf>.Exp10(TSelf x)
        {
            return TSelf.FromValue(TValue.Exp10(TSelf.ToValue(x)));
        }

        static TSelf IExponentialFunctions<TSelf>.Exp2(TSelf x)
        {
            return TSelf.FromValue(TValue.Exp2(TSelf.ToValue(x)));
        }
    }
}
