using System.Numerics;

namespace Monkeymoto.INumberAlias.AliasBase
{
    public abstract class BinaryIntegerAliasBase<TSelf, TValue>(TValue value) :
        BinaryNumberAliasBase<TSelf, TValue>(value)
        where TSelf : BinaryIntegerAliasBase<TSelf, TValue>, IBinaryIntegerAlias<TSelf, TValue>
        where TValue : IBinaryInteger<TValue>
    {
        public static TSelf operator <<(BinaryIntegerAliasBase<TSelf, TValue> value, int shiftAmount)
        {
            return TSelf.FromValue(value.value << shiftAmount);
        }

        public static TSelf operator >>(BinaryIntegerAliasBase<TSelf, TValue> value, int shiftAmount)
        {
            return TSelf.FromValue(value.value >> shiftAmount);
        }

        public static TSelf operator >>>(BinaryIntegerAliasBase<TSelf, TValue> value, int shiftAmount)
        {
            return TSelf.FromValue(value.value >>> shiftAmount);
        }
    }
}
