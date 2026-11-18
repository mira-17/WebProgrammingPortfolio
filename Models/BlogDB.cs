namespace WebProgrammingPortfolio.Models
{
    using System;
    using System.Data.Entity;
    using System.Linq;

    // Connects the model classes to the database (like MusicStoreDB in Lab 08).
    // Entity Framework creates the BlogPosts and Comments tables from these DbSets.
    public class BlogDB : DbContext
    {
        public BlogDB(): base("name=BlogDB") {}
        public virtual DbSet<BlogPost> BlogPosts { get; set; }
        public virtual DbSet<Comment> Comments { get; set; }
    }
}