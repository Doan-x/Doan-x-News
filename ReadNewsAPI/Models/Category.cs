using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ReadNewsAPI.Models;

public partial class Category
{
    public int Id { get; set; }

    public string? Name { get; set; } =string.Empty;

    public int? ParentId { get; set; }
    [JsonIgnore]
    public virtual ICollection<Article> Articles { get; set; } = [];

    public virtual ICollection<Category> InverseParent { get; set; } = [];

    public virtual Category? Parent { get; set; }
}
