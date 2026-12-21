---
title: _Bison_ Project Report
subtitle: ITU BDSA 2026 Group 3
authors:
- Waygal Hashemiar waha@itu.dk github: WayArchitecture
- Rune Jost Jensen rujj@itu.dk github: ThatUrbanGoose
- Emil Kennet Nørgaard enoe@itu.dk github: Limiumium
- Jonas Vinding Svendsen jvsv@itu.dk github: jonasfire1
- Villads Aagaard Kusk vkus@itu.dk github: NondiscriminatoryMeatStick
numbersections: true
---

# Design and Architecture of Bison

## Domain model

The domain model of Bison consists of six main classes: Author, Post,
Observation, Comment, Proposal, and Taxon. Together, these represent the
users, observations, and interactions within the application.

Post is an abstract base class containing properties shared by
Observation, Comment, and Proposal. These include an ID, text,
timestamp, author, and a flag for soft deletion. Using a shared base
class avoids repeating these properties across different types of post.
An Observation represents a recorded observation associated with a
Taxon. Each observation can contain an optional image and license
information. Users can interact with observations by adding comments or
proposing a different taxonomic classification. Comments reference the
observation they belong to, while proposals reference both an
observation and a suggested Taxon.

The Taxon class represents the classification of an observation. Taxons
can reference another Taxon as their ancestor, allowing the application
to represent hierarchical classifications.

The Author class represents a registered user and inherits from ASP.NET
core Identity's IdentityUser. This allows Bison to use the existing
authentication and user management functionality provided by ASP.NET
core identity. Authors are associated with their posts and can be
soft-deleted without immediately removing their records.
![UML class diagram of the Bison domain model.](/images/DomainModel.png)

## Architecture --- In the small
![Onion architecture.](/images/onion architecture.png)

Our project uses onion architecture, and our code is separated into 4
layers, where each layer has no reliance on the outer layers. The
innermost layer is the domain layer which is the core of our project and
where our previously discussed domain model is defined.

The next layer is the repository layer which contains our repositories
and it concerns itself with data persistence and acting as an interface
for interacting with the domain model.

After that comes the service layer that uses the repository layer to
query and update our data. Finally there is the UI layer that contains
our pages and their page models that uses the services, as well as the
main program code that sets up the web API.

## Architecture of deployed application
![Deployment diagram.](/images/Deployment diagram.png)

Bison is a client server application deployed using Microsoft Azure App
Service. Users access the application through their web browsers, which
communicate with the server using HTTPS requests and responses. The
server handles these requests and returns the rendered web pages.

The application uses a SQLite database stored locally within the
deployed application environment rather than on a separate database
server. This setup is sufficient for the current scope of the project,
but it limits scalability. If multiple application instances were
introduced, each could have its own database file, requiring a different
approach to keeping the data consistent.

## User activities
![Use Case diagram.](/images/Use case diagram.png)

Bison allows users to browse and interact with observations of different
species. Posts can be viewed either on the main public page, or from an
individual authors page, and users can filter the listed observations
based on their taxonomic classification.

Users can create an account and log in to access features that require
authentication. Registered users can create observations by providing a
description, selecting a taxon, and optionally upload an image. These
observations are then added to the public page, as well as the users own
page so other users can view them.

All observations can be clicked on to allow users to view comments and
proposals for taxonomic reclassification for the post, and users who are
logged in can also interact with observation by leaving their own
comments or proposals underneath. This allows users to contribute to the
identification and discussion of observed species.

The application also provides functionality for searching particular
authors by name, allowing users to find relevant content. Users can view
author information and their previously submitted posts.

Finally registered users can manage their accounts, including deleting
their accounts when they no longer wish to use the application.

## Sequence of functionality/calls through Bison

the diagram below illustrates how Bison handles a request from an
unauthenticated user visiting the application's root endpoint.

![UML sequence diagram showing how Bison handles a request to
its root endpoint.](/images/SequenceDiagram.png)

The process begins when the user's browser sends an HTTPS GET request to
the root endpoint (/). The server responds with a redirect to /obs,
which displays the public observations page.

The browser then sends another HTTPS GET request to /obs. ASP.NET core
routes this request to the corresponding Razor Page, where the
OnGetAsync method loads the data needed to display the page. The page
retrieves available taxons through the taxon service and observations
through the observation service. These services call the relevant
repositories, which use Entity Framework Core to retrieve data from the
SQLite database. The retrieved entities are converted into DTOs before
being returned to the page model.

Once the data has been retrieved, Razor generates the HTML page
containing the observations. The server returns the HTML in an HTTPS
response, which the browser renders for the user.

## Own Feature

As part of the project, our group was required to design and implement a
feature of our own. We decided to implement an author search feature
that allows users to search for registered authors and view their
previous contributions.
We chose this feature to make it easier for users to find specific
authors without having to browse through individual observations. The
search supports partial usernames, meaning that the user does not need
to know an author's exact username. Matching authors are displayed
alphabetically, and each result links to the author's timeline. If no
authors match the search, the application informs the user.

