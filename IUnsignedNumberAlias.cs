using System.Numerics;

namespace Monkeymoto.INumberAlias
{
    public interface IUnsignedNumberAlias<TSelf, TValue> :
        IUnsignedNumber<TSelf>,
        INumberBaseAlias<TSelf, TValue>
        where TSelf : IUnsignedNumberAlias<TSelf, TValue>
        where TValue : IUnsignedNumber<TValue>
    { }
}
