# JamiyatiSaaS — Architecture Document

**Platform:** Multi-tenant Association & Donations Management  
**Stack:** React + ASP.NET Core 8 + SQL Server  
**Date:** May 2026  

---

## Table of Contents

1. [System Architecture](#1-system-architecture)
2. [Backend Clean Architecture](#2-backend-clean-architecture)
3. [Database Schema](#3-database-schema)
4. [REST API Design](#4-rest-api-design)
5. [Security Architecture](#5-security-architecture)
6. [Real-time Notifications (SignalR)](#6-real-time-notifications-signalr)
7. [Caching Strategy](#7-caching-strategy)
8. [Performance Optimization](#8-performance-optimization)
9. [Deployment Strategy](#9-deployment-strategy)
10. [Scaling Strategy](#10-scaling-strategy)
11. [Project Structure](#11-project-structure)
12. [Key Code Snippets](#12-key-code-snippets)

---

## 1. System Architecture

```
┌─────────────────────────────────────────────────────────┐
│                     CDN / CloudFront                     │
└──────────────────────┬──────────────────────────────────┘
                       │
┌──────────────────────▼──────────────────────────────────┐
│              React SPA (Vite + Ant Design)              │
│  ┌─────────┐ ┌──────────┐ ┌──────────┐ ┌────────────┐  │
│  │  Pages  │ │Components│ │ Contexts │ │ API Client │  │
│  └─────────┘ └──────────┘ └──────────┘ └────────────┘  │
└──────────────────────┬──────────────────────────────────┘
                       │ HTTPS / JWT
                       │
┌──────────────────────▼──────────────────────────────────┐
│            API Gateway / Load Balancer                   │
├─────────────────────────────────────────────────────────┤
│              ASP.NET Core REST API                       │
│  ┌─────────┐ ┌──────────┐ ┌──────────┐ ┌────────────┐  │
│  │Controllers│ │Middleware│ │ Services │ │  SignalR   │  │
│  └─────────┘ └──────────┘ └──────────┘ └────────────┘  │
│  ┌──────────────────────────────────────────────────┐   │
│  │           Clean Architecture Layers              │   │
│  │  ┌──────────┐ ┌──────────┐ ┌────────────────┐   │   │
│  │  │  Domain  │ │Application│ │ Infrastructure │   │   │
│  │  └──────────┘ └──────────┘ └────────────────┘   │   │
│  └──────────────────────────────────────────────────┘   │
└──────────────────────┬──────────────────────────────────┘
                       │
┌──────────────────────▼──────────────────────────────────┐
│              SQL Server (Shared DB per tenant)           │
│  ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌────────────┐ │
│  │  Tenants │ │Associations│ │Donations │ │  Reports  │ │
│  └──────────┘ └──────────┘ └──────────┘ └────────────┘ │
└─────────────────────────────────────────────────────────┘
```

---

## 2. Backend Clean Architecture

### Layer Dependencies

```
API → Application → Domain
API → Infrastructure → Application
(Domain knows nothing about Infrastructure or API)
```

### Domain Layer (`JamiyatiSaaS.Domain`)

**Entities:** Tenant, ApplicationUser, Association, Supervisor, Driver, Donor, Donation, DonationItem, Notification, AuditLog, Report

**Enums:** UserRole (SuperAdmin=0, AssociationAdmin=1, Supervisor=2, Driver=3), DonationStatus (Pending=0, Collected=1, Delivered=2, Cancelled=3), DonationCategory (Cash=0, InKind=1), NotificationType (Info=0, Success=1, Warning=2, Error=3)

**Key Interfaces:** IBaseRepository<T>, IUnitOfWork, IJwtService, ITenantProvider, IAuditService

### Application Layer (`JamiyatiSaaS.Application`)

**Services:** AuthService, AssociationService, SupervisorService, DriverService, DonorService, DonationService, NotificationService, DashboardService, ReportService

**Validators:** FluentValidation rules for all DTOs

**DTOs:** AuthDtos, AssociationDto, DonationDto, DonorDto, DriverDto, SupervisorDto, ReportDto, PagedResult<T>

### Infrastructure Layer (`JamiyatiSaaS.Infrastructure`)

**Data:** AppDbContext with tenant query filters, BaseRepository<T>, UnitOfWork

**Services:** JwtService (JWT generation + refresh tokens), TenantProvider (resolves from header/JWT), AuditService

### API Layer (`JamiyatiSaaS.API`)

**Controllers:** Auth, Associations, Supervisors, Drivers, Donors, Donations, Notifications, Dashboard, Reports

**Middleware:** ExceptionHandlingMiddleware, TenantResolutionMiddleware

---

## 3. Database Schema

### Core Tables

```sql
-- Tenants
CREATE TABLE Tenants (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Slug NVARCHAR(100) NOT NULL UNIQUE,
    LogoUrl NVARCHAR(500) NULL,
    ContactEmail NVARCHAR(256) NULL,
    ContactPhone NVARCHAR(20) NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    SubscriptionTier NVARCHAR(50) NULL DEFAULT 'Free',
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    IsDeleted BIT NOT NULL DEFAULT 0
);

-- Users
CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TenantId INT NOT NULL,
    FullName NVARCHAR(200) NOT NULL,
    Email NVARCHAR(256) NOT NULL,
    PasswordHash NVARCHAR(500) NOT NULL,
    PhoneNumber NVARCHAR(20) NULL,
    Role TINYINT NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    RefreshTokenHash NVARCHAR(500) NULL,
    RefreshTokenExpiry DATETIME2 NULL,
    TokenVersion INT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    IsDeleted BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_Users_TenantId FOREIGN KEY (TenantId) REFERENCES Tenants(Id),
    CONSTRAINT UQ_Users_TenantId_Email UNIQUE (TenantId, Email)
);

-- Associations
CREATE TABLE Associations (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TenantId INT NOT NULL,
    Name NVARCHAR(200) NOT NULL,
    City NVARCHAR(100) NULL,
    PhoneNumber NVARCHAR(20) NULL,
    Email NVARCHAR(256) NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    IsDeleted BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_Associations_TenantId FOREIGN KEY (TenantId) REFERENCES Tenants(Id)
);

-- Donations
CREATE TABLE Donations (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TenantId INT NOT NULL,
    AssociationId INT NOT NULL,
    DonorId INT NOT NULL,
    DriverId INT NULL,
    Category TINYINT NOT NULL,
    Status TINYINT NOT NULL DEFAULT 0,
    Amount DECIMAL(18,2) NULL,
    Description NVARCHAR(1000) NULL,
    ReceiptNumber NVARCHAR(50) NULL,
    DonationDate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CollectionDate DATETIME2 NULL,
    DeliveryDate DATETIME2 NULL,
    CreatedByUserId INT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    IsDeleted BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_Donations_TenantId FOREIGN KEY (TenantId) REFERENCES Tenants(Id),
    CONSTRAINT FK_Donations_AssociationId FOREIGN KEY (AssociationId) REFERENCES Associations(Id),
    CONSTRAINT FK_Donations_DonorId FOREIGN KEY (DonorId) REFERENCES Donors(Id),
    CONSTRAINT CK_Donations_CashAmount CHECK (Category = 1 OR Amount > 0)
);
```

### Critical Indexes

```sql
CREATE INDEX IX_Donations_TenantId_Date ON Donations
    (TenantId, DonationDate DESC)
    INCLUDE (AssociationId, DonorId, Status, Amount)
    WHERE IsDeleted = 0;

CREATE INDEX IX_Donations_TenantId_Status ON Donations
    (TenantId, Status, DonationDate DESC)
    WHERE IsDeleted = 0;

CREATE INDEX IX_Users_TenantId_Role ON Users
    (TenantId, Role)
    INCLUDE (FullName, Email, IsActive)
    WHERE IsDeleted = 0;
```

---

## 4. REST API Design

### Standard Response Envelope

```json
// Success (list)
{
  "data": [ ... ],
  "pagination": {
    "page": 1,
    "pageSize": 20,
    "totalCount": 1542,
    "totalPages": 78,
    "hasPrevious": false,
    "hasNext": true
  }
}

// Error
{
  "error": {
    "code": "VALIDATION_ERROR",
    "message": "One or more validation errors occurred",
    "details": {
      "amount": "Cash donation must have a positive amount"
    }
  },
  "traceId": "00-0ab3f4c5..."
}
```

### Complete Endpoint Map

```
AUTH                     DONATIONS               ASSOCIATIONS
POST   /auth/login       GET    /donations        GET    /associations
POST   /auth/register    POST   /donations        POST   /associations
POST   /auth/refresh     GET    /donations/{id}   GET    /associations/{id}
POST   /auth/logout      PATCH  /donations/{id}   PATCH  /associations/{id}
POST   /auth/change-pw   DELETE /donations/{id}   DELETE /associations/{id}
GET    /auth/me          PATCH  /{id}/status
                         POST   /{id}/assign-driver       SUB-RESOURCES
DONORS                   GET    /donations/stats          GET /{id}/supervisors
GET    /donors                                              POST /{id}/supervisors
POST   /donors          DASHBOARD                          GET /{id}/drivers
GET    /donors/{id}     GET    /dashboard/stats            POST /{id}/drivers
DELETE /donors/{id}     GET    /dashboard/monthly
GET    /{id}/donations
                          REPORTS
DRIVERS                  GET    /reports
GET    /drivers          POST   /reports/generate
GET    /drivers/{id}     GET    /reports/{id}
DELETE /drivers/{id}     GET    /reports/{id}/export
PATCH  /{id}/availability

NOTIFICATIONS
GET    /notifications
GET    /notifications/unread-count
PATCH  /notifications/{id}/read
PATCH  /notifications/read-all
```

### Filtering Convention

```
?status=Pending,Collected       IN list
?amountMin=1000&amountMax=50000 Range
?dateFrom=2026-01-01            Date range start
?dateTo=2026-05-19              Date range end
?search=keyword                 Full-text search
?sortBy=donationDate&sortDir=desc
```

---

## 5. Security Architecture

### Token Strategy

- **Access Token:** JWT, 8-hour expiry, stored in memory (JS variable)
- **Refresh Token:** Opaque, 7-day expiry, HttpOnly cookie, rotated on use
- **Theft Detection:** If a rotated token is reused → invalidate all sessions

### Auth Flow

```
Login → Server validates credentials
      → Generates AT (JWT with tenant_id, role, permissions)
      → Generates RT (random, stored hashed in DB)
      → Returns both to client

Client → Stores AT in memory
       → Stores RT in HttpOnly cookie
       → On 401: auto-refresh via Axios interceptor
       → Refresh: send AT + RT → server validates → rotates → returns new pair

Server → Validates JWT signature + expiry + jti blacklist
       → Extracts tenant_id from JWT (never trust client input)
       → Applies TenantId filter to all queries
```

### Authorization Matrix

```
Permission          SuperAdmin  Admin  Supervisor  Driver
─────────────────────────────────────────────────────────
donations:create        ✅       ✅       ✅        ❌
donations:read          ✅       ✅       ✅        ✅
donations:update        ✅       ✅       ✅        ❌
donations:delete        ✅       ❌       ❌        ❌
donors:manage           ✅       ✅       ❌        ❌
drivers:manage          ✅       ✅       ❌        ❌
reports:generate        ✅       ✅       ✅        ❌
settings:manage         ✅       ❌       ❌        ❌
users:manage            ✅       ❌       ❌        ❌
```

### Rate Limiting

```
Auth endpoints:   5 req/min per IP
API endpoints:   100 req/min per user
Report generate:  1 concurrent per user
Login attempts:   5 attempts → 15 min lockout
```

---

## 6. Real-time Notifications (SignalR)

### Hub Configuration

```csharp
public class NotificationHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        var tenantId = Context.User.FindFirst("tenant_id")?.Value;
        var userId = Context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        await Groups.AddToGroupAsync(Context.ConnectionId, $"tenant_{tenantId}");
        await Groups.AddToGroupAsync(Context.ConnectionId, $"user_{userId}");
    }
}
```

### Notification Push

```csharp
public class NotificationService
{
    private readonly IHubContext<NotificationHub> _hubContext;

    public async Task NotifyDonationCreatedAsync(Donation donation)
    {
        var dto = _mapper.Map<DonationDto>(donation);

        await _hubContext.Clients
            .Group($"tenant_{donation.TenantId}")
            .SendAsync("DonationCreated", dto);

        if (donation.DriverId.HasValue)
        {
            await _hubContext.Clients
                .Group($"user_{donation.Driver.UserId}")
                .SendAsync("DeliveryAssigned", dto);
        }
    }
}
```

### Frontend Connection

```javascript
const connection = new HubConnectionBuilder()
    .withUrl('/hubs/notifications', {
        accessTokenFactory: () => getAccessToken()
    })
    .withAutomaticReconnect()
    .build();

connection.on('DonationCreated', (data) => {
    notification.success({ message: `تبرع جديد: ${data.amount}` });
    refetchDashboard();
});
```

---

## 7. Caching Strategy

### Multi-Layer Architecture

```
Browser Cache ← CDN (Cloudflare) ← Nginx ← Redis ← SQL Buffer Pool
```

### Redis Cache Keys

| Pattern | TTL | Invalidated By |
|---------|-----|----------------|
| `dashboard:stats:{tenantId}` | 5 min | Any donation write |
| `donations:list:{tenantId}:*` | 2 min | Donation created/updated |
| `association:{tenantId}:{id}` | 10 min | Association updated |
| `settings:{tenantId}:{key}` | 60 min | Setting changed |
| `permissions:{userId}` | 15 min | Role changed |

### Cache-Aside Pattern

```csharp
public async Task<T?> GetOrCreateAsync<T>(
    string key, Func<Task<T>> factory, TimeSpan? ttl = null)
{
    ttl ??= TimeSpan.FromMinutes(5);
    var cached = await _redis.StringGetAsync(key);
    if (cached.HasValue)
        return JsonSerializer.Deserialize<T>(cached!);

    var data = await factory();
    if (data != null)
        await _redis.StringSetAsync(key, JsonSerializer.Serialize(data), ttl);
    return data;
}
```

---

## 8. Performance Optimization

### Database

- Covering filtered indexes on all query patterns
- DashboardCache materialized table (replaces live aggregation)
- No N+1 queries — use `Include` or `Select` projections
- Query Store enabled for regression detection

### API

- Response compression (Brotli)
- ETags for conditional requests
- Pagination on all list endpoints (max 100 per page)
- Sparse fields option (`?fields=id,name,amount`)
- Bulk endpoints for batch operations

### Frontend

- Route-level code splitting (`React.lazy`)
- Virtual scrolling for large tables (`react-window`)
- Debounced search inputs (300ms)
- `React.memo` for list items
- Bundle optimization (tree-shaking Ant Design)

---

## 9. Deployment Strategy

### Phase 1 — VPS (Docker Compose)

```yaml
services:
  nginx:        # Reverse proxy + static files
  backend:      # .NET 8 API (3-5 replicas)
  sql-server:   # SQL Server 2022
  redis:        # Cache + SignalR backplane
  certbot:      # SSL auto-renewal
  prometheus:   # Monitoring
  grafana:      # Dashboards
  loki:         # Log aggregation
```

### Nginx Config (Key Parts)

```nginx
# API proxy
location /api/ {
    proxy_pass http://backend;
    proxy_http_version 1.1;
    proxy_set_header Upgrade $http_upgrade;
    proxy_set_header Connection "upgrade";
    limit_req zone=api burst=20 nodelay;
}

# SignalR WebSocket
location /hubs/ {
    proxy_pass http://backend;
    proxy_http_version 1.1;
    proxy_set_header Upgrade $http_upgrade;
    proxy_set_header Connection "upgrade";
    proxy_read_timeout 86400s;
}

# SPA fallback
location / {
    try_files $uri $uri/ /index.html;
}
```

### CI/CD (GitHub Actions)

```yaml
jobs:
  test:          # dotnet test + npm run build
  build-and-push:# Docker build → GHCR
  deploy:        # SSH → docker compose pull && up -d
```

---

## 10. Scaling Strategy

### Phases

| Phase | Users | Infrastructure | Monthly Cost |
|-------|-------|---------------|-------------|
| 1 | 1K | 1 VPS (2 vCPU, 4GB) | ~$20 |
| 2 | 10K | 1 VPS (8 vCPU, 32GB) | ~$100 |
| 3 | 50K | 3 VPS (API cluster + DB) | ~$300 |
| 4 | 100K | 5 API + Read replicas + Redis | ~$800 |
| 5 | 1M+ | Azure App Service + SQL Hyperscale | ~$3K+ |

### When to Split into Microservices

- Different services need different deploy cadences
- A service needs its own scaling policy
- Team size > 5 makes monolith coordination painful
- Deploy takes > 30 minutes

---

## 11. Project Structure

### Backend

```
backend/
├── JamiyatiSaaS.sln
├── JamiyatiSaaS.Domain/
│   ├── Entities/          (11 files)
│   ├── Enums/             (4 files)
│   └── Interfaces/        (6 files)
├── JamiyatiSaaS.Application/
│   ├── DTOs/              (2 files)
│   ├── Interfaces/        (2 files)
│   ├── Services/          (9 files)
│   └── Validators/        (1 file)
├── JamiyatiSaaS.Infrastructure/
│   ├── Data/              (3 files)
│   └── Services/          (3 files)
└── JamiyatiSaaS.API/
    ├── Controllers/       (9 files)
    ├── Middleware/         (2 files)
    └── Program.cs
```

### Frontend

```
frontend/
├── src/
│   ├── api/               (2 files)
│   ├── components/common/ (1 file)
│   ├── contexts/          (1 file)
│   ├── hooks/
│   ├── layouts/           (2 files)
│   ├── pages/             (10 files)
│   └── styles/            (1 file)
├── index.html
├── package.json
└── vite.config.js
```

---

## 12. Key Code Snippets

### Program.cs (API Entry Point)

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog();
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => { /* JWT validation */ });
builder.Services.AddAuthorization();
builder.Services.AddApplication();
builder.Services.AddInfrastructure();
builder.Services.AddSignalR().AddRedisBackplane();
builder.Services.AddStackExchangeRedisCache();
builder.Services.AddResponseCompression();
builder.Services.AddRateLimiter();
builder.Services.AddCors();
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseExceptionHandling();
app.UseSerilogRequestLogging();
app.UseTenantResolution();
app.UseRateLimiter();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHub<NotificationHub>("/hubs/notifications");
app.MapHealthChecks("/health");

await app.RunAsync();
```

### AppDbContext (Multi-tenant Query Filters)

```csharp
public class AppDbContext : DbContext
{
    public int CurrentTenantId { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<Donation>().HasQueryFilter(e =>
            e.TenantId == CurrentTenantId && !e.IsDeleted);
        builder.Entity<Association>().HasQueryFilter(e =>
            e.TenantId == CurrentTenantId && !e.IsDeleted);
        // ... all tenant-scoped entities
    }
}
```

### AuthService (JWT + Refresh Token)

```csharp
public class AuthService : IAuthService
{
    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email);
        if (user == null || !PasswordService.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedException("Invalid credentials");

        var accessToken = _jwtService.GenerateAccessToken(user);
        var refreshToken = _jwtService.GenerateRefreshToken();

        user.RefreshTokenHash = BCrypt.HashPassword(refreshToken);
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
        await _unitOfWork.SaveChangesAsync();

        return new LoginResponse { AccessToken = accessToken, RefreshToken = refreshToken, ... };
    }
}
```

### DonationService (Business Logic)

```csharp
public class DonationService : IDonationService
{
    public async Task<DonationDto> CreateAsync(CreateDonationDto dto, int tenantId, int userId)
    {
        if (dto.Category == DonationCategory.Cash && dto.Amount <= 0)
            throw new DomainException("Cash donation must have a positive amount");

        var donation = _mapper.Map<Donation>(dto);
        donation.TenantId = tenantId;
        donation.CreatedByUserId = userId;
        donation.ReceiptNumber = await GenerateReceiptNumberAsync(tenantId);

        await _unitOfWork.Donations.AddAsync(donation);
        await _unitOfWork.SaveChangesAsync();

        await _notificationService.NotifyDonationCreatedAsync(donation);
        _logger.LogInformation("Donation {Id} created", donation.Id);

        return _mapper.Map<DonationDto>(donation);
    }

    public async Task UpdateStatusAsync(int id, string status, int tenantId)
    {
        var donation = await _context.Donations
            .FirstOrDefaultAsync(d => d.Id == id && d.TenantId == tenantId)
            ?? throw new NotFoundException("Donation not found");

        donation.Status = status switch
        {
            "Collected" => DonationStatus.Collected,
            "Delivered" => DonationStatus.Delivered,
            "Cancelled" => DonationStatus.Cancelled,
            _ => DonationStatus.Pending
        };
        if (donation.Status == DonationStatus.Collected) donation.CollectionDate = DateTime.UtcNow;
        if (donation.Status == DonationStatus.Delivered) donation.DeliveryDate = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync();
    }
}
```

### Frontend API Client (Axios with Auto-Refresh)

```javascript
import axios from 'axios';

let inMemoryToken = null;
let isRefreshing = false;
let failedQueue = [];

const api = axios.create({ baseURL: '/api' });

api.interceptors.request.use((config) => {
    if (inMemoryToken)
        config.headers.Authorization = `Bearer ${inMemoryToken}`;
    const tenantSlug = localStorage.getItem('tenantSlug');
    if (tenantSlug) config.headers['X-Tenant-Slug'] = tenantSlug;
    return config;
});

api.interceptors.response.use(
    response => response,
    async error => {
        const original = error.config;
        if (error.response?.status === 401 && !original._retry) {
            if (isRefreshing) {
                return new Promise((resolve, reject) => {
                    failedQueue.push({ resolve, reject });
                }).then(token => {
                    original.headers.Authorization = `Bearer ${token}`;
                    return api(original);
                });
            }
            original._retry = true;
            isRefreshing = true;
            try {
                const { data } = await axios.post('/api/auth/refresh', {
                    accessToken: inMemoryToken,
                    refreshToken: getCookie('refreshToken')
                });
                inMemoryToken = data.accessToken;
                setCookie('refreshToken', data.refreshToken, 7);
                failedQueue.forEach(q => q.resolve(data.accessToken));
                original.headers.Authorization = `Bearer ${data.accessToken}`;
                return api(original);
            } catch (err) {
                failedQueue.forEach(q => q.reject(err));
                logout();
                throw err;
            } finally {
                isRefreshing = false;
                failedQueue = [];
            }
        }
        return Promise.reject(error);
    }
);

export default api;
```

### Frontend Auth Context

```javascript
import { createContext, useContext, useState, useEffect } from 'react';
import api from '../api/client';

const AuthContext = createContext(null);

export function AuthProvider({ children }) {
    const [user, setUser] = useState(null);

    const login = async (email, password, tenantSlug) => {
        const { data } = await api.post('/auth/login', { email, password, tenantSlug });
        inMemoryToken = data.accessToken;
        setCookie('refreshToken', data.refreshToken, 7);
        localStorage.setItem('tenantSlug', data.user.tenantSlug);
        setUser(data.user);
        return data;
    };

    const logout = async () => {
        try { await api.post('/auth/logout'); } catch {}
        inMemoryToken = null;
        setUser(null);
    };

    return (
        <AuthContext.Provider value={{ user, login, logout }}>
            {children}
        </AuthContext.Provider>
    );
}

export const useAuth = () => useContext(AuthContext);
```

---

## Architecture Decision Records

| Decision | Choice | Rationale |
|----------|--------|-----------|
| Multi-tenancy | Shared DB + TenantId | Simple ops, EF query filters enforce isolation |
| Auth | JWT + refresh rotation | Stateless, scalable, theft detection |
| Real-time | SignalR | Native ASP.NET, WebSocket fallback |
| State management | Context + local state | Sufficient for scale, no Redux overhead |
| UI library | Ant Design | RTL support, Arabic-ready |
| Caching | Redis | Distributed, SignalR backplane |
| Validation | FluentValidation | Declarative, composable, testable |
| API style | RESTful | Universal, cacheable, simple |
| Deployment | Docker Compose → Azure | Start simple, migrate when needed |

---

*Generated from JamiyatiSaaS architecture conversation — May 2026*
