using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.Data.SqlTypes;

namespace SqlServerVectorSearch.Sample.Models;

public class Blog
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = "";

    [Required]
    public string Content { get; set; } = "";

    [Column(TypeName = "vector(1536)")]
    public SqlVector<float> Embedding { get; set; }
}
