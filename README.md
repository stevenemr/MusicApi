# C# and Dotnet Learning Project - MusicApi

Learning project for C# and Dotnet, for the school subject OOSE. This project contains an API about Music: artists and their songs.

## Folders and Files

- `Controllers/`: Contains classes with public methods that are made available as HTTP endpoints.
- `Models/`: Contains all model classes. Models contain properties that a object has (e.g. Artist has `Id`, `Firstname`, `Lastname` and a `DateOfBirth`).
- `Services/`: Contains all service classes. Services have functions for the model, mostly for CRUD actions.
- `Program.cs`: Configures the services and HTTP requests of the app and manages application configuration.
- `MusicApi.csproj`: Configuration metadata of the application.
- `MusicApi.http`: Contains configuration to test REST API's in VS Code.

## Guide

I'm learning through the following guide: <https://learn.microsoft.com/nl-nl/training/modules/build-web-api-aspnet-core/>.

## AI Usage

While developing this project, I may use AI for some of the code. This is mostly done to learn the language. Note that I understand and can reproduce all code generated during this course.

For more information, check [AGENTS.md](AGENTS.md).
