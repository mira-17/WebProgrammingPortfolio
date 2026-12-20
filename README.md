# Web Programming Portfolio and Blog

This is a team website built with ASP.NET MVC 5 for the COM5005 Web Programming course at Istanbul Kültür University. It has a portfolio part with a home, about and contact page, and a blog where visitors can read posts and leave comments. An admin panel lets the team manage posts and comments.

## Features

- Home, About and Contact pages, with a contact form
- A blog page that shows the three latest posts, plus a page with all posts
- Comments under each post
- An admin panel with create, edit and delete pages for posts and comments
- A shared layout, so every page has the same header, menu and footer

## Tech

- C# and ASP.NET MVC 5 on .NET Framework
- Entity Framework, with a database that is created and filled with sample posts and comments on first run
- Razor views, HTML, CSS and JavaScript

## My part

I set up the project and the shared layout, built the data models and the database, made the admin panel, and wrote the posts and comments controllers and their pages.

The other pages were built by my teammates Yomna (home page), Huda (about page), Alla (contact page) and Rofida (blog pages).

## Running it locally

1. Open the solution in Visual Studio 2022. You need the "ASP.NET and web development" workload.
2. Build the solution so NuGet restores the packages.
3. Press F5. The database is created on your machine the first time a page uses it.

The project uses the .NET Framework, so it runs on Windows only.

The team's working rules for this project are in [TEAM_NOTES.md](TEAM_NOTES.md).
