using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ReadNewsAPI.Models;

public partial class User
{
    [Key]
    public int UserId { get; set; }

    public string PasswordHash { get; set; } = string.Empty;

    public string? FullName { get; set; }

    public string? Email { get; set; }

    public bool? IsEmailVerified { get; set; } = false;

    public DateTime? CreatedAt { get; set; } = DateTime.Now;

    public DateTime? UpdatedAt { get; set; } = DateTime.Now;   

    public virtual ICollection<Article> Articles { get; set; } = [];

    public virtual ICollection<ArticleReaction> CommentReactions { get; set; } = [];

    public virtual ICollection<Comment> Comments { get; set; } = [];

    public virtual ICollection<Notification> Notifications { get; set; } = [];

    public virtual ICollection<Token> Tokens { get; set; } = new List<Token>();

    public virtual ICollection<Role> Roles { get; set; } = [];
}