The feature is implemented using ASP.NET Core Razor Pages. The search
page receives the search term through a GET request and passes it to the
AuthorService, which then calls the AuthorRepository. The repository
uses Entity Framework Core and EF.Functions.Like to search the database
for usernames containing the entered text.
The repository also filters out soft-deleted authors, ensuring that
deleted accounts are not included in the results. The matching authors
are returned as AuthorDTO objects which are then displayed on the search
page.

By following Bison's existing architecture, the feature keeps the user
interface, service logic, and database access separate, making the
functionality easier to maintain and test.

# Process

## Build, test, release, and deployment

to give a better understanding of the development process we have chosen
to show how our workflows work in the event where we build, test and
release our application

![.NET Build and Test](/images/NET Build and test.png)

The workflow is triggered by pushes to the main branch and pull requests
targeting main. It sets up .NET 8, restores dependencies, and builds the
application, The workflow then checks whether the Playwright browser
cache can be restored. If the cache is available, the existing browser
installation can be reused. Otherwise, Chromium is installed. Finally,
the automated tests are executed.

![Build and deploy ASP.Net Core app to Azure Web App -bdsagroup3bison](/images/Build and deploy.png)

The workflow illustrated above runs when a push to main is made or on a
manual trigger through workflow dispatch. The workflow sets up Dotnet 8,
then builds and publishes Bison.Razor. Then, it uploads the deployment
artifact before downloading it again, and it then deploys to Azure.

![Release Bison](/images/Release Bison.png)

The workflow illustrated above sets up Dotnet 8 before restoring
dependencies for Windows, Linux, and macOS (the operating systems).
Then, it builds and tests the application. After the tests, we then
publish the operating systems and zip them to release in a GitHub
release.

## Team work

![Project board](/images/Project board.png)

During the development of our application, our group has had to
implement a variety of features. These features were distributed in
project documents and handed out weekly. Under the guidelines of these
documents, our group has implemented the core functionality of the
majority of the given features. While the main features and
functionalities have been implemented, some minor features and
functionalities have not been implemented entirely as intended.

One of the features missing from the application includes not having
dedicated accounts for the course managers. While the course managers
don't have dedicated accounts, our application does include a register
function where they can register as a new user. Another missing feature
is that our application does not use the given taxonomy list. Since our
application is english based, we felt that using danish taxonomies would
feel out of place.

The application also contains a list of smaller unintended
functionalities. These include things such as, having a phone number
displayed on the about me page despite accounts never using them, not
having users confirm their emails, and uploading an observation with an
invalid image taking you to an empty page with text.

If we were to continue the development of the application, our time
would be focused on fixing these missing features. Here we would focus
on implementing a role-based authorization model, making dedicated users
admins, giving them the ability to moderate the site. we would give the
course managers dedicated admin roles. We would also expand our current
taxonomy list, by inserting on our own, or translating the given
taxonomy list into english.

![Issue workflow](/images/Issue workflow.png)

Whenever a change needs to be made to the Bison application the workflow
follows a similar process.

Initially, a new issue for the change is created. These issues are
written as user stories, and contain both a description of the issue, as
well as the necessary acceptance criteria for the issue to be resolved.
Thereafter, the group assigns one or more group members to handle the
issue. The members proceed to create a new branch, specifically for the
issue, and work on resolving the issue on the dedicated branch. After
working on the solution, the members will then create tests for the
solution if applicable. This ensures that the solution works as
intended, and helps to identify issues if they were to arise later.

When the members finish their solution and the necessary tests, the
members create a pull request. This puts the solution under a inspection
of another member, which can help find issues not identified by the
original members, and help keep the solution to the same standard of
care as the rest of the application. If the request is denied, the
reviewer provides feedback and recommendations at which point the
members rework the solution based on the input and create a new pull
request. This repeats until the request is accepted, where it then gets
merged into the main branch and the issue then gets closed.

This is of course a feature based branching strategy rather than a trunk
based one, and there is a reason we ended up having to do it this way.
We initially tried to use trunk based development, but due to issues
with scheduling and major delays branches, we ended up having to work on
multiple features from different weeks simultaneously.

## How to make Bison work locally

Bison is an ASP.NET Core 8 Razor Pages application. It uses SQLite as
its database system and requires the .NET 8 SDK to run.
These below are steps on how to run the program locally on your PC.

1.  **Cloning the repository**

    Clone the project and navigate to its root directory:

        git clone <repository-url>
        cd <repository-directory> 

2.  **Create the database directory**

    The development configuration stores the database in
    `data/Bison.db`, relative on the repository root. Create this
    directory before starting the application.

    **On Windows PowerShell:**

        New-Item -ItemType Directory -Force data

    **On Linux/Mac:**

        mkdir -p data

3.  **Restore dependencies and start the application**
    Navigate to the Razor project directory:

        cd src/Bison.Razor

    Restore the required NuGet packages:

        dotnet restore

    Build and run the application:

        dotnet run 

    The application is availableat the local address displayed in the
    terminal. The configured launch settings use http://localhost:5273
    and https://localhost:7102.

    Open your browser and navigate to the root address or /obs. The root
    endpoint redirects users to the public observations page.

