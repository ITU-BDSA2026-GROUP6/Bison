---
title: "Bison Project Report"
subtitle: "ITU BDSA 2026 Group 6"
date: "December 21 2026"
---

| Name                 | Email         | GitHub         |
| -------------------- | ------------- | -------------- |
| Axel Bror Jensen     | Axje@itu.dk   | AxelBrorJensen |
| Bertram Haack Jensen | behj@itu.dk   | bertram-a11y   |
| August Thomsen       | s24721@itu.dk | augustersej123 |
| Mikkel Aagaard       | Ihaa@itu.dk   | ihaa-2409      |
| Vitus Jackson-Holck  | Vitj@itu.dk   | Vitusjh        |


**Source code:**  
https://github.com/ITU-BDSA2026-GROUP6

**Web application URL:**  
https://bdsagroup6bison-gggjgnevdxcaf7et.norwayeast-01.azurewebsites.net/

---

## Table of Contents

1. [Design and architecture](#design-and-architecture)
2. [Process](#process)
3. [Ethics](#ethics)

---

## Design and architecture

### Domain model

Provide an illustration of your domain model. Make sure that it is correct and complete. In case you are using ASP.NET Identity, make sure to illustrate that accordingly.

At the core of our application are the domain models. These models describe the core concepts of our system and represent the database entities used throughout the project. The entities relating to posts are located in the `Posts` directory.

`Post` is an abstract superclass describing the attributes that every post has in common: an ID, text content, and a timestamp of type `DateTime`. Every post must have exactly one author. The subclasses of `Post` are `Observation`, `Comment`, and `Proposal`.

An `Observation` may have at most one picture and may be associated with at most one taxon.

A `Picture` is theoretically associated with exactly one `Observation`. In the current implementation, this relationship is not enforced as a one-to-one association, so a picture may be associated with more than one observation in the code. However, this is not possible through the application. A picture has an identifier and may also have a license.

An `Observation` may have zero or more comments and zero or more proposals.

`Comment` is a subclass of `Post`, and each comment is associated with exactly one observation.

`Proposal` is a subclass of `Post`, and each proposal is associated with exactly one observation. A proposal must include exactly one taxon, but a taxon may be included in multiple proposals.

`Taxon` has an identifier and a vernacular name. A taxon may have multiple child taxa and at most one parent taxon. A root taxon has no parent, while a leaf taxon has no children.

`Like` is not a subclass of `Post` because it does not require text or a timestamp. Each like is associated with exactly one post and exactly one author. Posts may have multiple likes, and authors may have multiple likes. Associating likes with `Post` rather than with a specific subclass means that future subclasses of `Post`, such as comments or proposals, can also be liked without requiring a database migration. Likes are uniquely identified by the composite key of `Author`'s `Id` and the `Post`'s `Id`.

`Author` is a subclass of the imported `Microsoft.AspNetCore.Identity.IdentityUser`. The most important inherited properties for our system are `Id`, `UserName`, `Email`, and `PasswordHash`.

![Domain models class associations](images/DomainUML.png)


### Architecture — In the small

Illustrate the organization of your code base. That is, illustrate which layers exist in your (onion) architecture. Make sure to illustrate which part of your code is residing in which layer.

Our architecture is based on the onion architecture pattern. The `Bison.Domain` project forms the innermost layer and contains the core domain models. The outermost layer is `Bison.Razor`, which contains the user interface. Dependencies point from the outer layers towards the inner layers, and lower layers do not depend on higher layers.

This separation makes infrastructure changes easier. For example, replacing SQLite or Entity Framework Core would primarily require changes in `Bison.Infrastructure`, while the domain and application logic could remain unchanged.

#### Project Dependencies

The project structure is divided into four main layers:

- **Domain:** `Bison.Domain` contains the domain models.
- **Infrastructure:** `Bison.Infrastructure` contains implementation and external service integrations. `PostRepository` implements `IPostRepository`, while `BisonDbContext`, the database migrations, and `DbInitializer` provide Entity Framework Core and SQLite functionality.
- **Application:** `Bison.Application` contains application interfaces and view models. `ObservationService` implements `IObservationService`, while view models provide DTOs for the UI.
- **User interface:** `Bison.Razor` contains the Razor Pages, application startup configuration, and other UI elements such as stylesheets and icons.

`Bison.Application` depends on `Bison.Domain`, because application services and interfaces work with domain models. `Bison.Infrastructure` depends on both `Bison.Application` and `Bison.Domain`. This dependency on `Bison.Application` allows `PostRepository` to implement `IPostRepository`, while the dependency on `Bison.Domain` allows it to query the database for domain entities.

The UI project depends on `Bison.Application` for application contracts and view models. In `Program.cs` the implementations are registered:

- `IPostRepository` is mapped to `PostRepository`.
- `IObservationService` is mapped to `ObservationService`.
- `BisonDbContext` is configured with SQLite.
- `DbInitializer` and the EF Core migrations are used to initialize the database.

The repository interface uses dependency inversion. `ObservationService` depends on `IPostRepository`, rather than on the concrete `PostRepository` class. Because `PostRepository` implements this interface, the substitution principle would allow the application service to use any compatible repository implementation. For the project we used the single `PostRepository`, but a later refactoring might have implemented more Repository patterns.

![Project dependency and references UML diagram without domain models](images/Onion.png)

#### Runtime Flow

The architecture is not linear through dependencies but the principles of onion architecture still hold.

The runtime flow for reading an observation is linear and goes:

`Razor Page --> IObservationService --> ObservationService --> IPostRepository --> PostRepository --> BisonDbContext --> SQLite`

And therefore, relating to the onion structure:

`Bison.Razor --> Bison.Application --> Bison.Infrastructure --> Bison.Domain`

![Onion Runtime](images/onionrun.png)

The test projects are organized by the layer or system behavior they test:

- `Bison.Razor.Tests` contains Razor and application-level tests. It references `Bison.Razor`, and therefore can test the UI and the application behavior it integrates with.
- `Bison.E2ETests` contains Playwright-based end-to-end tests. It exercises the complete application, including the UI, application logic, infrastructure, and database.
- The unit tests should isolate the layer test by replacing dependencies with test implementations.



### Architecture of deployed application

![Deployment Diagram](images/Deployment_Diagram.png){ width=50% }

Bison follows a client-server architecture, where the user interface is accessed through a web browser and requests are processed by a server-side application. The client runs on the user’s device, while the server is deployed to Microsoft Azure App Service under the application name bdsagroup6bison. This separation allows users to access the application without installing Bison or its development tools locally. They only need a browser and an internet connection. The deployment diagram illustrates these two components, their communication over HTTPS, and the server’s connection to the database.

#### Client and Server Communication
The client is responsible for displaying the webpages and allowing users to interact with the application. Users can browse observations, submit new observations, write comments, and propose taxons through links and forms. The browser sends HTTP requests over an encrypted HTTPS connection to the deployed server. For example, opening the public timeline sends a GET request, while submitting a form to create an observation sends a POST request containing the entered information.
The server is an ASP.NET Core application built with Razor Pages. It receives incoming requests, selects the appropriate page handler, and performs the operations required to produce a response. These operations can include validating submitted data, checking whether the user is authenticated, and retrieving or storing information. Razor Pages combines the retrieved data with page templates to generate HTML, which is returned to the browser. The browser then displays the page together with its styles, scripts, and images. Bison therefore uses server-side rendering rather than relying on a separate frontend application to construct the main pages from API responses.

#### Server Structure
Although Bison is divided into several projects, these projects are published and deployed together as one application. Its architecture can therefore be described as a layered monolith. The layers separate responsibilities within the codebase, but they do not represent independently deployed services or separate servers.
The presentation layer, Bison.Razor, contains the Razor Pages, page handlers, and application startup configuration. It handles interactions between the browser and the application. The application layer, Bison.Application, contains services that coordinate application operations and prepare data for display. The domain layer, Bison.Domain, defines the central concepts of the application, including authors, observations, comments, proposals, and taxons. Finally, Bison.Infrastructure implements database access through repositories, Entity Framework Core, and SQLite. This division helps keep webpage handling separate from persistence details and allows different parts of the application to be tested independently.
A typical request passes through several of these components. When a user opens the public timeline, the Razor Page handler requests observations from the application service. The service uses a repository to retrieve the relevant records through Entity Framework Core. The resulting data is prepared for the view and rendered into an HTML response. All database access occurs on the server; the browser does not establish a direct connection to the database.

#### Data Storage and Authentication
Bison uses SQLite to store application data. Unlike a database system running as a separate network service, SQLite stores its database in a file accessed by the server application. Entity Framework Core maps the application’s entities to database tables and handles database queries and updates. The database path is configured through the BISONDBPATH environment variable, with a temporary-directory fallback if this variable is not provided. Consequently, the production configuration must place the file on persistent storage if data is to be retained reliably across hosting changes.
Authentication is handled by ASP.NET Core Identity within the same server application. The Author entity represents both an account and the owner of posts, and Identity data is stored in the same database as the other application data. After login, authentication cookies allow the server to recognize the user on subsequent requests. Ownership is associated with a stable account identifier rather than a username, so changing a username does not disconnect the account from its existing posts.

#### Deployment
Deployment is automated using GitHub Actions. Pushing a version tag beginning with v triggers a workflow that builds the application in Release configuration, publishes the required files, and deploys them to Azure App Service. When Bison starts, it applies database migrations and runs its initialization logic. GitHub Actions supports the deployment process but is not involved in normal user requests. Once deployed, the browser communicates directly with the hosted application, which processes requests and accesses its database.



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

![Sequence diagram of a request from an unauthorized user to the root of Bison.](images/Bison_Sequence.png)

The request *GET /* passes through the ASP.NET Core pipeline. There is no page at */*, so the endpoint in *Program.cs* answers with a redirect (*302 Found*) to */obs*. The browser requests */obs*, and the user is treated as anonymous, since the public timeline is open to everyone. ASP.NET Core creates the Razor Page *PublicModel* and calls its *OnGet* method, which handles GET requests. *PublicModel* asks *ObservationService*, which asks *PostRepository*. The repository queries *BisonDbContext*, which sends a SQL query to SQLite and returns one page of 32 observations. *ObservationService* converts them to view models. The count of observations and the list of taxa are fetched in the same way, so they are only shown as a note in the diagram.


*OnGet* returns the page, and Razor renders *Public.cshtml* inside *_Layout.cshtml*. Because the user is not logged in, the layout shows the *Register* and *Login* links. The server responds with the finished page (*200 OK*), and the browser displays it.

### Own Feature
For week 13 we decided to implement a like and dislike feature. The likes and dislikes are shown under an observation. The feature is only available to authenticated users who are logged in. The likes of a user are also shown on the _About me_ page.

A like or dislike is stored as a *Like* in the domain layer. It belongs to one *Post* and one *Author*, and has a boolean *IsLike* that is true for a like and false for a dislike. In *BisonDbContext* the key of a *Like* is the pair of *PostId* and *AuthorId*, so a user can have at most one reaction on each post.

The buttons are on the observation page (*ObservationDetails.cshtml*), as a form that posts to the handler *OnPostLike* with the value of *IsLike*. The handler reads the id of the logged-in user from the claims. If there is no user, it returns a challenge, so an anonymous user is sent to the login page and nothing is saved. Otherwise it calls *Like* on *IObservationService*, which passes the call on to *PostRepository*. This follows the same layers as the rest of Bison.

The repository looks up the user's existing *Like* for the post. If there is none, it adds a new one. If the user presses the same button again, the *Like* is removed. If the user presses the other button, *IsLike* is changed. Because of this, a user can never both like and dislike the same observation. The counts shown on the buttons are calculated in *ObservationService* when the observation is converted to a view model, by counting the likes with *IsLike* true and false.

The page *About me* shows the likes of the user. They are fetched with the rest of the personal data and listed as *Liked* or *Disliked* followed by the text of the post. When a user deletes the account, their likes are removed.

The feature was developed on its own branch and merged into *main* with a pull request. The *Build and Test* workflow runs on every push and pull request, so the code was built and all tests were run before the change reached *main*. Likes also had to work together with the user data feature: the likes of a user are part of the personal data shown on _About me_ and are removed when the user is forgotten. Deployment to Azure is triggered by a version tag, so the feature reached the running application with the next release.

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

#### Project board 
![Project board right before hand-in](images/project_board.png){ width=50% }

The screenshot shows the project board right before hand-in. The Todo and In progress columns are empty, and all items are in the Done column. No tasks are unresolved, and all required features are implemented. The Done column is long, so the screenshot only shows the top of it.

#### Task distribution
Each week, when a new part of the project was released, our group held a meeting, either in person or online, to distribute the tasks. During these meetings, each member selected a task based on their interests and what they would most enjoy working on. We also tried to keep this process fair. If someone felt that they had selected a particularly enjoyable task several weeks in a row, they would give the other members the opportunity to choose first.
In addition to the assigned project requirements, we created tasks for features and improvements that we wanted to implement ourselves. These tasks were added to the GitHub project board, where members could view the remaining work and select an available task. This allowed members to take on additional responsibilities when they had completed their current work or felt that they could contribute more to the project.


#### GitHub workflow 
Each new task was developed on a separate branch, keeping work in progress isolated from the main branch. Tasks were described in GitHub issues, and the corresponding branches were used to implement the changes before submitting a pull request.
Our approach to pull requests developed throughout the project. Initially, members handled their own pull requests and merged their changes individually. Later, we introduced peer review to give another group member the opportunity to examine the code before it became part of the main branch. The author of a pull request would request a review from another member, who would examine the proposed changes and provide feedback. Once the review was complete and any necessary adjustments had been made, the changes could be merged.

![Flow from issue to merge in main](images/issue_to_merge.png){ width=50% }

The diagram shows the path of a task from issue to merge. A task starts as an issue on the project board. The member who takes it creates a branch from *main* and opens a pull request when the work is ready. The *Build and Test* workflow runs on the pull request. After the checks pass, another member reviews the changes. The pull request is merged into *main* when the review is approved, and the issue is closed.

#### Communication 
Although we did not follow a fixed meeting schedule, we established a routine that we followed throughout most of the project. Our online communication took place through Messenger and Discord. These platforms allowed us to coordinate tasks, ask questions, and discuss problems between meetings.
Whenever we met in person, whether during a planned work session or in connection with a lecture, we would usually agree on the next group meeting or work session. This helped maintain continuity without requiring a rigid schedule. Combined with our online communication, this approach supported a generally smooth workflow and allowed members to stay in contact while working independently.



#### Integration and testing
Failed builds were usually investigated first by the member responsible for the task or by the members working on it together. This allowed the people most familiar with the changes to identify and resolve the problem. If they could not find a solution, other group members were involved to provide additional perspectives and help investigate the cause.
Merge conflicts sometimes occurred when multiple members made changes to overlapping parts of the codebase. In these situations, we coordinated the order in which the branches were merged. Typically, the larger or more time-consuming change was merged first. The member responsible for the other branch would then update their work to match the latest version of the main branch and resolve the remaining conflicts. This approach allowed us to combine the changes while accounting for the modifications that had already been integrated.


#### Reflection
One aspect we would improve in a future project is the organization of our online communication. Most of our day-to-day communication took place through Messenger, which was convenient and worked well for quick questions and informal coordination. However, it was less effective for keeping discussions organized, particularly when several tasks were being discussed at the same time. Important messages could be overlooked, and decisions could become difficult to locate later, occasionally leading to misunderstandings or missed information.
In a future project, we would benefit from separating discussions by topic or task and recording important decisions in the corresponding GitHub issues. This would make it easier to follow the progress of individual tasks and ensure that relevant information remained accessible to everyone.




### How to make Bison work locally


#### Prerequisites

- Git
- .NET 8 SDK

Nothing else needs to be installed.
In particular, no database server is needed, as Bison uses SQLite.

#### Steps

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

#### What you should see

The browser is redirected to `/obs`, the *Public Timeline*.
It shows 32 observations of birds per page, with pagination at the bottom and a drop-down to filter the observations by taxon.
Clicking an author shows that author's timeline, and clicking an observation shows its details, comments and taxon proposals.

To try the features that need an account, such as posting an observation, commenting or changing the username, either:

- log in with the seeded account `edka@itu.dk` and password `123456`, or
- click *Register* and create a new account.
  Since no email service is configured locally, the page shown after registering has a link *Click here to confirm your account*, which must be clicked before logging in.

#### The database

On startup, Bison creates a SQLite database file called `bison.db` in the operating system's temporary directory (`$TMPDIR` on macOS, `/tmp` on Linux and `%TEMP%` on Windows).
It applies all migrations and fills the database with sample authors, taxa and observations.
To start over with a fresh database, stop the application, delete `bison.db` and start it again.
Another location can be used by setting the environment variable `BISONDBPATH` to the path of the database file.

#### Stopping the application

Press `Ctrl+C` in the terminal.


### How to run test suite locally

#### Prerequisites

- .NET 8 SDK
- PowerShell (`pwsh`), which is needed once to install the browser for the end-to-end tests.
  It ships with Windows.
  On macOS it can be installed with `brew install --cask powershell`, and on Linux by following Microsoft's installation guide.

#### Steps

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

### What the tests cover

#### Unit tests

The unit tests (`test/Bison.Razor.Tests`) test single classes in isolation:

- `ObservationServiceTests`: fetching observations by id, by page and by author, and adding and fetching comments and proposals.
- `TaxonFilterTests`: filtering by taxon includes all sub-taxa and excludes parent and unrelated taxa.
- `PictureTests`: only JPEG and PNG uploads are recognised, based on their file signature.
- `ObserveUnitTests`: an anonymous user cannot post an observation.

#### Integration tests

The integration tests (`test/Bison.Razor.Tests`) test several layers together, against an in-memory database or an in-process web server (`WebApplicationFactory`):

- `ObserveIntegrationTests`: an observation with a valid taxon is saved, and one with an unknown taxon is rejected.
- `AuthorIdentityTests`: renaming a user updates the author shown on all of their posts, and migrations keep existing accounts and posts.
- `ForgetMeTests`: the "forget me" feature either anonymises the account and keeps its observations, or deletes them.
- `PublicPageTests`: the public and per-user timelines respond successfully.

#### End-to-end tests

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

We used different LLM models in our project depending on the author of each commit. Members of the group have different models available, so several models assisted in the project.

The LLM models used are as follows: 

GitHub Copilot, powered by an AI assistant using the Copilot SDK in VS Code.

Microsoft Copilot (powered by OpenAI's GPT models), which was made available through ITU.

Claude (Anthropic), used through the Claude app.

... (Hvilke modeller i har brugt. I kan spørge chatten hvad de er.)

LLM use also varies among group members based on their individual coding style. Some may be more effective using different methods for interacting with LLMs.

####  New Features
When beginning development of a new feature, we would first reason about the implementation and begin developing. If we became stuck, we would use an LLM to discuss possible issues in our reasoning and determine how to continue the development. If further problems arose, we would ask for code examples.

As a last effort, an LLM would directly generate a feature based on the previous prompt and discussions. The code examples and generated code were thoroughly read and supervised before the author implemented or adapted the code manually.

The code generated by LLMs was validated by running the project, running tests, manually testing the software, and reviewing code diffs.

####  Debugging
When a bug or problem arose in the code, LLMs were efficient at locating the problem and suggesting possible solutions. However, some solutions only provided a temporary fix when a larger underlying problem caused the original bug.

####  Testing
For testing we used LLMs code generating features more directly. A method we found for using LLMs to generate tests would be to write an example test for what part of the project it was testing. For example writing a single unit test then prompting the LLM to write multiple tests in the style of an initial test. 

We found that prompting LLMs to write multiple test in a single prompt, like prompting to write both unit, integration and E2E tests at the same time would confuse the LLM, causing the following tests to be neither of the test type. E2E might not be real E2E, same for integration, and the unit tests. The generated tests were reviewed and confirmed to pass

The methods mentioned in the New Features section are also relevant here.

####  Miscellaneous
A late addition to the project was the possibility to change the style of the website. The implementation followed the methods described in the New Features section, but the content of `funstyle.css` was entirely written by an LLM. The prompt instructed the LLM to create a new stylesheet in `funstyle.css` that looked like a vintage PC desktop, similar to Windows 95.

####  Problems with LLMs
The use of LLMs sped up development when creating new features and tests. However, we also found that when an LLM made an unnoticed mistake, the issue could remain in the project and appear later. Once the issue had spread, fixing it required significant time and resources. 

For example, some LLMs had difficulty understanding the guidelines we had set for our project's Onion architecture. They would occasionally pull dependencies across several layers, breaking the architecture. Fixing these issues was time consuming, and the time spent refactoring could have been avoided had the code examples or generated code been more thoroughly supervised.

This Onion architecture problem was discovered during code review and corrected through later refactoring.

Overall, LLMs were more helpful than harmful to our project. We learned from mistakes made using LLM generated code, and problems became less frequent as our understanding and supervision improved throughout the project.