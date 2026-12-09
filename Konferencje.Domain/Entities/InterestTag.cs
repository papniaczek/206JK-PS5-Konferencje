using System.ComponentModel.DataAnnotations;
using Konferencje.Domain.Common;

namespace Konferencje.Domain.Entities;

public class InterestTag : BaseEntity
{
    [Required][MaxLength(100)] public string Name { get; set; } = string.Empty;

    [Required][MaxLength(100)] public string Category { get; set; } = string.Empty;
}