using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace DsiTelefonRehberiDDD.Application.Linq
{
    public static class ExpressionBuilder
    {
        public static Expression<Func<T, bool>> BuildExpression<T>(FGetEntityExpression filter)
        {
            var parameter = Expression.Parameter(typeof(T), "x");
            Expression finalExpression = null;

            foreach (var f in filter.SearchExpressionList)
            {
                var property = Expression.Property(parameter, f.PropName);

                // Between için özel işlem
                if (f.SearchOperator == ESearchOperator.Between)
                {
                    if (f.Value1 == null || f.Value2 == null)
                        throw new ArgumentException("Between operator requires both Value1 and Value2.");

                    var targetType = Nullable.GetUnderlyingType(property.Type) ?? property.Type;

                    var val1Converted = Convert.ChangeType(f.Value1.ToString(), targetType);
                    var val2Converted = Convert.ChangeType(f.Value2.ToString(), targetType);

                    var lower = Expression.Constant(val1Converted);
                    var upper = Expression.Constant(val2Converted);

                    var greaterThanOrEqual = Expression.GreaterThanOrEqual(property, lower);
                    var lessThanOrEqual = Expression.LessThanOrEqual(property, upper);

                    var betweenExpression = Expression.AndAlso(greaterThanOrEqual, lessThanOrEqual);

                    finalExpression = CombineExpressions(finalExpression, betweenExpression, f.SearchAndOrOperator);
                    continue;
                }

                if (f.Value1 == null)
                    throw new ArgumentException($"Value1 for property '{f.PropName}' is null.");

                var targetTypeSimple = Nullable.GetUnderlyingType(property.Type) ?? property.Type;
                var val1 = Convert.ChangeType(f.Value1.ToString(), targetTypeSimple);
                var val1Constant = Expression.Constant(val1);

                Expression comparison = f.SearchOperator switch
                {
                    ESearchOperator.Equal => Expression.Equal(property, val1Constant),
                    ESearchOperator.NotEqual => Expression.NotEqual(property, val1Constant),
                    ESearchOperator.GreaterThan => Expression.GreaterThan(property, val1Constant),
                    ESearchOperator.GreaterThanOrEqualTo => Expression.GreaterThanOrEqual(property, val1Constant),
                    ESearchOperator.LessThan => Expression.LessThan(property, val1Constant),
                    ESearchOperator.LessThanOrEqualTo => Expression.LessThanOrEqual(property, val1Constant),

                    ESearchOperator.StartWith => Expression.Call(property, typeof(string).GetMethod("StartsWith", new[] { typeof(string) }), val1Constant),
                    ESearchOperator.EndWith => Expression.Call(property, typeof(string).GetMethod("EndsWith", new[] { typeof(string) }), val1Constant),
                    ESearchOperator.FullLike => Expression.Call(
                        Expression.Call(property, typeof(string).GetMethod("ToLower", Type.EmptyTypes)),
                        typeof(string).GetMethod("Contains", new[] { typeof(string) }),
                        Expression.Call(val1Constant, typeof(string).GetMethod("ToLower", Type.EmptyTypes))
                    ),

                    _ => throw new NotSupportedException("Unsupported operator.")
                };

                finalExpression = CombineExpressions(finalExpression, comparison, f.SearchAndOrOperator);
            }

            return Expression.Lambda<Func<T, bool>>(finalExpression ?? Expression.Constant(true), parameter);
        }

        private static Expression CombineExpressions(Expression? existing, Expression current, ESearchAndOrOperator andOr)
        {
            if (existing == null) return current;

            return andOr switch
            {
                ESearchAndOrOperator.AND => Expression.AndAlso(existing, current),
                ESearchAndOrOperator.OR => Expression.OrElse(existing, current),
                _ => throw new NotSupportedException("Unsupported AND/OR operator.")
            };
        }
    }
}
