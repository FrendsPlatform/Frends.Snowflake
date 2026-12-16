using System.Data.Common;
using Frends.Snowflake.ExecuteQuery.Definitions;
using Frends.Snowflake.ExecuteQuery.Helpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Frends.Snowflake.ExecuteQuery.Tests;

[TestClass]
public class CertRevocationTests
{
    private const string BaseConnectionString = "account=test;user=user;authenticator=snowflake";

    [TestMethod]
    public void Build_UnchangedConfiguration_UsesDriverDefault()
    {
        var connection = new Connection { ConnectionString = BaseConnectionString };

        Assert.AreEqual("disabled", GetMode(connection));
    }

    [TestMethod]
    [DataRow(CertRevocationCheckModes.Native, "native")]
    [DataRow(CertRevocationCheckModes.Enabled, "enabled")]
    [DataRow(CertRevocationCheckModes.Advisory, "advisory")]
    [DataRow(CertRevocationCheckModes.Disabled, "disabled")]
    public void Build_SelectedMode_IsPassedToDriver(CertRevocationCheckModes mode, string expected)
    {
        var connection = new Connection
        {
            ConnectionString = BaseConnectionString,
            CertRevocationCheckMode = mode,
        };

        Assert.AreEqual(expected, GetMode(connection));
    }

    [TestMethod]
    public void Build_ModeInConnectionString_TakesPrecedence()
    {
        var connection = new Connection
        {
            ConnectionString = BaseConnectionString + ";certRevocationCheckMode=advisory",
            CertRevocationCheckMode = CertRevocationCheckModes.Native,
        };

        Assert.AreEqual("advisory", GetMode(connection));
    }

    [TestMethod]
    public void Build_ModeKeyInDifferentCase_TakesPrecedence()
    {
        var connection = new Connection
        {
            ConnectionString = BaseConnectionString + ";CERTREVOCATIONCHECKMODE=enabled",
        };

        Assert.AreEqual("enabled", GetMode(connection));
    }

    private static string GetMode(Connection connection)
    {
        var csb = new DbConnectionStringBuilder { ConnectionString = ConnectionStringBuilder.Build(connection) };
        return (string)csb["certRevocationCheckMode"];
    }
}
