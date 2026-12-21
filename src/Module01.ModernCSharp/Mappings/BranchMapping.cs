using Module01.ModernCSharp.Domain;

namespace Module01.ModernCSharp.Mappings;

/// <summary>Mirrors Pci.Administrasi.Services.Mappings.BranchMapping.</summary>
public static class BranchMapping
{
    public static BranchDto ToDto(this BranchEntity entity) => new()
    {
        Id = entity.Id,
        Code = entity.Code,
        Description = entity.Description,
        City = entity.City,
        ClearingCoordinatorId = entity.ClearingCoordinatorId,
        CreatedBy = entity.CreatedBy,
        CreatedDate = entity.CreatedDate,
        UpdatedBy = entity.UpdatedBy,
        UpdatedDate = entity.UpdatedDate,
        ApprovedBy = entity.ApprovedBy,
        ApprovedDate = entity.ApprovedDate,
        ApprovalAction = entity.ApprovalAction,
        RejectReason = entity.RejectReason,
        ApprovalStatus = entity.ApprovalStatus,
        DateStamp = entity.DateStamp
    };

    public static BranchViewDto ToViewDto(this BranchEntity entity, string? cityName, string? clearingCoordinatorName) => new()
    {
        Id = entity.Id,
        Code = entity.Code,
        Description = entity.Description,
        City = entity.City,
        ClearingCoordinatorId = entity.ClearingCoordinatorId,
        CreatedBy = entity.CreatedBy,
        CreatedDate = entity.CreatedDate,
        UpdatedBy = entity.UpdatedBy,
        UpdatedDate = entity.UpdatedDate,
        ApprovedBy = entity.ApprovedBy,
        ApprovedDate = entity.ApprovedDate,
        ApprovalAction = entity.ApprovalAction,
        RejectReason = entity.RejectReason,
        ApprovalStatus = entity.ApprovalStatus,
        DateStamp = entity.DateStamp,
        CityName = cityName,
        ClearingCoordinatorName = clearingCoordinatorName
    };

    public static BranchEntity ToEntity(this BranchDto dto) => new()
    {
        Id = dto.Id,
        Code = dto.Code,
        Description = dto.Description,
        City = dto.City,
        ClearingCoordinatorId = dto.ClearingCoordinatorId,
        CreatedBy = dto.CreatedBy,
        CreatedDate = dto.CreatedDate,
        UpdatedBy = dto.UpdatedBy,
        UpdatedDate = dto.UpdatedDate,
        ApprovedBy = dto.ApprovedBy,
        ApprovedDate = dto.ApprovedDate,
        ApprovalAction = dto.ApprovalAction,
        RejectReason = dto.RejectReason,
        ApprovalStatus = dto.ApprovalStatus,
        DateStamp = dto.DateStamp
    };
}
