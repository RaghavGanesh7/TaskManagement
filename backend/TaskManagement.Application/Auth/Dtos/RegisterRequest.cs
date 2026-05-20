using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Application.Auth.Dtos;

public sealed record RegisterRequest(
    [Required]
    [EmailAddress]
    [StringLength(256)]
    string Email,

    [Required]
    [StringLength(100, MinimumLength = 1)]
    string DisplayName,

    [Required]
    [StringLength(128, MinimumLength = 8)]
    string Password
);
