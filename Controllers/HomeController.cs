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

        // Main page -> Views/Home/Index.cshtml (Member 2)
        public ActionResult Index()
        {
            return View();
        }

        // ================= CONTACT PAGE CODE =================

        // GET: Display the contact page
        public ActionResult Contact()
        {
            return View(new contactformviewsModel());
        }

        // POST: Handle form submission
        [HttpPost]
        public ActionResult Contact(contactformviewsModel model)
        {
            if (ModelState.IsValid)
            {
                // Requirement: No database saving, only display a thank you message and current time
                ViewBag.SuccessMessage = $"Thank you! Your message has been received on {DateTime.Now:ddd MMM dd yyyy HH:mm:ss 'GMT'zzz}.";
                return View(new contactformviewsModel()); // Clear the form
            }
            return View(model); // If validation fails, return to the form with errors
        }

        // ================= OTHER CONTROLLER METHODS =================

        // (Leave your other methods like Show_Comments, Blog, etc., down here)

    }
}