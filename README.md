# We will rock you (Mission 5)

ASP.NET Core MVC web app for **IS 413 – Mission 5**: a hobby-themed home page (landscape photography) and a **tutoring cost calculator** that uses **jQuery** on the client. Built with **.NET 10**.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (verify with `dotnet --version`)

## Clone or download

If you use Git:

```bash
git clone <your-repo-url>
cd HobbySite
```

If you downloaded a ZIP, extract it and open a terminal in the folder that contains `HobbySite.csproj`.

## Run locally

From the project directory (the folder with `HobbySite.csproj`):

```bash
dotnet restore
dotnet build
dotnet run
```

The console prints a URL (for example `http://localhost:5xxx`). Open that address in a browser.

To run on a specific URL/port:

```bash
dotnet run --urls "http://localhost:5080"
```

## Project structure (high level)

- `Controllers/` — MVC controllers (`Home`, `Calculator`)
- `Views/` — Razor pages for the hobby view and calculator
- `wwwroot/` — static files (CSS, favicon, images, `js/calculator.js`)

## Submitting for class

Publish the repo to **GitHub** (public) and submit the repository link in Learning Suite, per the assignment instructions.
