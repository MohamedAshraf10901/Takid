using Takid.Core.Enums;

namespace Takid.Core.Entities;

public class Guard : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string NationalId { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public GuardStatus Status { get; set; } = GuardStatus.Active;
    public DateTime DateOfBirth { get; set; }
    public DateTime HireDate { get; set; }
    public string? PhotoUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<ShiftAssignment> ShiftAssignments { get; set; } = new List<ShiftAssignment>();
}
