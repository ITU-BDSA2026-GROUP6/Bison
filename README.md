# Bison 🦬🐦

Bison is a web app for sharing bird observations. You post what you've seen, with a species and an optional photo, and others can comment, suggest another species, or like the post. It was built by Group 6 for the BDSA course at ITU, autumn 2026.

🌐 Live version: https://bdsagroup6bison-gggjgnevdxcaf7et.norwayeast-01.azurewebsites.net/obs

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- *(E2E tests only)* PowerShell (`pwsh`)

## Run the app

```bash
git clone https://github.com/ITU-BDSA2026-GROUP6/Bison.git
cd Bison
dotnet run --project src/Bison.Razor
```

Open http://localhost:5273 in a browser. For HTTPS, use `--launch-profile https` and go to https://localhost:7102.

The database is created and filled with sample data the first time the app starts. You don't need any manual setup.



## Run the tests

```bash
dotnet build
pwsh test/Bison.E2ETests/bin/Debug/net8.0/playwright.ps1 install --with-deps chromium
dotnet test
```

The `pwsh` line installs the browser for the end-to-end tests. You only need it the first time.

## Project structure

```
src/Bison.Domain          Entities and the Dafny-verified taxon filter
src/Bison.Application     Business logic (services, interfaces)
src/Bison.Infrastructure  EF Core, SQLite, migrations, seed data
src/Bison.Razor           Web UI (Razor Pages) and Program.cs
test/                     Unit, integration and Playwright E2E tests
```
