using System.Data.Common;
using Frends.Snowflake.BatchOperation.Definitions;
using Frends.Snowflake.BatchOperation.Helpers;
using NUnit.Framework;

namespace Frends.Snowflake.BatchOperation.Tests;

[TestFixture]
public class CertRevocationTests
{
    private const string BaseConnectionString = "account=test;user=user;authenticator=snowflake";

    [Test]
    public void BuildConnectionString_UnchangedConfiguration_UsesDriverDefault()
    {
        var connection = new Connection { ConnectionString = BaseConnectionString };

        Assert.That(GetMode(connection), Is.EqualTo("disabled"));
    }

    [TestCase(CertRevocationCheckModes.Native, "native")]
    [TestCase(CertRevocationCheckModes.Enabled, "enabled")]
    [TestCase(CertRevocationCheckModes.Advisory, "advisory")]
    [TestCase(CertRevocationCheckModes.Disabled, "disabled")]
    public void BuildConnectionString_SelectedMode_IsPassedToDriver(CertRevocationCheckModes mode, string expected)
    {
        var connection = new Connection
        {
            ConnectionString = BaseConnectionString,
            CertRevocationCheckMode = mode,
        };

        Assert.That(GetMode(connection), Is.EqualTo(expected));
    }

    [Test]
    public void BuildConnectionString_ModeInConnectionString_TakesPrecedence()
    {
        var connection = new Connection
        {
            ConnectionString = BaseConnectionString + ";CERTREVOCATIONCHECKMODE=advisory",
            CertRevocationCheckMode = CertRevocationCheckModes.Native,
        };

        Assert.That(GetMode(connection), Is.EqualTo("advisory"));
    }

    private static string GetMode(Connection connection)
    {
        var csb = new DbConnectionStringBuilder { ConnectionString = SnowflakeHandler.BuildConnectionString(connection) };
        return (string)csb["certRevocationCheckMode"];
    }
}
