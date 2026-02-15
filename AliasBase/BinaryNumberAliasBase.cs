using System.Numerics;

namespace Monkeymoto.INumberAlias.AliasBase
{
    public abstract class BinaryNumberAliasBase<TSelf, TValue>(TValue value) :
        NumberAliasBase<TSelf, TValue>(value)
        where TSelf : BinaryNumberAliasBase<TSelf, TValue>, IBinaryNumberAlias<TSelf, TValue>
        where TValue : IBinaryNumber<TValue>
    {
        public static TSelf operator ~(BinaryNumberAliasBase<TSelf, TValue> value)
        {
            return TSelf.FromValue(~value.value);
        }

        public static TSelf operator &(BinaryNumberAliasBase<TSelf, TValue> left, TSelf right)
        {
            return TSelf.FromValue(left.value & right.value);
        }

        public static TSelf operator |(BinaryNumberAliasBase<TSelf, TValue> left, TSelf right)
        {
            return TSelf.FromValue(left.value | right.value);
        }

        public static TSelf operator ^(BinaryNumberAliasBase<TSelf, TValue> left, TSelf right)
        {
            return TSelf.FromValue(left.value ^ right.value);
        }
    }
}