4.  **Database initialization**

    On startup the application creates the SQLite database if it does
    not already exist. It also calls DbInitializer.Initialize() to
    populate an empty database with default initial data.\
    This includes example users, taxonomic categories, observations,
    comments and proposals. Therefore the public observations should
    display example observations when the application starts with a new
    database. The database is stored locally in data/Bison.db.

5.  **GitHub authentication (optional)** GitHub authentication requires
    an OAuth client ID and client secret. These credentials are not
    included in the repository.If GitHub authentication is required,
    obtain the credentials from the project maintainer and configure
    them using .NET User Secrets from the repository root:

        dotnet user-secrets set "Authentication:GitHub:ClientId" "<client-id>" 
        --project src/Bison.Razor/Bison.Razor.csproj
        dotnet user-secrets set "Authentication:GitHub:ClientSecret" "<client-secret>" 
        --project src/Bison.Razor/Bison.Razor.csproj

    The application can still start without these credentials. However
    the external GitHub authentication provider will not be enabled.

## How to run test suite locally

The project contains two test projects: Bison.Razor.Tests and
PlaywrightTests. They use xUnit and NUnit with Microsoft Playwright.

1.  **Restore and build the project**
    From the repository root, execute:

        dotnet restore
        dotnet build

    These commands restore the required dependencies and compile the
    application and test projects.

2.  **Install the Playwright browser**
    The Playwright tests require Chromium. After building the
    solution,install the browser using the generated Playwright
    installation script.

    **Note: To run the commands below, Powershell 7 must be installed
    and accessible through the system PATH. First open a terminal in the
    project root directory.If an error occurs omit the \"pwsh\" below.**

    **On Windows or Mac, use:** pwsh
    test/PlaywrightTests/bin/Debug/net8.0/playwright.ps1 install
    chromium

    **On Linux, use:** pwsh
    test/PlaywrightTests/bin/Debug/net8.0/playwright.ps1 install
    --with-deps chromium

3.  **Execute the test suite**
    Run all the test projects from the repository root:

        dotnet test --no-build --verbosity normal

    This executes both test projects and displays the results in the
    terminal.

4.  **Description of the tests**

    **Bison.Razor.Tests (xUnit)**
    This test project contains units tests, integration tests and
    application-level tests.
    **Service unit tests** verify the business logic for
    observations,comments proposals,authors and other application
    functionality.They test both valid and invalid inputs.
    **Repository integration tests** verify database operations,
    including creating, retrieving, and searching for
    authors,observations,comments,proposals and taxonomic categories.
    **Page model tests** verify functionality such as author searching
    and pagination, including handling invalid page numbers.
    **Authentication and navigation tests** verify that application
    endpoints behave correctly for authenticated and unauthenticated
    users.
    **Razor end-to-end tests** verify that
    observations,comments,proposals,images and other information are
    correctly displayed in the rendered pages.
    **PlaywrightTests (NUnit and Playwright)** This test project
    contains browser-based end-to-end tests.They interact with the
    application through a real browser and verify complete user
    workflows. The tests cover:

    - User registration,login and logout.

    - Prevention of login with invalid credentials.

    - Creating observations and uploading pictures.

    - Creating comments and taxonomic proposals.

    - User account deletion and the option to keep existing posts.

5.  **Test database and authentication**
    The tests use isolated in-memory SQLite databases instead of the
    applications local database file.This ensures that tests data does
    not modify the database used when running Bison locally. The
    integration tests also use test authentication configurations where
    needed, so they do not require actual GitHub OAuth credentials.

    The playwright tests initialize their own test database and use
    separate test data for their browser based scenarios.

# Ethics

## License

We have chosen to use the Unlicense. While we have chosen the Unlicense,
we will note that we are using a third-party library from SixLabors, and
said library is protected by the Apache 2.0 license. Due to this fact,
we have added files called \"THIRD-PARTY-NOTICES\" to the project, which
explain what said third party libraries are protected under.

## LLMs, ChatGPT, CoPilot, and others

During the duration of the project, LLMs have occasionally been used to
support the development of the project. The LLMs that have been used
include the likes of ChatGPT, Copilot, and Claude.

The models have been used in various ways during development. These
include helping with understanding course material, providing overviews
of existing code, and helping with debugging. They were also used to
recommend libraries, specifically in the case of image conversion.
Lastly, the models were also rarely used to generate code. An example of
this can be seen with the TestAuthenticationHandler, where the model was
used to override the HandleAuthenticationAsync method.

When using the models to write code, it was important to validate the
quality of the generated code. This was done by manually testing the
application, creating and running automated tests, or in some cases
both. The generated code was also modified if it was not behaving as
expected, or if it did not fit the existing project architecture.

Overall, the models and their responses were generally helpful. However,
when generating code or helping with debugging, the models responses
would occasionally be inaccurate. This sometimes resulted in a more
trial and error approach, where more time had to be used to validate the
quality of the generated code.

Despite the occasional inaccuracies, the use of LLMs primarily sped up
the development process.
