using System.Linq.Expressions;

using MedTools.Settlements.Infrastructure.Common.Enums;

namespace MedTools.Settlements.Infrastructure.Common.Models;

internal sealed record ExportColumnDefinition<T>(
    string Key,
    string Header,
    ExportSource Source,
    Expression<Func<T, object?>> Selector);
