using System;
using System.Numerics;

namespace Monkeymoto.INumberAlias.AliasBase
{
    public abstract class NumberBaseAliasBase<TSelf, TValue>(TValue value)
        where TSelf : NumberBaseAliasBase<TSelf, TValue>, INumberBaseAlias<TSelf, TValue>
        where TValue : INumberBase<TValue>
    {
        protected readonly TValue value = value;

        public static TSelf operator +(NumberBaseAliasBase<TSelf, TValue> value)
        {
            return TSelf.FromValue(+value.value);
        }

        public static TSelf operator +(NumberBaseAliasBase<TSelf, TValue> left, TSelf right)
        {
            return TSelf.FromValue(left.value + right.value);
        }

        public static TSelf operator -(NumberBaseAliasBase<TSelf, TValue> value)
        {
            return TSelf.FromValue(-value.value);
        }

        public static TSelf operator -(NumberBaseAliasBase<TSelf, TValue> left, TSelf right)
        {
            return TSelf.FromValue(left.value - right.value);
        }

        public static TSelf operator ++(NumberBaseAliasBase<TSelf, TValue> value)
        {
            return TSelf.FromValue(value.value + TValue.One);
        }

        public static TSelf operator --(NumberBaseAliasBase<TSelf, TValue> value)
        {
            return TSelf.FromValue(value.value - TValue.One);
        }

        public static TSelf operator *(NumberBaseAliasBase<TSelf, TValue> left, TSelf right)
        {
            return TSelf.FromValue(left.value * right.value);
        }

        public static TSelf operator /(NumberBaseAliasBase<TSelf, TValue> left, TSelf right)
        {
            return TSelf.FromValue(left.value / right.value);
        }

        public static bool operator ==(NumberBaseAliasBase<TSelf, TValue>? left, TSelf? right)
        {
            // don't assume implementation of TValue.operator ==
            return left is not null ?
                right is not null && (left.value == right.value) :
                right is null;
        }

        public static bool operator !=(NumberBaseAliasBase<TSelf, TValue>? left, TSelf? right)
        {
            // don't assume implementation of TValue.operator !=
            return left is not null ?
                right is null || (left.value != right.value) :
                right is not null;
        }

        public override bool Equals(object? obj)
        {
            return obj is TSelf other && ((IEquatable<TSelf>)this).Equals(other);
        }

        public override int GetHashCode()
        {
            return value.GetHashCode();
        }
    }
}
