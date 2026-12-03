# Global Logistics Management System (GLMS)

## Project Overview

The Global Logistics Management System (GLMS) is a full-stack enterprise web application developed to streamline the management of clients, international freight contracts and logistics service requests.

The system was designed to replace fragmented legacy processes with a centralised platform that automates business workflows, enforces contract compliance and integrates external financial services.

The application was initially developed as a monolithic ASP.NET Core MVC application before being refactored into a service-oriented architecture, separating the frontend, backend and database into independently containerised components.

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Application development and business logic |
| ASP.NET Core MVC | Frontend web application |
| ASP.NET Core Web API | RESTful backend services |
| Entity Framework Core | Object-relational mapping and database access |
| Microsoft SQL Server | Relational database management |
| LINQ | Data querying, searching and filtering |
| SignalR | Real-time notifications |
| HttpClient | Internal and external API communication |
| Swagger / OpenAPI | API documentation and testing |
| Docker | Application containerisation |
| Docker Compose | Multi-container orchestration |
| Git & GitHub | Source control and version management |

## Key Features

### Client Management

- Create, view, update and delete client records.
- Manage client contact information and geographical regions.
- Maintain relationships between clients and their associated contracts.

### Contract Management

- Create, update, view and delete logistics contracts.
- Manage contract statuses, dates and service-level agreements.
- Search and filter contracts by date range and status.
- Upload and download signed PDF contract agreements.
- Validate contract information before database persistence.

### Service Request Management

- Create and manage service requests associated with contracts.
- Enforce contract-based business rules.
- Prevent service request creation against expired or on-hold contracts.
- Automatically block existing service requests when the associated contract expires or is placed on hold.

### External API Integration

- Integration with an external currency exchange API.
- Retrieval of current USD-to-ZAR exchange rates.
- Automatic conversion of international service request costs into South African Rand.
- Asynchronous API communication using HttpClient.

### Real-Time Notifications

- SignalR integration for real-time contract status notifications.
- Automatic notification of users when contract statuses change.
- Event-driven processing of contract status changes and associated service requests.

### Authentication

- Administrator authentication.
- Login functionality for accessing the management platform.

## System Architecture

The application follows a service-oriented architecture with a clear separation of responsibilities between the presentation, business logic and data access layers.

**Application request flow:**

ASP.NET Core MVC Client → REST API → Service Layer → Repository Layer → Entity Framework Core → SQL Server

### Frontend

The ASP.NET Core MVC application is responsible for the user interface, user interactions and communication with the backend API through HttpClient.

The frontend does not communicate directly with the database.

### Backend

The ASP.NET Core Web API handles business logic, validation, workflow management and database operations. RESTful endpoints facilitate communication between the frontend and backend using JSON.

Business logic is separated from controllers through dedicated service and repository layers to improve maintainability and testability.

### Database

Microsoft SQL Server is used alongside Entity Framework Core to manage relational data.

The three core entities are:

- Client
- Contract
- ServiceRequest

A client can have multiple contracts, and each contract can have multiple associated service requests.

## Design Patterns

Three software design patterns were implemented to improve maintainability, modularity, testability and separation of concerns.

### Repository Pattern

The Repository Pattern abstracts database operations from the business logic layer.

Dedicated repositories handle CRUD operations for clients, contracts and service requests. The service layer communicates with these repositories rather than performing database operations directly.

This reduces coupling between business logic and data access while improving the maintainability and testability of the application.

### Factory Pattern

A contract factory centralises the creation of contract objects.

The factory receives the required contract information, validates the supplied fields and returns a valid contract object. The service layer subsequently persists the object through the repository layer.

This ensures consistent object creation and prevents duplication of contract creation logic throughout the application.

### Observer Pattern

The Observer Pattern implements event-driven business logic in response to contract status changes.

When a contract becomes expired or is placed on hold, associated service requests are automatically updated to a blocked status. Business rules also prevent new service requests from being created against these contracts.

SignalR complements this implementation by delivering real-time notifications to users whenever a contract status changes.

## REST API

The backend exposes RESTful endpoints for managing application resources and executing business operations.

Swagger provides interactive API documentation, allowing developers to inspect and test available endpoints independently of the frontend application.

The API supports operations for:

- Client management
- Contract management
- Service request management
- Contract status updates
- Searching and filtering
- Contract document handling

## Automated Testing

Automated testing was incorporated to validate business logic and ensure application reliability.

### Unit Testing

Unit tests focus on individual components and business rules, including:

- Currency conversion calculations.
- PDF file validation.
- Business logic validation.
- Handling of invalid inputs.

### Integration Testing

Integration tests verify communication with the backend API and validate application behaviour through HTTP requests and responses.

These tests help identify regressions and ensure that architectural changes do not negatively affect existing functionality.

## Docker and Containerisation

The application is fully containerised using Docker and Docker Compose.

The system consists of three containers:

| Container | Responsibility |
|---|---|
| Frontend Web Application | ASP.NET Core MVC user interface |
| Backend API | REST API and business logic |
| SQL Server Database | Persistent relational data storage |

Docker networking enables communication between the containers, while Docker Compose allows the entire application stack to be built and launched using a single command.

Containerisation provides:

- Consistent execution environments.
- Simplified application setup and deployment.
- Isolation between application components.
- Reduced environment-specific configuration issues.
- A foundation for independent scaling of application components.

## Getting Started

### Prerequisites

- Docker Desktop
- Git (optional if downloading the repository directly)
- Internet connection for external currency exchange API functionality

### Running the Application

1. Clone or download this repository.
2. Open Docker Desktop and ensure that the Docker engine is running.
3. Open a terminal in the root directory of the repository.
4. Execute the following command:

`docker compose up --build`

5. Allow the three containers to build and start.
6. Access the application using the following URLs:

| Service | URL |
|---|---|
| Frontend | http://localhost:5001 |
| Backend Swagger | http://localhost:5000/swagger |

If different ports are assigned, refer to the port mappings displayed in Docker Desktop.

### Demo Login Credentials

| Field | Value |
|---|---|
| Username | admin |
| Password | password123 |

These credentials are intended for local demonstration purposes only.

### Stopping the Application

To stop and remove the running containers, execute:

`docker compose down`

## Development Lifecycle

The project was developed across three stages:

1. **Enterprise Architecture and System Design** — Architectural planning, UML modelling, design pattern selection, non-functional requirements and scalability strategies.

2. **Core Application Development** — Development of the initial monolithic MVC application, relational database, business workflows, external API integration and unit testing.

3. **Architectural Modernisation** — Refactoring into a service-oriented architecture, REST API development, frontend decoupling, integration testing and Docker containerisation.

## Software Engineering Principles Demonstrated

- Object-oriented programming
- Separation of concerns
- Layered architecture
- Service-oriented architecture
- RESTful API development
- Relational database design
- Event-driven programming
- Asynchronous programming
- Software design patterns
- Automated unit and integration testing
- Containerisation and deployment
- Enterprise architecture planning

## Project Background

This project was developed independently as part of my final-year Bachelor of Computer and Information Sciences degree for the Programming 3A (PROG7311) module.

The project demonstrates the complete software development lifecycle, from enterprise architecture planning and initial application development to architectural modernisation, automated testing and containerised deployment.
