using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Application.Auth.Dtos;

public sealed record LoginRequest(
    [Required]
    [EmailAddress]
    [StringLength(256)]
    string Email,

    [Required]
    [StringLength(128, MinimumLength = 1)]
    string Password
);
