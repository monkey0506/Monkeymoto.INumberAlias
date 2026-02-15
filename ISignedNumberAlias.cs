using System.Numerics;

namespace Monkeymoto.INumberAlias
{
    public interface ISignedNumberAlias<TSelf, TValue> :
        ISignedNumber<TSelf>,
        INumberBaseAlias<TSelf, TValue>
        where TSelf : ISignedNumberAlias<TSelf, TValue>
        where TValue : ISignedNumber<TValue>
    {
        static TSelf ISignedNumber<TSelf>.NegativeOne => TSelf.FromValue(TValue.NegativeOne);
    }
}
