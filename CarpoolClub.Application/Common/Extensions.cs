namespace CarpoolClub.Application.Common;
public static class Extensions
{
    public static bool IsNullOrWhiteSpace(this string @string)
    {
        return string.IsNullOrWhiteSpace(@string);
    }
    public static bool HasTrailingSpace(this string @string)
    {
        if (@string.IsNullOrWhiteSpace()) return false;
        return char.IsWhiteSpace(@string[0]) || char.IsWhiteSpace(@string[@string.Length - 1]);
    }
    public static bool IsLetterOrWhiteSpace(this string @string)
    {
        return @string.All(x => char.IsLetter(x) || char.IsWhiteSpace(x));
    }
    public static bool IsLetterOrDigit(this string @string)
    {
        return @string.All(x => char.IsLetter(x) || char.IsWhiteSpace(x) || char.IsDigit(x));
    }
    public static bool ContainsLetter(this string @string)
    {
        return @string.Any(char.IsLetter);
    }
    public static IQueryable<TSource> WhereIf<TSource>(this IQueryable<TSource> source, bool condition, Expression<Func<TSource, bool>> predicate)
    {
        return condition ? source.Where(predicate) : source;
    }
    public static void AddRange<TKey, TValue>(this Dictionary<TKey, TValue> target, Dictionary<TKey, TValue> source)
    {
        if (target != null && source != null)
        {
            foreach (var kvp in source)
            {
                target[kvp.Key] = kvp.Value;
            }
        }
    }
}

public static class PredicateBuilder
{
    public static Expression<Func<T, bool>> True<T>() { return f => true; }
    public static Expression<Func<T, bool>> False<T>() { return f => false; }

    public static Expression<Func<T, bool>> Or<T>(this Expression<Func<T, bool>> expr1,
                                                        Expression<Func<T, bool>> expr2)
    {
        var invokedExpr = Expression.Invoke(expr2, expr1.Parameters.Cast<Expression>());
        return Expression.Lambda<Func<T, bool>>
              (Expression.OrElse(expr1.Body, invokedExpr), expr1.Parameters);
    }

    public static Expression<Func<T, bool>> And<T>(this Expression<Func<T, bool>> expr1,
                                                         Expression<Func<T, bool>> expr2)
    {
        var invokedExpr = Expression.Invoke(expr2, expr1.Parameters.Cast<Expression>());
        return Expression.Lambda<Func<T, bool>>
              (Expression.AndAlso(expr1.Body, invokedExpr), expr1.Parameters);
    }
}
