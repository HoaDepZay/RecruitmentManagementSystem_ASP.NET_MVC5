---
name: aspnetcore-run-rebuild
description: Rebuild, restart, or verify this ASP.NET Core MVC project after source changes, especially when clients still see old code or MSBuild reports locked DLLs.
---

# ASP.NET Core Rebuild and Restart

Use this skill when a user asks to rebuild/run the Recruitment Management System, asks whether source changes have reached the browser, or reports stale pages, locked output files, or a local URL that will not respond.

## Key rule

Clients receive code from the server process they are connected to. Editing source files alone does not update that process. A source change is live only after the correct project is rebuilt, the server is running that build, and the client reloads the page. Backend changes (controllers, services, authorization, models) follow the same server rebuild/restart path as views. Database schema changes additionally require the appropriate migration or SQL update.

## Workflow

1. **Inspect the project setup.** Read applicable `AGENTS.md` and project instructions. Check `RMS.Web/Properties/launchSettings.json`, target framework, configured URLs, and the working tree. Preserve unrelated user changes.
2. **Identify the running app precisely.** Check which process owns the project's HTTP port and confirm its executable path is this workspace's `RMS.Web` output. Do not kill every `dotnet` process. If the process belongs to the user's IDE or cannot be identified, ask the user to stop that debug session instead of terminating an unrelated process.
3. **Stop the matching app before replacing output.** Prefer the existing terminal session's Ctrl+C or the IDE's Stop action. If necessary, stop only the verified `RMS.Web` process that owns the configured port. Explain that the app will be briefly unavailable while rebuilding.
4. **Build the actual project output.** From the repository root, build `RMS.Web/RMS.Web.csproj` with the existing restore assets (for example, `dotnet build RMS.Web/RMS.Web.csproj --no-restore`). Build to the normal `RMS.Web/bin/...` output when the user expects VS Code/Visual Studio to run that project. A build sent only to a temporary `-o` directory does not update the IDE's normal run target.
5. **Resolve file-lock errors by finding the owner.** For MSB3021/MSB3026, inspect the file path and the process holding it. Stop only the confirmed app process, then rebuild. Do not delete `bin`/`obj` or repeatedly retry while the same process holds the files.
6. **Start the intended app.** Use the configured project/profile and URL, or the user's established launch command. Avoid starting a second instance on an occupied port. If the app needs SQL Server or another service and startup is blocked by unavailable network access, report that exact blocker; a successful compile does not mean the app is running.
7. **Verify what is actually running.** Confirm the build result, the process executable, and a listener on the expected port. Request the local page or inspect it in the user's browser when available. Distinguish an old browser tab from an old server build. After the server is current, reload the client; use Ctrl+F5 for a hard refresh when appropriate.
8. **Report the evidence.** State which project/configuration was built, whether the app is running and on which URL, whether the page was visibly verified, and any remaining database/network or client-refresh step. Never claim a client was updated based only on a successful build.

## Practical distinctions

- **View/CSS/JS change:** the server must serve the updated files; refresh the browser. Check static asset versioning and browser cache if old assets remain.
- **Controller/service/authorization change:** rebuild and restart the server; browser refresh alone cannot update a process loaded with old assemblies.
- **Database schema change:** apply the repository's migration/SQL procedure before relying on the new code. Do not infer that a normal build updates the database.
- **Hot reload:** use it only when the active profile/runtime supports the changed file type. If uncertain, use a normal build and restart.
- **Database seeding/startup failure:** inspect startup logs and connection availability. Do not report the URL as running if startup never reaches the listening state.

## Local project details

- Web project: `RMS.Web/RMS.Web.csproj` (`net8.0`).
- The checked-in launch profile configures `https://localhost:50992` and `http://localhost:50993`.
- `RMS.Web/Program.cs` calls `DbSeeder.Seed` before `app.Run`; SQL connectivity can therefore prevent the HTTP listener from starting even when compilation succeeds.
- Keep builds in the normal project output for IDE runs. Use a temporary output only for isolated compile verification, and label it as such.
