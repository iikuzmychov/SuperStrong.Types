using Testcontainers.PostgreSql;

namespace SuperStrong.Types.EntityFrameworkCore.Tests;

public sealed class NpgsqlContainerFixture()
    : ContainerFixture(new PostgreSqlBuilder("postgres:18").Build());
