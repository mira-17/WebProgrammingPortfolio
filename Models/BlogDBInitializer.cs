using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace WebProgrammingPortfolio.Models
{
    public class BlogDBInitializer : DropCreateDatabaseIfModelChanges<BlogDB> {
        protected override void Seed(BlogDB context) {
            var hello = new BlogPost {
                Title = "Hello, world!",
                Content = "Welcome to my blog. Here I write about web programming, my projects and what I learn at university.",
                Author = "Wisam Elmasry",
                PublishedOn = new DateTime(2026, 10, 11, 11, 0, 0),
                IsPublished = true,
                CommentAllowed = true
            };
            var html = new BlogPost {
                Title = "HTML",
                Content = "HTML is the script of tags.",
                Author = "Khalid_01",
                PublishedOn = new DateTime(2026, 11, 11, 23, 0, 0),
                IsPublished = true,
                CommentAllowed = false
            };
            var css = new BlogPost {
                Title = "CSS",
                Content = "CSS is for styling.",
                Author = "Ali_Ahmed",
                PublishedOn = new DateTime(2026, 11, 11, 23, 30, 0),
                IsPublished = true,
                CommentAllowed = true
            };
            var javascript = new BlogPost {
                Title = "JavaScript",
                Content = "JavaScript is for user Interaction.",
                Author = "Fatma",
                PublishedOn = new DateTime(2026, 9, 11, 9, 30, 0),
                IsPublished = true,
                CommentAllowed = true
            };
            var mvc = new BlogPost
            {
                Title = "ASP.NET MVC 5",
                Content = "ASP.NET MVC 5 is a backend scripting framework.",
                Author = "Lila Hasan",
                PublishedOn = new DateTime(2026, 12, 11, 0, 30, 0),
                IsPublished = false,
                CommentAllowed = false
            };

            context.BlogPosts.Add(hello);
            context.BlogPosts.Add(html);
            context.BlogPosts.Add(css);
            context.BlogPosts.Add(javascript);
            context.BlogPosts.Add(mvc);
            context.SaveChanges();   // after this, every post has its Id

            // ----- Sample comments -----
            context.Comments.Add(new Comment { BlogPostId = css.Id, AuthorName = "W_ELMASRY", Text = "Good Topic", CreatedOn = new DateTime(2026, 11, 16, 12, 0, 0) });
            context.Comments.Add(new Comment { BlogPostId = javascript.Id, AuthorName = "MM", Text = "Bad Post", CreatedOn = new DateTime(2026, 11, 16, 18, 30, 0) });
            context.Comments.Add(new Comment { BlogPostId = javascript.Id, AuthorName = "A_Z", Text = "New technology is appeared", CreatedOn = new DateTime(2026, 11, 16, 21, 15, 0) });
            context.Comments.Add(new Comment { BlogPostId = javascript.Id, AuthorName = "LM", Text = "Perfect :)", CreatedOn = new DateTime(2026, 11, 16, 21, 15, 30) });
            context.SaveChanges();

            base.Seed(context);
        }
    }
}