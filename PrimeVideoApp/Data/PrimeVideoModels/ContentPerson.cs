using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PrimeVideoApp.Data.PrimeVideoModels;

[PrimaryKey("ContentId", "PersonId", "Role")]
[Table("content_person")]
[Index("PersonId", Name = "idx_cp_person")]
public partial class ContentPerson
{
    [Key]
    [Column("content_id")]
    public int ContentId { get; set; }

    [Key]
    [Column("person_id")]
    public int PersonId { get; set; }

    [Key]
    [Column("role")]
    [StringLength(20)]
    public string Role { get; set; } = null!;

    [Column("credit_order")]
    public int CreditOrder { get; set; }

    [ForeignKey("ContentId")]
    [InverseProperty("ContentPeople")]
    public virtual Content Content { get; set; } = null!;

    [ForeignKey("PersonId")]
    [InverseProperty("ContentPeople")]
    public virtual Person Person { get; set; } = null!;
}
