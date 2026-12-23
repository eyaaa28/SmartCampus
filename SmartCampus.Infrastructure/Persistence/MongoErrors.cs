using MongoDB.Driver;
using SmartCampus.Core.Exceptions;

namespace SmartCampus.Infrastructure.Persistence;

public static class MongoErrors
{
    /// <summary>
    /// Exécute une écriture et transforme l'erreur « doublon » de MongoDB
    /// (index unique) en erreur métier 409.
    /// </summary>
    public static async Task WrapDuplicateAsync(Func<Task> action, string message)
    {
        try
        {
            await action();
        }
        catch (MongoWriteException ex) when (ex.WriteError.Category == ServerErrorCategory.DuplicateKey)
        {
            throw new BusinessException(ErrorKind.Conflict, message);
        }
    }
}
