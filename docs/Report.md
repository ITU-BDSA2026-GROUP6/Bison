# _Bison_ Project Report

### ITU BDSA 2026 Group 6

| Name                 | Email         | GitHub         |
| -------------------- | ------------- | -------------- |
| Axel Bror Jensen     | Axje@itu.dk   | AxelBrorJensen |
| Bertram Haack Jensen | behj@itu.dk   | bertram-a11y   |
| August Thomsen       | s24721@itu.dk | augustersej123 |
| Mikkel Aagaard       | Ihaa@itu.dk   | ihaa-2409      |
| Vitus Jackson-Holck  | Vitj@itu.dk   | Vitusjh        |

**Date:** December 16, 2026  
**Group:** 6

**Source code:**  
https://github.com/ITU-BDSA2026-GROUP6

**Web application URL:**  
https://bdsagroup6bison-gggjgnevdxcaf7et.norwayeast-01.azurewebsites.net/

---

## Table of Contents

1. [Design & Architecture](#design--architecture)
2. [Process](#process)
3. [Ethics](#ethics)

---

## Design and architecture

### Domain model

Provide an illustration of your domain model. Make sure that it is correct and complete. In case you are using ASP.NET Identity, make sure to illustrate that accordingly.

![Domain models class assotiations](images/DomainUML.png)


### Architecture — In the small

Illustrate the organization of your code base. That is, illustrate which layers exist in your (onion) architecture. Make sure to illustrate which part of your code is residing in which layer.

![Prejct dependency and reference UML diagram without domain models](images/OnionOrg.png)


There is differnece between runtime flow and general structure:

runtime flow goes (diagram 2)

![Onion Runtime](images/OnionRuntime.png)

razor --> application --> infrastrucutre --> domain

while the reference dependencies are different and match diagram 1

### Architecture of deployed application

Illustrate the architecture of your deployed application. Remember, you developed a client-server application. Illustrate the server component and to where it is deployed, illustrate a client component, and show how these communicate with each other.

### User activities

A non logged in user who opens Bison is redirected from `/` to the public timeline (`/obs`). 
Here they can browse observations (32 per page), filter by taxon, open an author's timeline, and open an observation to read its picture, taxon, proposals and comments.
Liking an observation or clicking *New Observation* sends them to the login page.
New users register, confirm their account via a link, and log in, either locally or with GitHub.

Once authenticated, the user can post observations with an optional taxon and picture, like or dislike observations, propose taxa and comment.
From there, *Forget me* deletes the account and signs the user out; they can choose to keep their observations anonymously.

![User journey](images/User_activity.png)


### Sequence of functionality/calls through Bison

The sequence diagram in this section shows what happens when an unauthorized user opens the root of Bison. The user and the server communicate with HTTP, the objects in the application call each other with C# methods, and Entity Framework Core sends SQL to the SQLite database. Solid arrows are calls and dashed arrows are returns.

![Sequence diagram of a request from an unauthorized user to the root of Bison.](images/bison_sequence_uml.png)

The request *GET /* passes through the ASP.NET Core pipeline. There is no page at */*, so the endpoint in *Program.cs* answers with a redirect (*302 Found*) to */obs*. The browser requests */obs*, and the user is treated as anonymous, since the public timeline is open to everyone. ASP.NET Core creates the Razor Page *PublicModel* and calls its *OnGet* method, which handles GET requests. *PublicModel* asks *ObservationService*, which asks *PostRepository*. The repository queries *BisonDbContext*, which sends a SQL query to SQLite and returns one page of 32 observations. *ObservationService* converts them to view models. The count of observations and the list of taxa are fetched in the same way, so they are only shown as a note in the diagram.


*OnGet* returns the page, and Razor renders *Public.cshtml* inside *_Layout.cshtml*. Because the user is not logged in, the layout shows the *Register* and *Login* links. The server responds with the finished page (*200 OK*), and the browser displays it.

### Own Feature
For week 13 we decided to implement a like and dislike feature. The likes and dislikes are shown under an observation. The feature is only available to authenticated users who are logged in. The likes of a user are also shown on the _About me_ page.

A like or dislike is stored as a *Like* in the domain layer. It belongs to one *Post* and one *Author*, and has a boolean *IsLike* that is true for a like and false for a dislike. In *BisonDbContext* the key of a *Like* is the pair of *PostId* and *AuthorId*, so a user can have at most one reaction on each post.

The buttons are on the observation page (*ObservationDetails.cshtml*), as a form that posts to the handler *OnPostLike* with the value of *IsLike*. The handler reads the id of the logged-in user from the claims. If there is no user, it returns a challenge, so an anonymous user is sent to the login page and nothing is saved. Otherwise it calls *Like* on *IObservationService*, which passes the call on to *PostRepository*. This follows the same layers as the rest of Bison.

The repository looks up the user's existing *Like* for the post. If there is none, it adds a new one. If the user presses the same button again, the *Like* is removed. If the user presses the other button, *IsLike* is changed. Because of this, a user can never both like and dislike the same observation. The counts shown on the buttons are calculated in *ObservationService* when the observation is converted to a view model, by counting the likes with *IsLike* true and false.

The page *About me* shows the likes of the user. They are fetched with the rest of the personal data and listed as *Liked* or *Disliked* followed by the text of the post. When a user deletes the account, their likes are removed.

We chose this solution since we saw it as a natural stepping stone for the site.

---

## Process

### Build, test, release, and deployment

![Build and Test workflow](images/build_and_test_activity.png){ width=50% }
![Release workflow](images/release_activity.png){ width=50% }
![Deploy workflow](images/deploy_activity.png){ width=50% }

Bison uses three GitHub Actions workflows, shown in the diagrams above.

**Build and Test** runs on every push and pull request.
It builds the solution and runs all unit, integration and end-to-end tests, so a change is only merged into `main` when every test passes.

**Release** runs when a tag starting with `v` is pushed.
It builds and tests the solution again, and if the tests pass, it publishes Bison for Windows, Linux and macOS and attaches the three zip files to a new GitHub Release.

**Deploy** also runs when a `v` tag is pushed.
It builds and publishes the web application and deploys it to our Azure Web App.
It runs at the same time as Release and does not wait for its tests.

### Team work

Show a screenshot of your project board right before hand-in. Briefly describe which tasks are still unresolved, i.e., which features are missing from your applications or which functionality is incomplete.

Briefly describe and illustrate the flow of activities that happen from the new creation of an issue (task description), over development, etc. until a feature is finally merged into the main branch of your repository.

### How to make Bison work locally


### Prerequisites

- Git
- .NET 8 SDK

Nothing else needs to be installed.
In particular, no database server is needed, as Bison uses SQLite.

### Steps

1. Clone the repository and enter it:

   ```bash
   git clone https://github.com/ITU-BDSA2026-GROUP6/Bison.git
   cd Bison
   ```

2. Build and start the application:

   ```bash
   dotnet run --project src/Bison.Razor
   ```

   The first run restores NuGet packages and builds the solution, which can take a minute.
   The console prints a lot of database log output while the database is created.
   The application is ready when the console shows:

   ```
   Now listening on: http://localhost:5273
   Application started. Press Ctrl+C to shut down.
   ```

3. Open <http://localhost:5273> in a browser.

### What you should see

The browser is redirected to `/obs`, the *Public Timeline*.
It shows 32 observations of birds per page, with pagination at the bottom and a drop-down to filter the observations by taxon.
Clicking an author shows that author's timeline, and clicking an observation shows its details, comments and taxon proposals.

To try the features that need an account, such as posting an observation, commenting or changing the username, either:

- log in with the seeded account `edka@itu.dk` and password `123456`, or
- click *Register* and create a new account.
  Since no email service is configured locally, the page shown after registering has a link *Click here to confirm your account*, which must be clicked before logging in.

### The database

On startup, Bison creates a SQLite database file called `bison.db` in the operating system's temporary directory (`$TMPDIR` on macOS, `/tmp` on Linux and `%TEMP%` on Windows).
It applies all migrations and fills the database with sample authors, taxa and observations.
To start over with a fresh database, stop the application, delete `bison.db` and start it again.
Another location can be used by setting the environment variable `BISONDBPATH` to the path of the database file.

### Stopping the application

Press `Ctrl+C` in the terminal.


### How to run test suite locally

### Prerequisites

- .NET 8 SDK
- PowerShell (`pwsh`), which is needed once to install the browser for the end-to-end tests.
  It ships with Windows.
  On macOS it can be installed with `brew install --cask powershell`, and on Linux by following Microsoft's installation guide.

### Steps

All commands are run from the root of the repository.

1. Build the solution. This also restores all NuGet packages:

   ```bash
   dotnet build
   ```

2. Install the Chromium browser used by Playwright for the end-to-end tests. This is only needed once:

   ```bash
   pwsh test/Bison.E2ETests/bin/Debug/net8.0/playwright.ps1 install --with-deps chromium
   ```

3. Run all test suites:

   ```bash
   dotnet test
   ```

A single suite can be run with `dotnet test test/Bison.Razor.Tests` or `dotnet test test/Bison.E2ETests`.
To watch the end-to-end tests in a visible browser window, run `HEADED=1 dotnet test test/Bison.E2ETests`.

No database setup is needed.
The unit and integration tests use in-memory databases.
The end-to-end tests create their own temporary SQLite database, seed it, start the application on a free port, and delete the database again when they finish.
The same steps are run automatically by our GitHub Actions workflow (`build_and_test.yml`) on every push and pull request.

## What the tests cover

### Unit tests

The unit tests (`test/Bison.Razor.Tests`) test single classes in isolation:

- `ObservationServiceTests`: fetching observations by id, by page and by author, and adding and fetching comments and proposals.
- `TaxonFilterTests`: filtering by taxon includes all sub-taxa and excludes parent and unrelated taxa.
- `PictureTests`: only JPEG and PNG uploads are recognised, based on their file signature.
- `ObserveUnitTests`: an anonymous user cannot post an observation.

### Integration tests

The integration tests (`test/Bison.Razor.Tests`) test several layers together, against an in-memory database or an in-process web server (`WebApplicationFactory`):

- `ObserveIntegrationTests`: an observation with a valid taxon is saved, and one with an unknown taxon is rejected.
- `AuthorIdentityTests`: renaming a user updates the author shown on all of their posts, and migrations keep existing accounts and posts.
- `ForgetMeTests`: the "forget me" feature either anonymises the account and keeps its observations, or deletes them.
- `PublicPageTests`: the public and per-user timelines respond successfully.

### End-to-end tests

The end-to-end tests (`test/Bison.E2ETests`) use Playwright to drive a real Chromium browser against the running application:

- `AuthTests`: registration, login, logout, a wrong password, and anonymous users being redirected to the login page and returned to the page they asked for afterwards.
- `ObserveTests`: creating an observation, with and without a picture, and seeing it on the timelines, as well as validation errors for a missing licence or an empty message.
- `ObservationDetailsTests`: opening an observation, commenting, proposing a taxon, and anonymous users not being able to do either.
- `AccountTests`: changing the username updates it across the site, and a username that is already taken is rejected.
- `TimelineTests`: pagination, the taxon filter staying applied across pages, and filtering a timeline by author.

In total the suites contain 27 unit and integration tests and 21 end-to-end tests, all of which pass.

## Ethics

### License

For the project we decided to use the MIT license, as it is a simple, versatile and easy to understand license. 

### LLMs, ChatGPT, CoPilot, and others

State which LLM(s) were used during development of your project. In case you were not using any, just state so. In case you were using an LLM to support your development, briefly describe when and how it was applied. In particular, describe how you validated the generated code. Reflect in writing to which degree the responses of the LLM were helpful. Discuss briefly if application of LLMs sped up your development or if the contrary was the case.
