namespace Frends.Snowflake.ExecuteQuery.Definitions;

/// <summary>
/// Certificate revocation check modes (certRevocationCheckMode connection parameter).
/// </summary>
public enum CertRevocationCheckModes
{
    /// <summary>
    /// Uses the .NET framework's own revocation check. Matches the behavior of Snowflake.Data versions before 5.0.0.
    /// </summary>
    Native,

    /// <summary>
    /// Uses the driver's own CRL check. The connection fails if the CRL cannot be checked.
    /// </summary>
    Enabled,

    /// <summary>
    /// Uses the driver's own CRL check, but accepts errors in processing the CRL. Revoked certificates are still rejected.
    /// </summary>
    Advisory,

    /// <summary>
    /// No revocation check. This is the default, matching Snowflake.Data 5.0.0 and newer.
    /// </summary>
    Disabled,
}

/// <summary>
/// Command types.
/// </summary>
public enum CommandTypes
{
    /// <summary>
    /// Executes an SQL statement, and returns the number of rows affected.
    /// </summary>
    ExecuteNonQuery,

    /// <summary>
    /// Executes the query, and returns an object that can iterate over the entire result set.
    /// </summary>
    ExecuteReader,

    /// <summary>
    /// Executes the query, and returns the first column of the first row in the result set returned by the query. Additional columns or rows are ignored.
    /// </summary>
    ExecuteScalar,
}
