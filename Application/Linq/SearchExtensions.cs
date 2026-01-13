using System;
using System.Linq;
using System.Linq.Expressions;

namespace DsiTelefonRehberiDDD.Application.Linq
{
    public static class SearchExtensions
    {
        public static IQueryable<T> ApplySearch<T>(this IQueryable<T> query, FGetEntityExpression filter)
        {
            // Filtreleme (Where)
            var expression = ExpressionBuilder.BuildExpression<T>(filter);
            query = query.Where(expression);

            // Sıralama (OrderBy)
            query = query.ApplyOrderBy(filter.OrderBy);

            // Skip ve Take (Sayfalama)
            if (filter.SkipCount > 0)
                query = query.Skip(filter.SkipCount);

            if (filter.MaxResultCount > 0)
                query = query.Take(filter.MaxResultCount);

            return query;
        }
        public static IQueryable<T> ApplyOrderBy<T>(this IQueryable<T> query, string orderBy)
        {
            if (string.IsNullOrWhiteSpace(orderBy))
                return query;

            var parts = orderBy.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2) return query;

            var propertyName = parts[0];
            var direction = parts[1].ToUpper();

            var parameter = Expression.Parameter(typeof(T), "x");
            var property = Expression.Property(parameter, propertyName);
            var lambda = Expression.Lambda(property, parameter);

            var methodName = direction == "DESC" ? "OrderByDescending" : "OrderBy";

            var resultExpression = Expression.Call(
                typeof(Queryable),
                methodName,
                new Type[] { typeof(T), property.Type },
                query.Expression,
                Expression.Quote(lambda));

            return query.Provider.CreateQuery<T>(resultExpression);
       }
    }
}
