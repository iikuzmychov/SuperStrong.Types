using Testcontainers.MsSql;

namespace SuperStrong.Types.EntityFrameworkCore.Tests;

public sealed class SqlServerContainerFixture()
    : ContainerFixture(new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-CU14-ubuntu-22.04").Build());
