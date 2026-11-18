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
            // TODO (Member 5): get the 3 newest published posts and send them to the view
            return View();
        }

        // All published posts -> Views/Home/Blog_All.cshtml
        public ActionResult Blog_All()
        {
            // TODO (Member 5): get all published posts (oldest first) and send them to the view
            return View();
        }

        // Comments of one post -> Views/Home/Show_Comments.cshtml
        public ActionResult Show_Comments(int? id)
        {
            // TODO (Member 5): find the post, get its comments and send them to the view
            //                  (+ add an [HttpPost] Show_Comments action to save a new comment)
            return View();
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