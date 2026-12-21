using Module01.ModernCSharp.Data;
using Module01.ModernCSharp.Domain;
using Module01.ModernCSharp.Mappings;
using Module01.ModernCSharp.Services;
using Xunit;

namespace Module01.ModernCSharp.Tests;

public class ReferencePatternTests
{
    [Fact]
    public void BranchMapping_RoundTrips_EntityAndDto()
    {
        var coordinatorId = Guid.NewGuid();
        var entity = new BranchEntity
        {
            Id = Guid.NewGuid(),
            Code = "001",
            Description = "KCU Jakarta Harmoni",
            City = "0391",
            ClearingCoordinatorId = coordinatorId,
            ApprovalStatus = EnumApprovalStatus.Approved
        };

        var dto = entity.ToDto();
        var backToEntity = dto.ToEntity();

        Assert.Equal(entity.Id, backToEntity.Id);
        Assert.Equal("001", backToEntity.Code);
        Assert.Equal("0391", backToEntity.City);
        Assert.Equal(coordinatorId, backToEntity.ClearingCoordinatorId);
        Assert.Equal(EnumApprovalStatus.Approved, backToEntity.ApprovalStatus);
    }

    [Fact]
    public async Task BranchService_GetDetailAsync_EnrichesCityAndCoordinatorNames()
    {
        var coordId = Guid.NewGuid();
        var repo = new InMemoryRepository<BranchEntity>(
        [
            new BranchEntity { Id = Guid.NewGuid(), Code = "001", City = "0391", ClearingCoordinatorId = coordId },
            new BranchEntity { Id = Guid.NewGuid(), Code = "002", City = null, ClearingCoordinatorId = Guid.NewGuid() }
        ]);
        var cities = new Dictionary<string, string> { ["0391"] = "Jakarta Pusat" };
        var coordinators = new Dictionary<Guid, string> { [coordId] = "KPK Jakarta" };

        var service = new BranchService(repo, cities, coordinators);
        var details = (await service.GetDetailAsync()).ToList();

        Assert.Equal("Jakarta Pusat", details[0].CityName);
        Assert.Equal("KPK Jakarta", details[0].ClearingCoordinatorName);
        Assert.Null(details[1].CityName);
        Assert.Null(details[1].ClearingCoordinatorName);
    }

    [Fact]
    public async Task InMemoryRepository_GetPagedAsync_FiltersSortsAndPages()
    {
        var repo = new InMemoryRepository<BranchEntity>(
        [
            new BranchEntity { Id = Guid.NewGuid(), Code = "003", ApprovalStatus = EnumApprovalStatus.Approved },
            new BranchEntity { Id = Guid.NewGuid(), Code = "001", ApprovalStatus = EnumApprovalStatus.Approved },
            new BranchEntity { Id = Guid.NewGuid(), Code = "002", ApprovalStatus = EnumApprovalStatus.Pending },
            new BranchEntity { Id = Guid.NewGuid(), Code = "004", ApprovalStatus = EnumApprovalStatus.Approved }
        ]);

        var (items, totalCount) = await repo.GetPagedAsync(
            orderBy: x => x.Code,
            filter: x => x.ApprovalStatus == EnumApprovalStatus.Approved,
            page: 1,
            pageSize: 2,
            orderByDescending: false);

        Assert.Equal(3, totalCount);
        Assert.Equal(["001", "003"], items.Select(x => x.Code).ToList());
    }
}
