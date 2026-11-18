# WebProgrammingPortfolio

# Web Programming Portfolio – Assignment 1 & 2 (COM5005)

ASP.NET MVC 5 (.NET Framework) website: course portfolio (Assignment 1, frontend)
and blog + dashboard (Assignment 2, backend).

**Deadline:** Sunday 22 November 2026, 23:55. The leader submits one zip/rar on CATS.

## Who does what

| Part | Owner | Your files (edit only these) |
|---|---|---|
| Layout, setup, IKU CATS link, models & database, Dashboard | Leader | `Views/Shared/_Layout.cshtml`, `Content/Site.css`, `Models/*`, `Views/Home/AdminPanel.cshtml`, `Controllers/PostsController.cs`, `Controllers/CommentsController.cs`, `Views/Posts/*`, `Views/Comments/*` |
| Main page | Member 2 | `Views/Home/Index.cshtml`, `Content/main.css` |
| About page | Member 3 | `Views/Home/About.cshtml`, `Content/about.css` |
| Contact page | Member 4 | `Views/Home/Contact.cshtml`, `Content/contact.css` |
| Blog (recent 3, all posts, comments) | Member 5 | `Views/Home/Blog.cshtml`, `Views/Home/Blog_All.cshtml`, `Views/Home/Show_Comments.cshtml`, `Content/blog.css`, and only the BLOG part of `Controllers/HomeController.cs` |

## Rules

1. Always **Git → Pull** before you start working.
2. Only edit your own files (table above). Need a change in someone else's file? Ask them.
3. Your page goes inside the layout automatically. Don't add `<html>`, `<head>`, `<body>`, the header, the menu or the footer to your page; only write the page content.
4. Put all your CSS in your own CSS file. It is already linked to the site (BundleConfig.cs).
5. Use only what we learned in the labs and lectures (HTML, CSS, JavaScript, Razor, HTML Helpers).
6. Animated button: give your button `class="btn"` (blue → green on hover, already in Site.css).
7. Commit with a clear message (e.g. "Contact form validation"), then **Push**.

## First time

1. Clone the repo in Visual Studio 2022 (needs the "ASP.NET and web development" workload).
2. **Build → Rebuild Solution** (downloads the packages), then **F5** to run.
3. The database is created automatically on your laptop (with sample posts and comments) the first time a page uses it. No commands needed.
4. Mac users: the project can't run on macOS. Write your page as a normal HTML file to test it, then copy the content into your .cshtml file.
