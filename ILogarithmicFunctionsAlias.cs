using System.Numerics;

namespace Monkeymoto.INumberAlias
{
    public interface ILogarithmicFunctionsAlias<TSelf, TValue> :
        ILogarithmicFunctions<TSelf>,
        IFloatingPointConstantsAlias<TSelf, TValue>
        where TSelf : ILogarithmicFunctionsAlias<TSelf, TValue>
        where TValue : ILogarithmicFunctions<TValue>
    {
        static TSelf ILogarithmicFunctions<TSelf>.Log(TSelf x)
        {
            return TSelf.FromValue(TValue.Log(TSelf.ToValue(x)));
        }

        static TSelf ILogarithmicFunctions<TSelf>.Log(TSelf x, TSelf newBase)
        {
            return TSelf.FromValue(TValue.Log(TSelf.ToValue(x), TSelf.ToValue(newBase)));
        }

        static TSelf ILogarithmicFunctions<TSelf>.Log10(TSelf x)
        {
            return TSelf.FromValue(TValue.Log10(TSelf.ToValue(x)));
        }

        static TSelf ILogarithmicFunctions<TSelf>.Log2(TSelf x)
        {
            return TSelf.FromValue(TValue.Log2(TSelf.ToValue(x)));
        }
    }
}
