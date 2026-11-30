using System.Linq.Expressions;

using MedTools.Settlements.Infrastructure.Common.Models;

namespace MedTools.Settlements.Infrastructure.Services.Builders;

internal static class CompletedCasesExportProjectionBuilder
{
    public static Expression<Func<T, object?[]>> Build<T>(
        IReadOnlyList<ExportColumnDefinition<T>> columns)
    {
        var param = Expression.Parameter(typeof(T), "x");
        var expressions = new List<Expression>();

        foreach (var column in columns)
        {
            var visitor = new ReplaceParameterVisitor(
                column.Selector.Parameters[0],
                param);

            var body = visitor.Visit(
                column.Selector.Body)!;

            expressions.Add(body);
        }

        var resultLambdaBody = Expression.NewArrayInit(
            typeof(object),
            expressions);

        return Expression.Lambda<Func<T, object?[]>>(
            resultLambdaBody,
            param);
    }
}

internal sealed class ReplaceParameterVisitor(
    ParameterExpression source,
    ParameterExpression target) : ExpressionVisitor
{
    protected override Expression VisitParameter(
        ParameterExpression node)
    {
        if (source == node) return target;

        return base.VisitParameter(node);
    }
}
