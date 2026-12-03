# Deep Current Studio Website
![.Net](https://img.shields.io/badge/.NET-%235C2D91.svg?style=for-the-badge&logo=.net&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?logo=microsoft-sql-server)
![C#](https://img.shields.io/badge/C%23-239120?logo=c-sharp)
![Discord](https://img.shields.io/badge/Discord-%235865F2.svg?style=for-the-badge&logo=discord&logoColor=white)
![Steam](https://img.shields.io/badge/steam-%23000000.svg?style=for-the-badge&logo=steam&logoColor=white)
![GitHub](https://badgen.net/badge/icon/github?icon=github&label)

<img width="1900" height="842" alt="Screenshot 2026-12-03 103021" src="https://github.com/user-attachments/assets/016c53f1-19e3-4c1a-a7ad-957a2b4c67ad" />

This repository serve's to create the official website for **Deep Current Studio**'s and their first game title: **Disaster Response Force**. The goal is to build a professional
    and robust product that will allow the studio to showcase their game portfolio while also providing updates to their fans and followers


## Features

- **Game showcase.** Game pages show the title, artwork, description, price, platforms, player count and system requirements, pulled from the Steam store and saved in the database as a backup. The Games tab goes straight to the game page when there is only one game, and shows a list when there are several.
- **Blog fed from Discord.** The team writes posts in a private Discord channel. The site reads the channel with a bot and publishes each message that starts with `Title:`.
- **Accounts and roles.** Visitors can register and sign in. There are two roles, `User` and `Admin`.
- **Comments.** Signed-in users can comment on blog posts and edit or delete their own comments. Admins can delete any comment.
- **Admin tools.** Admins can add, edit and delete games and give or remove the Admin role from other users.
- **Responsive design.** Bootstrap layout with a navbar that collapses on small screens.

## Tech stack

| Area | Technology |
|---|---|
| Framework | ASP.NET Core MVC (C#) |
| Database | SQL Server (LocalDB for development) with Entity Framework Core migrations |
| Login | ASP.NET Core Identity with cookie authentication |
| Front end | Razor views, Bootstrap 5 |
| External services | Steam store API (game details), Discord bot (blog posts) |

## Getting started

### Prerequisites

- Windows with [Visual Studio](https://visualstudio.microsoft.com/) 2026 or later, with the **ASP.NET and web development** workload
- The .NET SDK version named in `DCSProject/DCSProject.csproj` (`TargetFramework`)
- SQL Server Express LocalDB (included with the Visual Studio workload, or add it with the Visual Studio Installer)

### Set up

1. Clone the repository and open `DCSProject.slnx` in Visual Studio.
2. Restore NuGet packages (**Build > Rebuild Solution**).
3. Add your private settings with **right-click the DCSProject project > Manage User Secrets** (they are never committed):

   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=DCSProject;Trusted_Connection=True;TrustServerCertificate=True"
     },
     "SeedAdmin": {
       "Email": "your-admin@example.com",
       "Password": "ChooseAStrongPassword1"
     },
     "Discord": {
       "BotToken": "optional - see docs/DISCORD.md",
       "ChannelId": "optional - see docs/DISCORD.md"
     }
   }
   ```

   Only `ConnectionStrings` is required to run the site. `SeedAdmin` creates your first Admin account, and `Discord` turns on the blog feed. Without it the Blog page shows the posts already saved.
4. Create the database from the migrations. In **Tools > NuGet Package Manager > Package Manager Console**:

   ```
   Update-Database
   ```
5. Run the site

## Documentation

Detailed guides are in the [`docs`](docs) folder.

| Guide | What it covers |
|---|---|
| [DATABASE.md](DCSProject/docs/DATABASE.md) | Schema, relationships, migrations, connection string setup, troubleshooting |
| [AUTH.md](DCSProject/docs/UserAccounts.md) | Login system, roles, creating the first Admin, protecting pages, Azure notes |
| [DISCORD.md](DCSProject/docs/Discord.md) | Creating the Discord bot, how to write a post, troubleshooting |

## Roles and permissions

| Action | Signed out | User | Admin |
|---|---|---|---|
| View games, blog posts and comments | Yes | Yes | Yes |
| Write a comment | No | Yes | Yes |
| Edit or delete own comment | No | Yes | Yes |
| Delete any comment | No | No | Yes |
| Add, edit or delete games | No | No | Yes |
| Manage Admins | No | No | Yes |

New accounts always get the `User` role. The first Admin is created from User Secrets, and Admins can promote others from the **Manage Users** page.

## Project structure

```
DCSProject/
├── DCSProject.slnx
├── docs/                      Setup and feature guides
└── DCSProject/                The web project
    ├── Controllers/           Games, Blog, Comments, Account, Users, Home
    ├── Data/                  DcsDb (database context)
    ├── Migrations/            Database migrations
    ├── Models/                Entities and form view models
    ├── Services/              SteamService, GameService, DiscordService, BlogService, AdminSeeder
    ├── Views/                 Razor views
    └── wwwroot/               CSS, JavaScript, static files
```

## How the main pieces work

- **Games.** `GameService` reads games from the database and asks Steam again when the saved copy is over an hour old. If Steam is down the saved copy is shown.
- **Blog.** `BlogService` checks the private Discord channel at most every 5 minutes. Editing or deleting a Discord message updates or removes the post. If Discord fails, nothing is changed.
- **Time.** Times are stored in UTC and shown in each visitor's own time zone.

## Security

- Secrets (connection string, Admin password, Discord token) live in User Secrets or environment variables and are never committed.
- Passwords are hashed by ASP.NET Identity. Accounts lock for 15 minutes after 5 wrong passwords.
- Permissions are checked on the server for every protected action, not only by hiding buttons.
- Forms use anti-forgery tokens, changes use POST only, and user-written text is HTML-encoded.
- Not included yet: email confirmation, password reset, and limits on how fast comments can be posted.

## Roadmap
- Style the project to client specifications
- Email confirmation and password reset
- Spam limits and reporting for comments
- Images in blog posts
- Deployment to Azure

## Team
- Anthony Brunner
  <a href="https://github.com/AnthonyBrunner">
    <img src="https://img.shields.io/badge/github-%23121011.svg?style=for-the-badge&logo=github&logoColor=white"
         width="70" height="20" />
  </a>
  <a href="https://www.linkedin.com/in/anthony-b-2a9669197/">
    <img src="https://cdn.jsdelivr.net/gh/devicons/devicon/icons/linkedin/linkedin-original.svg"
         width="20" height="20" />
  </a>

- Zane Marcoe
  <a href="https://github.com/InZaney">
    <img src="https://img.shields.io/badge/github-%23121011.svg?style=for-the-badge&logo=github&logoColor=white"
         width="70" height="20" />
  </a>
