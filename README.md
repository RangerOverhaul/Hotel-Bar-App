# A - Otro Nivel App

> Windows desktop application for managing room assignments, product consumption, and billing for a nightclub and lodging venue.

---

## Tech Stack

| Layer | Technology |
|---|---|
| Frontend | WPF (.NET 10, C#) |
| ORM | Entity Framework Core 9 |
| Database | SQLite (encrypted with SQLite3MC) |
| Auth | BCrypt.Net password hashing |
| Excel Export | ClosedXML |
| MVVM | CommunityToolkit.Mvvm |

---

## Features

### Roles
- **Admin** — full access: rooms, products, clients, users, history, settings, export
- **Supervisor** — operational access: room assignment, consumption tracking, history

### Rooms
- Visual cards with status: available, occupied, maintenance
- Assign clients with automatic check-in timestamp
- Timer showing time elapsed since check-in
- Edit and toggle maintenance mode (Admin only)

### Consumption
- Dedicated window with product list and search
- Register products with quantity via confirmation dialog
- Register external covers with description and value
- Delete entries with confirmation
- Hours billed rounded up — minimum 1 hour

### Billing
- Itemized breakdown: room, products, covers
- Optional discount at checkout
- Transaction notes field
- Automatic total calculation on client departure

### History
- Supervisor: last 7 days — Admin: last 30 days
- Filter by room and by client name or ID
- Full detail popup with breakdown, discount, notes
- Export to Excel with selectable columns

### Export
- History, product inventory, and client list
- Professional Excel format with ClosedXML

### Security
- Encrypted SQLite database (SQLite3MC / SQLCipher)
- BCrypt password hashing
- Automatic session lock after configurable inactivity period
- Role-based UI — Supervisor cannot access Admin-only sections

### Settings (Admin only)
- Inactivity timeout in minutes (1–120)
- Font size: small, normal, large
- Card size: compact, normal, wide

---

## Project Structure

```
HotelApp/
├── Data/
│   ├── AppDbContext.cs
│   └── Migrations/
├── Models/
│   ├── Cliente.cs
│   ├── Producto.cs
│   ├── Habitacion.cs
│   ├── AlfitrionProducto.cs
│   ├── AlfitrionHabitacion.cs
│   ├── Cover.cs
│   ├── User.cs
│   └── AppConfig.cs
├── Services/
│   ├── AuthService.cs
│   ├── ConfigService.cs
│   └── TotalCalculatorService.cs
├── ViewModels/
│   ├── HabitacionCardViewModel.cs
│   ├── HistorialDiaViewModel.cs
│   └── VisitaHistorialViewModel.cs
├── Views/
│   ├── SetupAdminWindow.xaml
│   ├── LoginWindow.xaml
│   ├── MainWindow.xaml
│   ├── AsignacionWindow.xaml
│   ├── ConsumosWindow.xaml
│   ├── ClienteFormWindow.xaml
│   ├── ProductoFormWindow.xaml
│   ├── HabitacionFormWindow.xaml
│   ├── UsuarioFormWindow.xaml
│   ├── HistorialDetalleWindow.xaml
│   ├── ExportarHistorialWindow.xaml
│   ├── ExportarDatosWindow.xaml
│   ├── CantidadDialogWindow.xaml
│   └── AjustesWindow.xaml
└── App.xaml.cs
```

---

## Getting Started

### Requirements
- Windows 10 or later
- Visual Studio 2022+
- .NET 10 SDK

### NuGet Packages
```
Microsoft.EntityFrameworkCore                9.0.x
Microsoft.EntityFrameworkCore.Sqlite.Core    9.0.x
Microsoft.EntityFrameworkCore.Tools          9.0.x
SQLitePCLRaw.bundle_e_sqlite3mc              2.1.10
CommunityToolkit.Mvvm                        8.x
BCrypt.Net-Next                              4.x
ClosedXML                                    latest
```

### Setup

1. Clone the repository
```bash
git clone https://github.com/your-user/aotronivel-app.git
```

2. Open `HotelApp.sln` in Visual Studio

3. Restore NuGet packages
```
Tools → NuGet Package Manager → Manage NuGet Packages for Solution → Restore
```

4. Apply database migrations
```
Tools → NuGet Package Manager → Package Manager Console
PM> Update-Database
```

5. Run the project (`F5`)

On first launch, the app will prompt you to create the Admin user before showing the login screen.

---

## Database

The SQLite database is stored at:
```
C:\ProgramData\MicrosoftEdge\CacheStore\data.db
```

The path and filename are intentionally inconspicuous. The database is encrypted using SQLite3 Multiple Ciphers — it cannot be opened with standard SQLite tools without the application's encryption key.

> ⚠️ Never commit the `.db` file to version control. It contains real client data.

---

## Building for Production

1. In Visual Studio, right-click the project → **Publish**
2. Target: **Folder**
3. Configuration: **Release**
4. Deployment mode: **Self-contained**
5. Target runtime: **win-x64**
6. Click **Publish**

Output will be in:
```
HotelApp\bin\Release\net10.0-windows\win-x64\publish\
```

Use [Inno Setup](https://jrsoftware.org/isinfo.php) to package the publish folder into a Windows installer (`.exe`).

---

## License

Private — all rights reserved.  
Developed for **Discoteca y Hospedaje A Otro Nivel**.