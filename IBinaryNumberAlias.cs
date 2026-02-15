using System.Numerics;

namespace Monkeymoto.INumberAlias
{
    public interface IBinaryNumberAlias<TSelf, TValue> :
        IBinaryNumber<TSelf>,
        INumberAlias<TSelf, TValue>
        where TSelf : IBinaryNumberAlias<TSelf, TValue>
        where TValue : IBinaryNumber<TValue>
    {
        static bool IBinaryNumber<TSelf>.IsPow2(TSelf value)
        {
            return TValue.IsPow2(TSelf.ToValue(value));
        }

        static TSelf IBinaryNumber<TSelf>.Log2(TSelf value)
        {
            return TSelf.FromValue(TValue.Log2(TSelf.ToValue(value)));
        }

        static TSelf IBitwiseOperators<TSelf, TSelf, TSelf>.operator ~(TSelf value)
        {
            return TSelf.FromValue(~TSelf.ToValue(value));
        }

        static TSelf IBitwiseOperators<TSelf, TSelf, TSelf>.operator &(TSelf left, TSelf right)
        {
            return TSelf.FromValue(TSelf.ToValue(left) & TSelf.ToValue(right));
        }

        static TSelf IBitwiseOperators<TSelf, TSelf, TSelf>.operator |(TSelf left, TSelf right)
        {
            return TSelf.FromValue(TSelf.ToValue(left) | TSelf.ToValue(right));
        }

        static TSelf IBitwiseOperators<TSelf, TSelf, TSelf>.operator ^(TSelf left, TSelf right)
        {
            return TSelf.FromValue(TSelf.ToValue(left) ^ TSelf.ToValue(right));
        }
    }
}
