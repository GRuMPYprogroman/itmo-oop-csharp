# GRuMPYprogroman

`GRuMPYprogroman` is a multi-project .NET repository that brings together five independent OOP-focused projects developed during the ITMO Object-Oriented Programming course. Instead of a single demo app, this solution showcases several different problem domains: train route simulation, message delivery, a turn-based card battle engine, a file system shell, and a banking backend API.

This repository is strong portfolio material because it shows more than syntax knowledge. It demonstrates architectural thinking, domain modeling, clean separation of responsibilities, testing discipline, and the ability to move from pure business logic to CLI and Web API applications backed by real infrastructure.

## Highlights

- five separate domain models inside one solution;
- practical use of OOP, value objects, result types, and interface-based design;
- multiple design patterns applied in real code: `Decorator`, `Proxy`, `Composite`, `Builder`, `Factory`, `Chain of Responsibility`, `Visitor`;
- both library-style projects and runnable applications;
- automated tests for every lab;
- PostgreSQL-backed API with Docker-based local infrastructure.

## Tech stack

- `C#`
- `.NET 9`
- `ASP.NET Core Web API`
- `PostgreSQL`
- `Npgsql`
- `xUnit`
- `NSubstitute`
- `Docker Compose`
- `GitHub Actions`
- `StyleCop.Analyzers`
- `SourceKit.Analyzers`

## Solution structure

```text
src/
  Lab1/
  Lab2/
  Lab3/
  Lab4.Core/
  Lab4.Presentation/
  Lab5/
tests/
  Lab1.Tests/
  Lab2.Tests/
  Lab3.Tests/
  Lab4.Tests/
  Lab5.Tests/
```

`Lab4` is intentionally split into `Core` and `Presentation` projects, which makes it the clearest example of layered separation inside the solution. Every lab also has its own dedicated test project.

## Projects

### Lab1. Train route simulation

`Lab1` models a train moving through a route composed of different segment types. The implementation includes force-based segments, simple segments, stations with speed constraints, and route-wide validation of movement results.

Core ideas:

- a domain model built around `Train`, `Route`, `Station`, `ForceStretch`, and `SimpleStretch`;
- value-like abstractions for physical parameters such as mass, speed, and time;
- route traversal with explicit success and failure result types;
- validation of both route speed limits and station speed limits.

Why it matters:

- it shows domain modeling instead of trivial CRUD logic;
- it demonstrates how to encode business rules and edge cases in a small but coherent simulation;
- the tests focus on realistic boundary scenarios such as invalid force usage and speed-limit violations.

### Lab2. Message delivery and processing system

`Lab2` implements a message distribution system with users, topics, addressable recipients, logging, archival, notification adapters, and message filtering by priority.

Core ideas:

- messages with priority levels and read-state tracking;
- user recipients, grouped recipients, archival recipients, and notifier recipients;
- decorators and proxies applied to message delivery flow;
- interface-driven abstractions for loggers, notifiers, and addressees.

Patterns used:

- `Decorator` for logging behavior;
- `Proxy` for filtering messages below a minimum severity level;
- `Composite` for recipient groups;
- adapter-like integration points for external notifiers and archivators.

### Lab3. Turn-based card battle engine

`Lab3` is a compact battle engine inspired by collectible card games. It includes creatures, spells, modifiers, a player board, factories, a registry of available entities, and a battle execution flow between two players.

Core ideas:

- extensible entity model for creatures and combat interactions;
- spell and modifier system for changing unit state and behavior;
- factory catalog for creature creation;
- builder-style configuration for composing entities before battle;
- isolated battle execution that clones board state and returns typed outcomes.

Why it stands out:

- it demonstrates a richer and more extensible domain than a typical academic exercise;
- it combines `Factory` and `Builder` in a clean way;
- the test suite includes both focused module tests and an end-to-end battle scenario.

### Lab4. File system shell

`Lab4` is a console shell for interacting with a file system. It supports connecting to a file system provider, browsing directories, printing file contents, and performing common file operations.

Supported features:

- `connect` / `disconnect`;
- directory tree rendering;
- navigation through the tree;
- file content printing;
- copy, move, rename, and delete operations.

Architecture:

- `Lab4.Core` contains commands, handlers, sessions, parsing logic, tree printers, and provider abstractions;
- `Lab4.Presentation` contains the console entry point and output implementation;
- command handling is built with `Chain of Responsibility`;
- tree rendering relies on a dedicated visitor-style traversal model;
- the file system provider abstraction makes the shell extensible beyond a single backend.

### Lab5. Banking backend API

`Lab5` is the most application-oriented project in the repository. It is an `ASP.NET Core` backend for a banking scenario with admin and client sessions, account operations, transaction history, and PostgreSQL persistence.

Implemented functionality:

- login, logout, registration, and session-based access flow;
- separate admin and client behavior;
- account creation and deletion for admin scenarios;
- balance checks, deposits, withdrawals, and operation history for clients;
- cookie-based session handling backed by server-side storage;
- background cleanup of expired sessions via hosted service;
- repository-based PostgreSQL integration using `Npgsql`.

Architecture:

- `core` layer with entities, services, and repository contracts;
- `infrastructure` layer with controllers, DTOs, and PostgreSQL adapters;
- dependency injection configured in `Program.cs`;
- clear separation between HTTP concerns, business logic, and data access.

## Testing and code quality

Each lab has a dedicated test project, and the repository includes both focused unit tests and more scenario-oriented tests:

- `Lab1.Tests` validates route traversal, speed limits, and invalid physics scenarios;
- `Lab2.Tests` covers message status checks, filtering, logging, archiving, and grouped delivery;
- `Lab3.Tests` covers battle flow, builder/factory behavior, modifiers, spells, and a full functional scenario;
- `Lab4.Tests` validates command parsing;
- `Lab5.Tests` verifies banking operations at the service layer.

Code quality is reinforced through:

- centralized package version management;
- strict analyzer configuration;
- `warnings as errors`;
- GitHub Actions for build and test validation.

## Running the solution

### Build and test everything

```powershell
dotnet restore .\Itmo.ObjectOrientedProgramming.slnx
dotnet build .\Itmo.ObjectOrientedProgramming.slnx
dotnet test .\Itmo.ObjectOrientedProgramming.slnx
```

### Run Lab4

```powershell
dotnet run --project .\src\Lab4.Presentation\Lab4.Presentation.csproj
```

Example shell commands:

```text
connect C:\ -m local
tree list -d 2
file show README.md
disconnect
```

### Run Lab5

Start PostgreSQL and pgAdmin:

```powershell
docker compose -f .\src\Lab5\docker\docker-compose.yml up -d
```

Run the API:

```powershell
dotnet run --project .\src\Lab5\Lab5.csproj
```

Default local configuration:

- API: `http://localhost:5131`
- PostgreSQL: `localhost:5433`
- pgAdmin: `http://localhost:8080`
- admin password: `VerySecurePassword`

Connection settings live in `src/Lab5/appsettings.json`.
