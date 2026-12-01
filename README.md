# Wikitroid

A Metroid-series archive terminal: an ASP.NET Core 8 Razor Pages app for browsing, searching,
creating, editing, and deleting the data in the existing `wikitroid` MySQL/MariaDB database.

## Requirements

- .NET 8 SDK
- A running MySQL or MariaDB server with the populated `wikitroid` database
  (developed against MariaDB 10.4 from XAMPP)

The app never creates, migrates, or drops tables. It does not call `EnsureCreated`,
`EnsureDeleted`, or EF Core migrations.

## Run it

```powershell
dotnet run
```

Then open <http://localhost:5080>. The port is set in `Properties/launchSettings.json`.

## Change the connection string

Edit `ConnectionStrings:Wikitroid` in `appsettings.json`:

```json
"ConnectionStrings": {
  "Wikitroid": "Server=127.0.0.1;Port=3306;Database=wikitroid;User=root;Password=;"
}
```

You can also override it without editing files:

```powershell
$env:ConnectionStrings__Wikitroid = "Server=db.example;Port=3306;Database=wikitroid;User=app;Password=secret;"
dotnet run
```

`Database:ServerVersion` in the same file tells the MySQL provider which server dialect to use
(`10.4.32-mariadb` by default). If you switch to MySQL, set it to something like `8.0.36-mysql`,
or leave it empty to auto-detect the version at startup (this requires the database to be reachable
when the app starts).

## Planet Scanner and the `GetAreasByPlanet` procedure

The Planet Scanner page calls `CALL GetAreasByPlanet(planetName)`. In the current database, each
`Area` row has a `planetID` column. There is no `PlanetArea` junction table. If the procedure is
missing, or was written for a `PlanetArea` table that does not exist, the page falls back to an
equivalent direct query and shows a notice explaining why.

To install a procedure that matches the current schema, run:

```powershell
Get-Content Database/GetAreasByPlanet.sql | mysql -h 127.0.0.1 -u root wikitroid
```

The script replaces only that procedure. It does not touch any tables or data.

## Project layout

| Folder | Contents |
| --- | --- |
| `Models/` | Entity classes mapped to the existing tables, plus the `GameBossView` view and the stored procedure result type |
| `Data/` | `WikitroidContext` (EF Core DbContext) and record-count helpers |
| `Infrastructure/` | Pagination, sort links, database error messages, icons, and the flash-message base page model |
| `ViewComponents/` | The top-bar "ENERGY" readout |
| `Pages/` | One folder per section: Index (list), Create, Edit, Details, and Delete pages, plus `BossDatabase` and `PlanetScanner` |
| `wwwroot/` | The HUD theme (`css/site.css`) and a small amount of vanilla JavaScript (`js/site.js`) |
| `Database/` | Optional SQL for the `GetAreasByPlanet` stored procedure |

## Notes on behaviour

- **Deleting records with links.** All foreign keys are `ON DELETE RESTRICT`. Delete pages for games,
  platforms, bosses, and characters offer to remove the junction rows first, and this option is ticked
  by default. If you untick it, the database refuses the delete and the page explains why. Planets can
  only be deleted once their areas are deleted or moved to another planet.
- **Areas.** Each area belongs to exactly one planet. A planet's details page lets you quick-add areas,
  move areas to another planet, or transfer areas from other planets. Area names must be unique within
  a planet, because the database does not require area names to be unique overall.
- **Validation.** Forms mirror the database constraints: names are required, game release years must
  be 1986 or later, platform release years must be 1970 or later, and boss health must be greater
  than 0. Duplicate names are checked before saving.
- **Energy readout.** The top bar shows the total record count across the eight main tables, styled as
  energy tanks: one tank per 100 records, followed by the remainder.
- **Reduced motion.** If the system's prefers-reduced-motion setting is on, the starfield, scan sweep,
  and radar animations are disabled.
