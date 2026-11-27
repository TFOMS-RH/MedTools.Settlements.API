using System.Linq.Expressions;

namespace MedTools.Settlements.Infrastructure.Common.Models;

internal sealed record ExportColumnDefinition<T>(
    string Key,
    string Header,
    Expression<Func<T, object?>> Selector);
