using Microsoft.EntityFrameworkCore;
using MySqlConnector;

namespace Wikitroid.Infrastructure;

public static class DbErrors
{
    public static bool IsForeignKeyViolation(DbUpdateException ex) =>
        (ex.InnerException as MySqlException ?? ex.GetBaseException() as MySqlException)?.Number == 1451;

    /// <summary>Turns a failed SaveChanges into a message suitable for end users.</summary>
    public static string Describe(DbUpdateException ex)
    {
        if (ex is DbUpdateConcurrencyException)
        {
            return "That record was changed or deleted by someone else. Reload the page and try again.";
        }

        var mysql = ex.InnerException as MySqlException ?? ex.GetBaseException() as MySqlException;
        return mysql?.Number switch
        {
            1451 => "This record is still linked to other records, so the database refused to delete it. "
                  + "Remove those links first, or tick the option to remove them while deleting.",
            1452 => "One of the linked records no longer exists. Reload the page and try again.",
            1062 => "A record with that name already exists.",
            3819 or 4025 => "The database rejected a value that breaks one of its rules "
                          + "(game years start at 1986, platform years at 1970, and boss health must be above 0).",
            _ => "The database could not save the change: " + ex.GetBaseException().Message
        };
    }
}
