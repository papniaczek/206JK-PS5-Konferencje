using System.ComponentModel.DataAnnotations;
using Konferencje.Domain.Common;

namespace Konferencje.Domain.Entities;

public class Track : BaseEntity
{
    [Required] public int EventId { get; set; }

    [Required][MaxLength(100)] public string Name { get; set; } = string.Empty;

    [Required][MaxLength(250)] public string Description { get; set; } = string.Empty;
}