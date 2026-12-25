# VoteWare

![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![EF Core 10](https://img.shields.io/badge/EF_Core-10.0-512BD4)
![Autofac](https://img.shields.io/badge/Autofac-8.1-0F766E)
![SQL Server](https://img.shields.io/badge/SQL_Server-LocalDB-CC2927)

VoteWare helps a group find a date that suits everyone. An organiser suggests dates for an event, people answer yes, maybe or no for each one, and the best date stands out. It has a website and a REST API that share the same business layer.

![Event page with results, voting form and voters](docs/images/details.png)

## Features

- Events with 2 to 10 suggested dates and a voting deadline
- One vote per person for each date, which can be changed or removed until the deadline
- Results with the best date highlighted: most "yes" answers first, then most "maybe" answers
- Visitors see the totals; only signed-in users see who voted
- Only the organiser or an admin can change or delete an event
- REST API with JWT sign-in and Swagger documentation

## Screenshots

| Events | New event |
|---|---|
| ![Event list with open and ended votes](docs/images/events.png) | ![Form for a new event with suggested dates](docs/images/create.png) |

![Swagger page of the API](docs/images/swagger.png)

All people and events in the screenshots are fictional.

## Architecture

```mermaid
flowchart LR
    UI[MvcUI] --> B[Business]
    API[WebAPI] --> B
    B --> D[DataAccess]
    D --> E[Entities]
    E --> C[Core]
    D --> DB[(SQL Server)]
```

| Project | Responsibility |
|---|---|
| `Core` | Generic repository, result types and user entities |
| `Entity` | Event, date and vote entities, and DTOs with validation rules |
| `DataAccess` | EF Core context, repositories, migrations and sample data |
| `Business` | Rules, sign-in and Autofac registrations |
| `WebAPI` | REST API with JWT |
| `MvcUI` | Website with cookie sign-in |

### Data model

```mermaid
erDiagram
    USER ||--o{ EVENT : organises
    EVENT ||--|{ DATE : suggests
    DATE ||--o{ VOTE : receives
    USER ||--o{ VOTE : gives
    USER ||--o{ USER_OPERATION_CLAIM : has
    OPERATION_CLAIM ||--o{ USER_OPERATION_CLAIM : "is given by"
```

## Endpoints

| Resource | Endpoint | Access |
|---|---|---|
| Auth | `POST /api/Auth/register`<br>`POST /api/Auth/login` | Everyone |
| Events | `GET /api/Events/getall?search=dinner&page=1`<br>`GET /api/Events/getbyId?eventId=1` | Everyone |
| Events | `POST /api/Events/add` | Signed in |
| Events | `PUT /api/Events/update?eventId=1`<br>`DELETE /api/Events/delete?eventId=1` | Organiser or admin |
| Dates | `POST /api/Dates/add`<br>`DELETE /api/Dates/delete?dateId=1` | Organiser or admin |
| Votes | `POST /api/Votes/save`<br>`DELETE /api/Votes/delete?eventId=1` | Signed in |
| Users | `GET /api/Users/getall`<br>`GET /api/Users/getbyId?userId=1`<br>`DELETE /api/Users/delete?userId=1` | Admin |

Errors use the `ProblemDetails` format with the status codes `400`, `401`, `403`, `404` and `429`.

## Getting started

### Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server LocalDB, or any SQL Server instance

### Run the project

```bash
git clone https://github.com/ygmraslan/VOTEWARE.git
cd VOTEWARE
dotnet run --project MvcUI --launch-profile http
```

On first start in Development, the application creates the database and adds fictional sample events. Once it is running, open `http://localhost:5181` on your own machine and register to vote.

To use the API, start it in the same way and open `http://localhost:5043/swagger`:

```bash
dotnet run --project WebAPI --launch-profile http
```

### Settings

Both applications read the same user secrets. All of them are optional in Development.

```bash
dotnet user-secrets set "AdminAccount:Email" "<your e-mail address>" --project MvcUI
dotnet user-secrets set "AdminAccount:Password" "<at least 10 characters>" --project MvcUI
dotnet user-secrets set "TokenOptions:SecurityKey" "<at least 32 random characters>" --project MvcUI
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your connection string>" --project MvcUI
```

Without a security key, the API creates a new one at each start, so earlier tokens stop working. Outside Development the key is required.

## Security

- Passwords are stored only as hashes and are never returned by the API
- Login and registration are limited to 10 attempts per minute for each address
- Sessions and tokens of deleted users stop working immediately
- All forms on the website are protected against cross-site request forgery
