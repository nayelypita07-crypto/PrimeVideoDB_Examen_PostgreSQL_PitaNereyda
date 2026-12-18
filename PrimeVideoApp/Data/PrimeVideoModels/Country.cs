using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PrimeVideoApp.Data.PrimeVideoModels;

[Table("country")]
[Index("Name", Name = "country_name_key", IsUnique = true)]
public partial class Country
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    [StringLength(150)]
    public string Name { get; set; } = null!;

    [ForeignKey("CountryId")]
    [InverseProperty("Countries")]
    public virtual ICollection<Content> Contents { get; set; } = new List<Content>();
}
