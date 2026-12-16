# Northgate Team Notes

Lewis Sibanda | IT 375 | Track A

Northgate Team Notes is a C# ASP.NET Core Razor Pages app. Signed-in users can save, read, and delete their own private note. The Administrator role can view the account count. Notes are encrypted before being written to disk.

## Run on Windows

Install the .NET 10 SDK. Open PowerShell in the folder containing `NorthgateTeamNotes.csproj` and run:

```powershell
dotnet restore
dotnet dev-certs https --trust
dotnet run --launch-profile https
```

Open the HTTPS URL printed in PowerShell. On first registration, if the app shows a database migration page, click **Apply Migrations** and reload the registration page. Use the local confirmation link for each account before signing in.

## Create the demo accounts

Register these fictional accounts in the local app.

| Email | Demo password | Role after setup |
|---|---|---|
| member@example.com | 1234Easy*! | Regular user |
| lewis@example.com | 1234Easy*! | Administrator |

After registering both accounts, stop the app with **Ctrl+C**. Assign the administrator role and restart the app:

```powershell
$env:NORTHGATE_DEMO_ADMIN = 'lewis@example.com'
try { dotnet run --launch-profile https } finally { Remove-Item Env:\NORTHGATE_DEMO_ADMIN }
dotnet run --launch-profile https
```

The first run prints **Demo administrator is ready** and exits. The last command starts the site. If Lewis was already signed in, sign out and back in to pick up the role.

## Try the app

- Open `/Notes` to save a fictional note and `/MyNote` to read or delete it.
- As Lewis, open `/Admin` to see the account count.
- As the regular member, open `/Admin` to confirm access is denied.
