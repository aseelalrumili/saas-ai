# JamiyatiSaaS Platform

## Architecture
- **Clean Architecture** with 4 layers: Domain, Application, Infrastructure, API
- **Multi-tenant** design (shared database, tenant isolation via TenantId)
- **JWT Authentication** with refresh tokens
- **RESTful API**

## Tech Stack
- **Backend**: ASP.NET Core 8, Entity Framework Core, SQL Server
- **Frontend**: React 18, Vite, Ant Design
- **Auth**: JWT Bearer tokens

## Getting Started

### Backend
1. Install .NET 8 SDK
2. Update connection string in `appsettings.json`
3. Run:
   ```
   cd backend/JamiyatiSaaS.API
   dotnet restore
   dotnet run
   ```

### Frontend
1. Install Node.js 18+
2. Run:
   ```
   cd frontend
   npm install
   npm run dev
   ```

## API Endpoints

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | /api/auth/login | No | Login |
| POST | /api/auth/register | No | Register new tenant |
| POST | /api/auth/refresh | No | Refresh token |
| GET | /api/associations | Yes | List associations |
| POST | /api/associations | Yes | Create association |
| GET | /api/associations/{id} | Yes | Get association |
| PUT | /api/associations/{id} | Yes | Update association |
| DELETE | /api/associations/{id} | Yes | Delete association |
| GET | /api/associations/{id}/supervisors | Yes | List supervisors |
| POST | /api/associations/{id}/supervisors | Yes | Create supervisor |
| GET | /api/associations/{id}/drivers | Yes | List drivers |
| POST | /api/associations/{id}/drivers | Yes | Create driver |
| GET | /api/donors | Yes | List donors |
| POST | /api/donors | Yes | Create donor |
| GET | /api/donations | Yes | List donations |
| POST | /api/donations | Yes | Create donation |
| PATCH | /api/donations/{id}/status | Yes | Update donation status |
| GET | /api/dashboard/stats | Yes | Dashboard stats |
| GET | /api/notifications | Yes | List notifications |
| GET | /api/reports | Yes | List reports |
| POST | /api/reports/generate | Yes | Generate report |

## Multi-tenancy
- Tenant is identified via `X-Tenant-Slug` header or JWT `tenant_id` claim
- All data is scoped per tenant via EF Core query filters
