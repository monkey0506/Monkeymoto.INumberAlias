using System.Numerics;

namespace Monkeymoto.INumberAlias
{
    public interface IFloatingPointConstantsAlias<TSelf, TValue> :
        IFloatingPointConstants<TSelf>,
        INumberBaseAlias<TSelf, TValue>
        where TSelf : IFloatingPointConstantsAlias<TSelf, TValue>
        where TValue : IFloatingPointConstants<TValue>
    {
        static TSelf IFloatingPointConstants<TSelf>.E => TSelf.FromValue(TValue.E);
        static TSelf IFloatingPointConstants<TSelf>.Pi => TSelf.FromValue(TValue.Pi);
        static TSelf IFloatingPointConstants<TSelf>.Tau => TSelf.FromValue(TValue.Tau);
    }
}
