using System.ComponentModel.DataAnnotations;

namespace OfficerApi.DTOs;

public class CreateRecommendationDto
{
    [Range(1, int.MaxValue)]
    public int SupplyRequestId { get; set; }

    [Required, MaxLength(1000)]
    public string Message { get; set; } = string.Empty;
}

public class RecommendationResponseDto
{
    public int Id { get; set; }
    public int SupplyRequestId { get; set; }
    public int OfficerId { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class CreateFlagDto
{
    [Range(1, int.MaxValue)]
    public int SupplyRequestId { get; set; }

    [Required, MaxLength(500)]
    public string Reason { get; set; } = string.Empty;
}

public class FlagResponseDto
{
    public int Id { get; set; }
    public int SupplyRequestId { get; set; }
    public int OfficerId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
}