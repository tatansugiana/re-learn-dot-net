namespace Module01.ModernCSharp.Domain;

public enum EnumApprovalStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2
}

/// <summary>Mirrors Pci.Administrasi.Entities.Domains.Branch.BranchEntity.</summary>
public partial class BranchEntity
{
    public Guid Id { get; set; }
    public string? Code { get; set; }
    public string? Description { get; set; }
    public string? City { get; set; }
    public Guid ClearingCoordinatorId { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? CreatedDate { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedDate { get; set; }
    public string? ApprovalAction { get; set; }
    public string? RejectReason { get; set; }
    public EnumApprovalStatus ApprovalStatus { get; set; }
    public DateTime? DateStamp { get; set; }
}

/// <summary>Mirrors Pci.Common.Shared.Library.Models.Dtos.Administrasi.Branch.BranchDto.</summary>
public class BranchDto
{
    public Guid Id { get; set; }
    public string? Code { get; set; }
    public string? Description { get; set; }
    public string? City { get; set; }
    public Guid ClearingCoordinatorId { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? CreatedDate { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedDate { get; set; }
    public string? ApprovalAction { get; set; }
    public string? RejectReason { get; set; }
    public EnumApprovalStatus ApprovalStatus { get; set; }
    public DateTime? DateStamp { get; set; }
}

/// <summary>Mirrors Pci.Common.Shared.Library.Models.Dtos.Administrasi.Branch.BranchViewDto.</summary>
public class BranchViewDto : BranchDto
{
    public string? CityName { get; set; }
    public string? ClearingCoordinatorName { get; set; }
}

/// <summary>Mirrors Pci.Common.Shared.Library.Models.Messages.Common.ResponseModel.</summary>
public class ResponseModel
{
    public bool Success { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public object? Result { get; set; }
}
