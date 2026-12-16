using System;
using System.Data.Common;
using System.IO;
using Frends.Snowflake.ExecuteQuery.Definitions;

namespace Frends.Snowflake.ExecuteQuery.Helpers;

internal static class ConnectionStringBuilder
{
    internal static string Build(Connection connection)
    {
        var csb = new DbConnectionStringBuilder
        {
            ConnectionString = connection.ConnectionString,
        };

        if (!string.IsNullOrWhiteSpace(connection.PrivateKeyFilePath))
        {
            if (csb.ContainsKey("private_key") || csb.ContainsKey("private_key_file"))
            {
                throw new Exception(
                    "ConnectionString already contains a private key. Use either ConnectionString OR PrivateKeyFilePath, not both.");
            }

            if (!File.Exists(connection.PrivateKeyFilePath))
                throw new FileNotFoundException($"Private key file not found: {connection.PrivateKeyFilePath}");

            csb["private_key_file"] = connection.PrivateKeyFilePath.Replace('\\', '/');
            if (!string.IsNullOrEmpty(connection.PrivateKeyPassphrase))
                csb["private_key_pwd"] = connection.PrivateKeyPassphrase;
        }

        // An explicit value in the connection string always wins.
        if (!csb.ContainsKey("certRevocationCheckMode"))
            csb["certRevocationCheckMode"] = connection.CertRevocationCheckMode.ToString().ToLowerInvariant();

        return csb.ConnectionString;
    }
}
