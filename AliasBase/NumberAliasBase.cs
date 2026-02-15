using System.Numerics;

namespace Monkeymoto.INumberAlias.AliasBase
{
    public abstract class NumberAliasBase<TSelf, TValue>(TValue value) :
        NumberBaseAliasBase<TSelf, TValue>(value)
        where TSelf : NumberAliasBase<TSelf, TValue>, INumberAlias<TSelf, TValue>
        where TValue : INumber<TValue>
    {
        public static TSelf operator %(NumberAliasBase<TSelf, TValue> left, TSelf right)
        {
            return TSelf.FromValue(left.value % right.value);
        }

        public static bool operator <(NumberAliasBase<TSelf, TValue> left, TSelf right)
        {
            return left.value < right.value;
        }

        public static bool operator >(NumberAliasBase<TSelf, TValue> left, TSelf right)
        {
            return left.value > right.value;
        }

        public static bool operator <=(NumberAliasBase<TSelf, TValue> left, TSelf right)
        {
            return left.value <= right.value;
        }

        public static bool operator >=(NumberAliasBase<TSelf, TValue> left, TSelf right)
        {
            return left.value >= right.value;
        }
    }
}
