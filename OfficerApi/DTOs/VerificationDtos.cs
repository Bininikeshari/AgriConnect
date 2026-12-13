using System.ComponentModel.DataAnnotations;

namespace OfficerApi.DTOs;

public class CreateVerificationDto
{
    [Range(1, int.MaxValue)]
    public int SupplyRequestId { get; set; }

    [Required, RegularExpression("^(Approved|Rejected)$", ErrorMessage = "Decision must be Approved or Rejected.")]
    public string Decision { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Remarks { get; set; }
}

public class VerificationResponseDto
{
    public int Id { get; set; }
    public int SupplyRequestId { get; set; }
    public int OfficerId { get; set; }
    public string Decision { get; set; } = string.Empty;
    public string? Remarks { get; set; }
    public DateTime DecidedAt { get; set; }
}