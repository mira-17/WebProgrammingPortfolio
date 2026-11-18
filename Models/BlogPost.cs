using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebProgrammingPortfolio.Models
{
    // One blog post. A post has many comments (one-to-many).
    public class BlogPost
    {
        public int Id { get; set; }                  // Primary key
        public string Title { get; set; }
        public string Content { get; set; }
        public string Author { get; set; }
        public DateTime PublishedOn { get; set; }
        public bool IsPublished { get; set; }
        public bool CommentAllowed { get; set; }

        // All the comments of this post (one post -> many comments)
        public virtual ICollection<Comment> Comments { get; set; }
    }
}