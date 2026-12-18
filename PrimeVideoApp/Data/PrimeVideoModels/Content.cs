using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PrimeVideoApp.Data.PrimeVideoModels;

[Table("content")]
[Index("SourceId", Name = "content_source_id_key", IsUnique = true)]
[Index("Title", Name = "idx_content_title")]
[Index("ContentType", Name = "idx_content_type")]
[Index("ReleaseYear", Name = "idx_content_year")]
public partial class Content
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("source_id")]
    [StringLength(20)]
    public string SourceId { get; set; } = null!;

    [Column("content_type")]
    [StringLength(20)]
    public string ContentType { get; set; } = null!;

    [Column("title")]
    [StringLength(500)]
    public string Title { get; set; } = null!;

    [Column("date_added")]
    public DateOnly? DateAdded { get; set; }

    [Column("release_year")]
    public short? ReleaseYear { get; set; }

    [Column("rating")]
    [StringLength(30)]
    public string? Rating { get; set; }

    [Column("duration_value")]
    public int? DurationValue { get; set; }

    [Column("duration_unit")]
    [StringLength(20)]
    public string? DurationUnit { get; set; }

    [Column("duration_text")]
    [StringLength(50)]
    public string? DurationText { get; set; }

    [Column("description")]
    public string? Description { get; set; }

    [InverseProperty("Content")]
    public virtual ICollection<ContentPerson> ContentPeople { get; set; } = new List<ContentPerson>();

    [ForeignKey("ContentId")]
    [InverseProperty("Contents")]
    public virtual ICollection<Country> Countries { get; set; } = new List<Country>();

    [ForeignKey("ContentId")]
    [InverseProperty("Contents")]
    public virtual ICollection<Genre> Genres { get; set; } = new List<Genre>();
}
