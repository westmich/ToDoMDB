# ToDoMDB Demo Application

A full-stack to-do list demo built with ASP.NET Core 9 Web API, MongoDB, and Angular 18.

## Prerequisites

- [.NET SDK 9.0](https://dotnet.microsoft.com/download)
- [Node.js 18+](https://nodejs.org/) and npm
- [Angular CLI](https://angular.dev/tools/cli) (installed automatically by npm scripts)
- A running MongoDB instance (default connection string is `mongodb://localhost:27017` in `appsettings.Development.json`).

## Running the projects

### Backend only (Swagger UI)

```powershell
cd C:\Users\Steve\repos\ToDoMDB
npm run -w todo-client build  # optional: ensures client assets are up to date
code .
```

In VS Code:

1. Open the **Run and Debug** view and choose **ToDo API (Swagger)**, or run the task **run api** from the command palette.
2. The API starts with `dotnet watch run` and auto-opens Swagger at `https://localhost:7270/swagger` (HTTP available at `http://localhost:5075/swagger`).
3. Use Swagger to exercise the API endpoints. The database seeds sample data at startup; POST `/api/demo/reset` reloads the demo data.

### Frontend only (Angular dev server)

```powershell
cd C:\Users\Steve\repos\ToDoMDB\todo-client
npm install
npm start
```

Angular serves the client at `http://localhost:4200`. The app expects the API to be reachable at `https://localhost:7270` (or configure the proxy inside `src/environments`).

You can also start the **Angular Client** launch configuration or the **run client** task in VS Code to open the dev server and browser automatically.

### Full stack (API + Angular)

In VS Code, run the task **run full stack** or the compound launch configuration **Full Stack (API + Client)**. This starts both services in dedicated terminals and opens the Angular app once it compiles. The API continues to be available at Swagger so you can inspect requests while the UI runs.

Alternatively, use two terminals:

```powershell
# Terminal 1 - API
cd C:\Users\Steve\repos\ToDoMDB\ToDoApi
dotnet watch run

# Terminal 2 - Angular client
cd C:\Users\Steve\repos\ToDoMDB\todo-client
npm start
```

## Troubleshooting

- **MongoDB connection**: If the API fails to start, ensure MongoDB is running locally and matches the connection string in `appsettings.Development.json`.
- **Certificates**: The Angular dev server trusts the API over HTTPS. If you see CORS or certificate errors, accept the development certificate (`dotnet dev-certs https --trust`) or use HTTP (`http://localhost:5075`).
- **Ports in use**: Adjust the ports in `launchSettings.json` or Angular's `npm start` script if you have conflicts.

## VS Code automation

- `.vscode/tasks.json` defines reusable tasks: `dotnet build api`, `run api`, `run client`, and `run full stack`.
- `.vscode/launch.json` exposes debugger-friendly launchers for running the API with Swagger, the Angular dev server, or both together.

Happy hacking! 🎯
