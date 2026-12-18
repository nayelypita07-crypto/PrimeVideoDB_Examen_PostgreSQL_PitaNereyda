using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PrimeVideoApp.Data.PrimeVideoModels;

[Keyless]
public partial class VwContentSummary
{
    [Column("id")]
    public int? Id { get; set; }

    [Column("source_id")]
    [StringLength(20)]
    public string? SourceId { get; set; }

    [Column("title")]
    [StringLength(500)]
    public string? Title { get; set; }

    [Column("content_type")]
    [StringLength(20)]
    public string? ContentType { get; set; }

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

    [Column("cast_count")]
    public long? CastCount { get; set; }

    [Column("director_count")]
    public long? DirectorCount { get; set; }

    [Column("genre_count")]
    public long? GenreCount { get; set; }
}
