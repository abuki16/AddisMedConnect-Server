using System;
using AddisMedConnect.Domain.Entities;

namespace AddisMedConnect.Application.DTOs;

public record CreateSupportRequestDto(
    string FullName,
    string ContactInfo,
    string RequestedRole,
    string HospitalFacility,
    string Message
);

public record SupportRequestDto(
    Guid Id,
    string FullName,
    string ContactInfo,
    string RequestedRole,
    string HospitalFacility,
    string Message,
    string Status,
    DateTime CreatedAt,
    DateTime? ResolvedAt
);
