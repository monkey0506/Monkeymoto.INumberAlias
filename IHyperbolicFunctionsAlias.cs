using System.Numerics;

namespace Monkeymoto.INumberAlias
{
    public interface IHyperbolicFunctionsAlias<TSelf, TValue> :
        IHyperbolicFunctions<TSelf>,
        IFloatingPointConstantsAlias<TSelf, TValue>
        where TSelf : IHyperbolicFunctionsAlias<TSelf, TValue>
        where TValue : IHyperbolicFunctions<TValue>
    {
        static TSelf IHyperbolicFunctions<TSelf>.Acosh(TSelf x)
        {
            return TSelf.FromValue(TValue.Acosh(TSelf.ToValue(x)));
        }

        static TSelf IHyperbolicFunctions<TSelf>.Asinh(TSelf x)
        {
            return TSelf.FromValue(TValue.Asinh(TSelf.ToValue(x)));
        }

        static TSelf IHyperbolicFunctions<TSelf>.Atanh(TSelf x)
        {
            return TSelf.FromValue(TValue.Atanh(TSelf.ToValue(x)));
        }

        static TSelf IHyperbolicFunctions<TSelf>.Cosh(TSelf x)
        {
            return TSelf.FromValue(TValue.Cosh(TSelf.ToValue(x)));
        }

        static TSelf IHyperbolicFunctions<TSelf>.Sinh(TSelf x)
        {
            return TSelf.FromValue(TValue.Sinh(TSelf.ToValue(x)));
        }

        static TSelf IHyperbolicFunctions<TSelf>.Tanh(TSelf x)
        {
            return TSelf.FromValue(TValue.Tanh(TSelf.ToValue(x)));
        }
    }
}
