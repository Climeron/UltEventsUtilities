using System;

namespace UltEvents.CustomUtilities
{
    public static class ConditionProvider
    {
        public enum ComparisonTypesEnum
        {
            Equals,
            NotEquals,
            Greater,
            Less,
            GreaterOrEqual,
            LessOrEqual
        }
        public static bool CheckCondition(object leftConditionPart, ComparisonTypesEnum comparisonType, object rightConditionPart)
        {
            if (comparisonType == ComparisonTypesEnum.Equals)
                return Equals(leftConditionPart, rightConditionPart);
            else if (comparisonType == ComparisonTypesEnum.NotEquals)
                return !Equals(leftConditionPart, rightConditionPart);
            if (leftConditionPart is IComparable leftComparable && rightConditionPart is IComparable rightComparable)
            {
                int comparison = leftComparable.CompareTo(rightComparable);
                switch (comparisonType)
                {
                    case ComparisonTypesEnum.Greater:
                        return comparison > 0;
                    case ComparisonTypesEnum.Less:
                        return comparison < 0;
                    case ComparisonTypesEnum.GreaterOrEqual:
                        return comparison >= 0;
                    case ComparisonTypesEnum.LessOrEqual:
                        return comparison <= 0;
                }
            }
            return false;
        }
        public static void InvokeIf(bool shouldBeCalled, UltEventHolder ultEventHolder)
        {   
            if (shouldBeCalled)
                ultEventHolder.Invoke();
        } 
    }
}