using System.Numerics;

namespace Monkeymoto.INumberAlias.AliasBase
{
    public abstract class BinaryFloatingPointIeee754AliasBase<TSelf, TValue>(TValue value) :
        BinaryNumberAliasBase<TSelf, TValue>(value)
        where TSelf :
            BinaryFloatingPointIeee754AliasBase<TSelf, TValue>,
            IBinaryNumberAlias<TSelf, TValue>,
            IFloatingPointIeee754Alias<TSelf, TValue>
        where TValue : IBinaryFloatingPointIeee754<TValue>
    { }
}
