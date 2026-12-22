using DotNet.Testcontainers.Containers;

namespace SuperStrong.Types.EntityFrameworkCore.Tests;

public abstract class ContainerFixture : IAsyncDisposable
{
    private readonly IDatabaseContainer _container;
    private readonly Lazy<Task> _start;

    protected ContainerFixture(IDatabaseContainer container)
    {
        _container = container;

        // Started by the first test class that needs it, so the containers start side by side
        // and a filtered run does not pay for a database server it never uses.
        _start = new Lazy<Task>(() => _container.StartAsync());
    }

    public async Task<string> GetConnectionStringAsync()
    {
        await _start.Value;

        return _container.GetConnectionString();
    }

    public async ValueTask DisposeAsync()
    {
        GC.SuppressFinalize(this);

        await _container.DisposeAsync();
    }
}
