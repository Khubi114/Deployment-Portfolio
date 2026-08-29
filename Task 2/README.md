## Folder Structure

```
Task2/
├── README.md                          ← This file
│
└── KhubisWebApp/                             ← ASP.NET Core MVC .NET 8 web app
    ├── KhubisWebApp.csproj
    ├── Program.cs
    ├── appsettings.json
    ├── appsettings.Development.json
    ├── Controllers/
    │   ├── HomeController.cs
    │   └── ConverterController.cs
    ├── Models/
    │   ├── HomeViewModel.cs
    │   ├── ConverterModel.cs
    │   └── ErrorViewModel.cs
    ├── Data/
    │   └── ApplicationDbContext.cs
    ├── Views/
    │   ├── _ViewImports.cshtml
    │   ├── _ViewStart.cshtml
    │   ├── Home/
    │   │   ├── Index.cshtml
    │   │   └── Privacy.cshtml
    │   ├── Converter/
    │   │   └── Index.cshtml
    │   └── Shared/
    │       ├── _Layout.cshtml
    │       ├── _LoginPartial.cshtml
    │       └── Error.cshtml
    ├── Properties/
    │   └── PublishProfiles/
    │       └── KhubisWebApp20260829-ZipDeploy.pubxml
    └── wwwroot/
        ├── css/site.css
        └── js/site.js

### Task 2 — Azure Web App
- Requires: Visual Studio 2022 with ASP.NET and Web Development workload, .NET 8.0 SDK, Azure account.
- Open `KhubisWebApp.csproj` in Visual Studio.
- Run `dotnet ef database update` to create the SQLite database.
- Press F5 to run locally, then use Publish → Azure to deploy.
