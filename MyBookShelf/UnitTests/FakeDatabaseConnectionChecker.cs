using MyBookShelf.WebUI.Data;

namespace MyBookShelf.UnitTests;

public sealed class FakeDatabaseConnectionChecker(bool connected) : IDatabaseConnectionChecker
{
    public Task<bool> IsConnectedAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(connected);
}
