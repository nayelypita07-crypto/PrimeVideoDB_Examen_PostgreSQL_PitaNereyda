using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PrimeVideoApp.Data.PrimeVideoModels;

[Table("person")]
public partial class Person
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    public string Name { get; set; } = null!;

    [InverseProperty("Person")]
    public virtual ICollection<ContentPerson> ContentPeople { get; set; } = new List<ContentPerson>();
}
