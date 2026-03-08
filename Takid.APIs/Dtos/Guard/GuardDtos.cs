using Takid.Core.Enums;

namespace Takid.APIs.Dtos.Guard;

public class GuardDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string NationalId { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public DateTime HireDate { get; set; }
    public string? PhotoUrl { get; set; }
}

public class GuardDetailDto : GuardDto
{
    public List<Shift.ShiftSummaryDto> Assignments { get; set; } = new();
}

public class CreateGuardDto
{
    public string FullName { get; set; } = string.Empty;
    public string NationalId { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public DateTime HireDate { get; set; }
    public string? PhotoUrl { get; set; }
}

public class UpdateGuardDto
{
    public string? FullName { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public GuardStatus? Status { get; set; }
    public string? PhotoUrl { get; set; }
}
