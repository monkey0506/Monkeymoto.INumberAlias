using System.Numerics;

namespace Monkeymoto.INumberAlias
{
    public interface IBinaryFloatingPointIeee754Alias<TSelf, TValue> :
        IBinaryFloatingPointIeee754<TSelf>,
        IBinaryNumberAlias<TSelf, TValue>,
        IFloatingPointIeee754Alias<TSelf, TValue>
        where TSelf : IBinaryFloatingPointIeee754Alias<TSelf, TValue>
        where TValue : IBinaryFloatingPointIeee754<TValue>
    { }
}
