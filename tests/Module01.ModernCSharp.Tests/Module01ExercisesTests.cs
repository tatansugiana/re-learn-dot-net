using System.Runtime.CompilerServices;
using Module01.ModernCSharp.Data;
using Module01.ModernCSharp.Domain;
using Module01.ModernCSharp.Exercises;
using Xunit;

namespace Module01.ModernCSharp.Tests;

public class Module01ExercisesTests
{
    [Fact(Skip = "TODO: Unskip when solving Exercise 1")]
    public void Exercise1_MapBranchesToViewDtos_HandlesNullAndMissingCities()
    {
        var branches = new List<BranchEntity>
        {
            new() { Id = Guid.NewGuid(), Code = "001", City = "0391" },
            new() { Id = Guid.NewGuid(), Code = "002", City = null },
            new() { Id = Guid.NewGuid(), Code = "003", City = "9999" }
        };
        var cities = new Dictionary<string, string> { ["0391"] = "Jakarta Pusat" };

        var result = Module01Exercises.MapBranchesToViewDtos(branches, cities);

        Assert.Equal(3, result.Count);
        Assert.Equal("Jakarta Pusat", result[0].CityName);
        Assert.Equal("UNKNOWN", result[1].CityName);
        Assert.Equal("UNKNOWN", result[2].CityName);
        Assert.All(result, x => Assert.Null(x.ClearingCoordinatorName));
    }

    [Fact(Skip = "TODO: Unskip when solving Exercise 2")]
    public void Exercise2_BuildBranchFilter_BuildsComposableNullSafeExpression()
    {
        var data = new List<BranchEntity>
        {
            new() { Code = "001", City = "JKT", ApprovalStatus = EnumApprovalStatus.Approved },
            new() { Code = "002", City = "jkt", ApprovalStatus = EnumApprovalStatus.Pending },
            new() { Code = "003", City = "BDG", ApprovalStatus = EnumApprovalStatus.Approved },
            new() { Code = "004", City = null, ApprovalStatus = EnumApprovalStatus.Approved }
        }.AsQueryable();

        var jktApproved = data.Where(Module01Exercises.BuildBranchFilter("Jkt", EnumApprovalStatus.Approved)).ToList();
        var allApproved = data.Where(Module01Exercises.BuildBranchFilter(null, EnumApprovalStatus.Approved)).ToList();
        var allRows = data.Where(Module01Exercises.BuildBranchFilter(null, null)).ToList();

        Assert.Single(jktApproved);
        Assert.Equal("001", jktApproved[0].Code);
        Assert.Equal(3, allApproved.Count);
        Assert.Equal(4, allRows.Count);
    }

    [Fact(Skip = "TODO: Unskip when solving Exercise 3")]
    public async Task Exercise3_GetApprovedBranchesPageAsync_ReturnsMappedPageAndTotalCount()
    {
        var repo = new InMemoryRepository<BranchEntity>(
        [
            new BranchEntity { Id = Guid.NewGuid(), Code = "003", ApprovalStatus = EnumApprovalStatus.Approved },
            new BranchEntity { Id = Guid.NewGuid(), Code = "001", ApprovalStatus = EnumApprovalStatus.Approved },
            new BranchEntity { Id = Guid.NewGuid(), Code = "002", ApprovalStatus = EnumApprovalStatus.Rejected },
            new BranchEntity { Id = Guid.NewGuid(), Code = "004", ApprovalStatus = EnumApprovalStatus.Approved }
        ]);

        var (items, totalCount) = await Module01Exercises.GetApprovedBranchesPageAsync(repo, page: 2, pageSize: 2);

        Assert.Equal(3, totalCount);
        Assert.Single(items);
        Assert.Equal("004", items[0].Code);
        Assert.IsType<BranchDto>(items[0]);
    }

    [Fact(Skip = "TODO: Unskip when solving Exercise 4")]
    public async Task Exercise4_ProcessBatchesWithScopeAsync_HandlesCancellationAndBubblesErrors()
    {
        // Case 1: Graceful stop via CancellationToken
        bool disposed = false;
        using var cts = new CancellationTokenSource();
        var scope = new FakeAsyncScope(() => disposed = true);

        int processed = await Module01Exercises.ProcessBatchesWithScopeAsync(
            StreamBatches(["B1", "B2", "B3"]),
            () => scope,
            (id, ct) =>
            {
                if (id == "B2")
                {
                    cts.Cancel();
                    ct.ThrowIfCancellationRequested();
                }
                return Task.CompletedTask;
            },
            cts.Token);

        Assert.Equal(1, processed);
        Assert.True(disposed);

        // Case 2: Non-cancellation exception (including stray OperationCanceledException) must bubble up
        bool errorScopeDisposed = false;
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            Module01Exercises.ProcessBatchesWithScopeAsync(
                StreamBatches(["B1"]),
                () => new FakeAsyncScope(() => errorScopeDisposed = true),
                (_, _) => throw new InvalidOperationException("CBS down"),
                CancellationToken.None));
        Assert.True(errorScopeDisposed);
    }

    private static async IAsyncEnumerable<string> StreamBatches(
        IEnumerable<string> ids,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        foreach (var id in ids)
        {
            ct.ThrowIfCancellationRequested();
            await Task.Yield();
            yield return id;
        }
    }

    private sealed class FakeAsyncScope(Action onDispose) : IAsyncDisposable
    {
        public ValueTask DisposeAsync()
        {
            onDispose();
            return ValueTask.CompletedTask;
        }
    }
}
