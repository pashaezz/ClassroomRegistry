using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

public sealed class RegistryErrorFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        var problem = context.Exception switch
        {
            ArgumentException error => (400, error.Message),
            DbUpdateConcurrencyException => (409, "Запись была изменена или удалена. Обновите список."),
            DbUpdateException { InnerException: SqliteException { SqliteExtendedErrorCode: 1555 or 2067 } } =>
                (409, "Такая запись уже существует. Проверьте уникальные поля."),
            DbUpdateException { InnerException: SqliteException { SqliteExtendedErrorCode: 787 or 1811 } } =>
                (409, "Проверьте связанные записи. Перед удалением освободите аудиторию или удалите установки."),
            _ => ((int, string)?)null
        };

        if (problem is not { } entry) return;

        context.Result = new ObjectResult(new ProblemDetails { Status = entry.Item1, Title = entry.Item2 })
        {
            StatusCode = entry.Item1
        };
        context.ExceptionHandled = true;
    }
}
