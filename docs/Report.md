## Design and architecture

### Domain model

Provide an illustration of your domain model. Make sure that it is correct and complete. In case you are using ASP.NET Identity, make sure to illustrate that accordingly.

### Architecture — In the small

Illustrate the organization of your code base. That is, illustrate which layers exist in your (onion) architecture. Make sure to illustrate which part of your code is residing in which layer.

### Architecture of deployed application

Illustrate the architecture of your deployed application. Remember, you developed a client-server application. Illustrate the server component and to where it is deployed, illustrate a client component, and show how these communicate with each other.

### User activities

Illustrate typical scenarios of a user journey through your Bison application. That is, start illustrating the first page that is presented to a non-authorized user, illustrate what a non-authorized user can do with your Bison application, and finally illustrate what a user can do after authentication.

Make sure that the illustrations are in line with the actual behavior of your application.

### Sequence of functionality/calls through Bison

With a UML sequence diagram, illustrate the flow of messages and data through your Bison application. Start with an HTTP request that is sent by an unauthorized user to the root endpoint of your application and end with the completely rendered web page that is returned to the user.

Make sure that your illustration is complete. That is, likely for many of you there will be different kinds of "calls" and responses. Some HTTP calls and responses, some calls and responses in C# and likely some more. (Note the previous sentence is vague on purpose. I want that you create a complete illustration.)

### Own Feature

Describe which feature you chose to implement in week 13, and how you implemented it. Focus on the interactions with other features, and use it to demonstrate your development process and CI/CD scripts.

---

## Process

### Build, test, release, and deployment

Illustrate with a UML activity diagram how your Bison applications are built, tested, released, and deployed. That is, illustrate the flow of activities in your respective GitHub Actions workflows.

Describe the illustration briefly, i.e., how your application is built, tested, released, and deployed.

### Team work

Show a screenshot of your project board right before hand-in. Briefly describe which tasks are still unresolved, i.e., which features are missing from your applications or which functionality is incomplete.

Briefly describe and illustrate the flow of activities that happen from the new creation of an issue (task description), over development, etc. until a feature is finally merged into the main branch of your repository.

### How to make Bison work locally

There has to be some documentation on how to come from cloning your project to a running system. That is, all examiners have to know precisely what to do in which order. Likely, it is best to describe how we clone your project, which commands we have to execute, and what we are supposed to see then.

### How to run test suite locally

## How to run the test suites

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

State which software license you chose for your application.

### LLMs, ChatGPT, CoPilot, and others

State which LLM(s) were used during development of your project. In case you were not using any, just state so. In case you were using an LLM to support your development, briefly describe when and how it was applied. In particular, describe how you validated the generated code. Reflect in writing to which degree the responses of the LLM were helpful. Discuss briefly if application of LLMs sped up your development or if the contrary was the case.
