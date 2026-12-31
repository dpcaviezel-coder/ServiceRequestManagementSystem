# Service Request Management System

A C# console application for managing customer service requests, technician assignments, and request tracking. The project uses object-oriented programming and a repository-based architecture to separate data management, business logic, and user interaction.

## Features

- Create and remove service requests
- Register customers and technicians
- Assign technicians to service requests
- Update request statuses
- Search service requests by ID
- View and filter requests by status or priority
- Generate request statistics
- Save and load service requests using JSON
- Menu-driven interface with input validation

## Technologies Used

- C#
- .NET
- System.Text.Json
- LINQ

## Project Structure

### Models
- `Customer.cs`
- `Technician.cs`
- `ServiceRequest.cs`

Define the data models used throughout the application.

### Repositories
- `CustomerRepository.cs`
- `TechnicianRepository.cs`
- `ServiceRequestRepository.cs`

Manage collections and provide methods for storing, retrieving, and removing records.

### Business Logic
- `ServiceRequestManager.cs`

Handles service request operations, including status updates, technician assignments, and request management.

### Data Persistence
- `FileManager.cs`

Handles JSON serialization and deserialization to preserve service request data between sessions.

### Application
- `Program.cs`
- `InputValidator.cs`

Provide console navigation, user interaction, and input validation.

## Getting Started

### Requirements

- .NET SDK
- A C# development environment such as Visual Studio or VS Code

### Running the Application

1. Clone the repository.
2. Open the project directory in your terminal.
3. Build the application:

   ```bash
   dotnet build
   ```

4. Run the application:

   ```bash
   dotnet run
   ```

5. Follow the console menu to manage service requests.

## Data Storage

Service requests are saved locally in `service_requests.json`.

The application loads existing request data at startup and saves changes when exiting through the main menu.

## About

This project was developed to strengthen my understanding of C# application architecture, particularly the Repository Pattern, separation of responsibilities, object relationships, and data persistence.

It builds on my previous console applications by introducing a more structured approach to managing business logic and application data.
