using System.Linq.Expressions;
using TeamPortal.Application.Common;

namespace TeamPortal.Infrastructure.Extensions;

public static class QueryableExtensions
{
    public static IQueryable<T> ApplyFilters<T>(this IQueryable<T> query, FilterSet filters)
    {
        var parameter = Expression.Parameter(typeof(T), "x");

        foreach (var (field, condition) in filters)
        {
            var propertyInfo = typeof(T).GetProperty(field);
            if (propertyInfo is null)
                throw new ArgumentException($"Поле '{field}' не существует в типе {typeof(T).Name}");

            var property = Expression.Property(parameter, propertyInfo);

            Expression? comparison;

            if (condition.Operator is FilterOperator.In or FilterOperator.Nin)
            {
                comparison = BuildInExpression(property, condition.Value, condition.Operator == FilterOperator.Nin);
            }
            else
            {
                var constant = Expression.Constant(Convert.ChangeType(condition.Value, property.Type));

                comparison = condition.Operator switch
                {
                    FilterOperator.Eq => Expression.Equal(property, constant),
                    FilterOperator.Ne => Expression.NotEqual(property, constant),
                    FilterOperator.Gt => Expression.GreaterThan(property, constant),
                    FilterOperator.Gte => Expression.GreaterThanOrEqual(property, constant),
                    FilterOperator.Lt => Expression.LessThan(property, constant),
                    FilterOperator.Lte => Expression.LessThanOrEqual(property, constant),
                    FilterOperator.Like => Expression.Call(
                        property,
                        typeof(string).GetMethod(nameof(string.Contains), new[] { typeof(string) })!,
                        constant
                    ),
                    _ => null
                };
            }

            if (comparison is not null)
            {
                var lambda = Expression.Lambda<Func<T, bool>>(comparison, parameter);
                query = query.Where(lambda);
            }
        }

        return query;
    }

    private static Expression BuildInExpression(MemberExpression property, object? values, bool isNot)
    {
        if (values is null)
        {
            throw new ArgumentNullException(nameof(values), "Value for IN/NIN cannot be null");
        }

        var enumerable = values as IEnumerable<object>
        ?? ((IEnumerable<object>)values).Cast<object>();

        var elementType = property.Type;
        var typedValues = enumerable
            .Select(v => Convert.ChangeType(v, elementType))
            .ToArray();

        var constant = Expression.Constant(typedValues);

        var containsMethod = typeof(Enumerable)
            .GetMethods()
            .First(m => m.Name == "Contains" && m.GetParameters().Length == 2)
            .MakeGenericMethod(elementType);

        var containsCall = Expression.Call(containsMethod, constant, property);

        return isNot ? Expression.Not(containsCall) : containsCall;
    }
}