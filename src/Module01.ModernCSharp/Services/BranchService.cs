using Module01.ModernCSharp.Data;
using Module01.ModernCSharp.Domain;
using Module01.ModernCSharp.Mappings;

namespace Module01.ModernCSharp.Services;

/// <summary>Mirrors Pci.Administrasi.Services.Branch.BranchService.</summary>
public class BranchService
{
    private readonly IRepository<BranchEntity> _repository;
    private readonly IReadOnlyDictionary<string, string> _cities;
    private readonly IReadOnlyDictionary<Guid, string> _coordinators;

    public BranchService(
        IRepository<BranchEntity> repository,
        IReadOnlyDictionary<string, string> cities,
        IReadOnlyDictionary<Guid, string> coordinators)
    {
        _repository = repository;
        _cities = cities;
        _coordinators = coordinators;
    }

    public Task<BranchEntity?> GetByCodeAsync(string code, CancellationToken ct = default)
        => _repository.GetAsync(o => o.Code != null && o.Code.ToLower() == code.ToLower(), ct);

    public async Task<IEnumerable<BranchViewDto>> GetDetailAsync(CancellationToken ct = default)
    {
        var branches = await _repository.GetAllAsync(ct);
        return branches.Select(o => o.ToViewDto(
            o.City != null ? _cities.GetValueOrDefault(o.City) : null,
            _coordinators.GetValueOrDefault(o.ClearingCoordinatorId)));
    }
}
