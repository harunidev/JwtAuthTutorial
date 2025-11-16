using System.ComponentModel.DataAnnotations;

namespace JwtAuthTutorial.Application.DTOs;

public class RefreshTokenRequest
{
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}

