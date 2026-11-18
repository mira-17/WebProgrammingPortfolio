using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebProgrammingPortfolio.Models
{
    // A visitor's comment on a blog post (many comments -> one post).
    public class Comment
    {
        public int Id { get; set; }                  // Primary key

        // Foreign key to BlogPost
        public int BlogPostId { get; set; }
        public string AuthorName { get; set; }
        public string Text { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}