using System;

namespace AddisMedConnect.Domain.Entities;

public enum SupportRequestStatus
{
    Pending = 0,
    Resolved = 1,
    Dismissed = 2
}

public class SupportRequest
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = string.Empty;
    public string ContactInfo { get; set; } = string.Empty; // Email or Phone
    public string RequestedRole { get; set; } = string.Empty;
    public string HospitalFacility { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public SupportRequestStatus Status { get; set; } = SupportRequestStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ResolvedAt { get; set; }
}
