# Aydinlik Bilgi Islem

An ASP.NET MVC web application with real-time chat functionality using Microsoft SignalR.

## Project Overview

Aydinlik Bilgi Islem is a web-based application built on the .NET Framework that provides:

- **Real-time Chat**: Built with Microsoft SignalR for instant messaging capabilities
- **MVC Architecture**: Follows the Model-View-Controller pattern for clean separation of concerns
- **Multiple Controllers**: Includes Administrator, Dahili (Internal), and Home controllers
- **Responsive UI**: Utilizes Bootstrap for responsive design

## Technology Stack

### Backend
- **Framework**: ASP.NET MVC 5.2.3
- **.NET Framework**: 4.5.1
- **Real-time Communication**: Microsoft SignalR 2.2.0
- **ORM**: Entity Framework 6.1.3
- **Database**: SQLite 1.0.101.0
- **API Client**: RestSharp 105.2.2
- **SMS Integration**: Twilio 4.7.2

### Frontend
- **UI Framework**: Bootstrap 3.1.0
- **JavaScript Library**: jQuery 3.0.0.1
- **Data Tables**: jQuery DataTables 1.10.5
- **UI Components**: jQuery UI 1.11.4
- **Validation**: jQuery Validation 1.11.1

### Development Tools
- **IDE**: Visual Studio 2015+
- **Compilers**: Microsoft CodeDom Providers & .NET Compilers 1.0.0
- **Monitoring**: Microsoft Application Insights 2.0.0

## Project Structure

```
Aydinlik_Bilgi_Islem/
├── App_Start/              # Application startup configuration
├── Controllers/            # MVC Controllers
│   ├── AdministratorController.cs
│   ├── DahiliController.cs
│   └── HomeController.cs
├── Models/                 # Data models and business logic
├── Views/                  # Razor views for each controller
│   ├── Administrator/
│   ├── Dahili/
│   ├── Home/
│   └── Shared/
├── Content/                # CSS stylesheets and static content
├── fonts/                  # Web fonts
├── scripts/                # JavaScript files
├── ChatHub.cs              # SignalR hub for real-time chat
├── Startup.cs              # OWIN startup configuration
├── Global.asax             # Application lifecycle events
├── Sohbet.html             # Chat interface page
├── DahiliListe.html        # Internal list page
└── Web.config              # Application configuration
```

## Features

### Real-time Chat
The application includes a SignalR-based chat system that allows:
- Instant message broadcasting to all connected clients
- User identification in chat sessions
- Real-time updates without page refreshes

### Controllers
- **Home Controller**: Main landing page and general functionality
- **Administrator Controller**: Administrative functions and user management
- **Dahili Controller**: Internal operations and directory listings

## Getting Started

### Prerequisites
- Visual Studio 2015 or later
- .NET Framework 4.5.1 or later
- IIS Express or IIS for hosting

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd Aydinlik_Bilgi_Islem
   ```

2. **Restore NuGet packages**
   - Open `Aydinlik_Bilgi_Islem.sln` in Visual Studio
   - Right-click on the solution and select "Restore NuGet Packages"
   - Or run in Package Manager Console:
     ```
     Update-Package -reinstall
     ```

3. **Build the solution**
   - Press `Ctrl+Shift+B` or go to Build → Build Solution

4. **Run the application**
   - Press `F5` to start debugging
   - The application will launch in your default browser

## Configuration

### Web.config
Key configuration settings are stored in `Web.config`:
- Connection strings
- Application settings
- Security configurations
- SignalR settings

### Application Insights
The project includes Microsoft Application Insights for telemetry and monitoring. Update the instrumentation key in the configuration to enable monitoring.

## Usage

### Chat Functionality
1. Navigate to the chat page (`Sohbet.html`)
2. Enter your name and message
3. Messages are broadcast in real-time to all connected users

### Administration
Access administrative features through the Administrator controller endpoints for managing users and system settings.

## Dependencies

All dependencies are managed via NuGet and listed in `packages.config`. Key dependencies include:

| Package | Version | Purpose |
|---------|---------|---------|
| Microsoft.AspNet.Mvc | 5.2.3 | MVC framework |
| Microsoft.AspNet.SignalR | 2.2.0 | Real-time web functionality |
| EntityFramework | 6.1.3 | ORM |
| Bootstrap | 3.1.0 | UI framework |
| Twilio | 4.7.2 | SMS/VoIP API |
| RestSharp | 105.2.2 | REST API client |

## Security

- AntiXSS library included for cross-site scripting protection
- OWIN middleware for authentication and authorization
- Input validation using jQuery Validation

## License

This project is proprietary software. All rights reserved.

## Contact

For questions or support, please contact the development team.
