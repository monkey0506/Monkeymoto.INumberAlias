using System;
using System.Numerics;

namespace Monkeymoto.INumberAlias
{
    public interface INumberAlias<TSelf, TValue> :
        INumber<TSelf>,
        INumberBaseAlias<TSelf, TValue>
        where TSelf : INumberAlias<TSelf, TValue>
        where TValue : INumber<TValue>
    {
        int IComparable.CompareTo(object? obj)
        {
            return TSelf.ToValue((TSelf)this).CompareTo(obj);
        }

        int IComparable<TSelf>.CompareTo(TSelf? other)
        {
            return TSelf.ToValue((TSelf)this).CompareTo(other is not null ? TSelf.ToValue(other) : default);
        }

        static TSelf IModulusOperators<TSelf, TSelf, TSelf>.operator %(TSelf left, TSelf right)
        {
            return TSelf.FromValue(TSelf.ToValue(left) % TSelf.ToValue(right));
        }

        static bool IComparisonOperators<TSelf, TSelf, bool>.operator <(TSelf left, TSelf right)
        {
            return TSelf.ToValue(left) < TSelf.ToValue(right);
        }

        static bool IComparisonOperators<TSelf, TSelf, bool>.operator >(TSelf left, TSelf right)
        {
            return TSelf.ToValue(left) > TSelf.ToValue(right);
        }

        static bool IComparisonOperators<TSelf, TSelf, bool>.operator <=(TSelf left, TSelf right)
        {
            return TSelf.ToValue(left) <= TSelf.ToValue(right);
        }

        static bool IComparisonOperators<TSelf, TSelf, bool>.operator >=(TSelf left, TSelf right)
        {
            return TSelf.ToValue(left) >= TSelf.ToValue(right);
        }
    }
}
