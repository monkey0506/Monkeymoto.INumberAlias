using System.Numerics;

namespace Monkeymoto.INumberAlias
{
    public interface IPowerFunctionsAlias<TSelf, TValue> :
        IPowerFunctions<TSelf>,
        INumberBaseAlias<TSelf, TValue>
        where TSelf : IPowerFunctionsAlias<TSelf, TValue>
        where TValue : IPowerFunctions<TValue>
    {
        static TSelf IPowerFunctions<TSelf>.Pow(TSelf x, TSelf y)
        {
            return TSelf.FromValue(TValue.Pow(TSelf.ToValue(x), TSelf.ToValue(y)));
        }
    }
}
