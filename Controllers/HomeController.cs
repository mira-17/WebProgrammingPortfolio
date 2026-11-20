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
        private BlogDB db = new BlogDB();

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            return View();
        }

        public ActionResult Contact()
        {
            return View(new contactformviewsModel());
        }

        [HttpPost]
        public ActionResult Contact(contactformviewsModel model)
        {
            if (ModelState.IsValid)
            {
                ViewBag.SuccessMessage = $"Thank you! Your message has been received on {DateTime.Now:ddd MMM dd yyyy HH:mm:ss 'GMT'zzz}.";
                return View(new contactformviewsModel()); 
            }
            return View(model);
        }

        public ActionResult Blog()
        {
            var recentPosts = db.BlogPosts
                .Where(p => p.IsPublished)
                .OrderByDescending(p => p.PublishedOn)
                .Take(3)
                .ToList();

            return View(recentPosts);
        }

        public ActionResult Blog_All()
        {
            var allPosts = db.BlogPosts
                .Where(p => p.IsPublished)
                .OrderBy(p => p.PublishedOn)
                .ToList();

            return View(allPosts);
        }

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

        public ActionResult AdminPanel()
        {
            return View();
        }
    }
}