using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebProgrammingPortfolio.Models;

namespace WebProgrammingPortfolio.Controllers
{
    public class HomeController : Controller
    {
        // Connection to the database (BlogPosts and Comments tables)
        private BlogDB db = new BlogDB();

        // ================= ASSIGNMENT 1 (Frontend) =================

        // Main page  -> Views/Home/Index.cshtml   (Member 2)
        public ActionResult Index()
        {
            return View();
        }

        // About page -> Views/Home/About.cshtml   (Member 3)
        public ActionResult About()
        {
            return View();
        }

        // Contact page -> Views/Home/Contact.cshtml (Member 4)
        // Nothing is saved to the database, everything is done with JavaScript.
        public ActionResult Contact()
        {
            return View();
        }

        // ================= ASSIGNMENT 2 (Backend) =================

        // ---------- BLOG (Member 5) - only Member 5 edits this part ----------

        // Blog page: the 3 most recent published posts -> Views/Home/Blog.cshtml
        public ActionResult Blog()
        {
            // The 3 newest published posts, newest first
            var recentPosts = db.BlogPosts
                .Where(p => p.IsPublished)
                .OrderByDescending(p => p.PublishedOn)
                .Take(3)
                .ToList();

            return View(recentPosts);
        }

        // All published posts -> Views/Home/Blog_All.cshtml
        public ActionResult Blog_All()
        {
            // All published posts, oldest first
            var allPosts = db.BlogPosts
                .Where(p => p.IsPublished)
                .OrderBy(p => p.PublishedOn)
                .ToList();

            return View(allPosts);
        }

        // Comments of one post -> Views/Home/Show_Comments.cshtml
        public ActionResult Show_Comments(int? id)
        {
            if (id == null) return HttpNotFound();

            var post = db.BlogPosts.Find(id.Value);
            if (post == null || !post.IsPublished) return HttpNotFound();

            var comments = db.Comments
                .Where(c => c.BlogPostId == post.Id)
                .OrderBy(c => c.CreatedOn)
                .ToList();

            ViewBag.Post = post;
            return View(comments);
        }

        // Saves a new comment, then reloads the page so the list shows it
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Show_Comments(int id, string AuthorName, string Text)
        {
            var post = db.BlogPosts.Find(id);
            if (post == null || !post.IsPublished) return HttpNotFound();

            if (!post.CommentAllowed)
            {
                TempData["CommentError"] = "Comments are closed by author.";
                return RedirectToAction("Show_Comments", new { id = id });
            }

            if (string.IsNullOrWhiteSpace(AuthorName) || string.IsNullOrWhiteSpace(Text))
            {
                TempData["CommentError"] = "Please fill in both the author name and the comment.";
                return RedirectToAction("Show_Comments", new { id = id });
            }

            db.Comments.Add(new Comment
            {
                BlogPostId = id,
                AuthorName = AuthorName.Trim(),
                Text = Text.Trim(),
                CreatedOn = DateTime.Now
            });
            db.SaveChanges();

            return RedirectToAction("Show_Comments", new { id = id });
        }

        // ---------- end of the BLOG part ----------

        // ---------- DASHBOARD (Leader) ----------

        // Admin panel with links to Posts, Comments and Main -> Views/Home/AdminPanel.cshtml
        public ActionResult AdminPanel()
        {
            return View();
        }
    }
}