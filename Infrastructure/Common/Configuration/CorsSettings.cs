using System.ComponentModel.DataAnnotations;

namespace Infrastructure.Common.Configuration;

public class CorsSettings
{
    public const string SectionName = "CorsSettings";
    
    [Required, MinLength(1)]
    public required string[] AllowedOrigins { get; init; }
}