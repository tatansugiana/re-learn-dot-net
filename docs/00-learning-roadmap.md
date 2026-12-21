# PaymentHub-Bank-BTN — .NET 10 Re-Learning Roadmap

Tailored guide to re-learn C# and .NET Core / .NET 10 specifically for maintaining and developing features in `C:\Users\tatan.sugiana\projects\btn\src\PaymentHub-Bank-BTN`.

---

## 1. Codebase Snapshot (What You're Stepping Into)

- **Runtime & Build**: **.NET 10** (`net10.0`, SDK `10.0.400` in [global.json](file:///C:/Users/tatan.sugiana/projects/btn/src/PaymentHub-Bank-BTN/global.json); local SDKs `10.0.403–10.0.405` installed), Central Package Management ([Directory.Packages.props](file:///C:/Users/tatan.sugiana/projects/btn/src/PaymentHub-Bank-BTN/Directory.Packages.props)), shared build settings ([Directory.Build.props](file:///C:/Users/tatan.sugiana/projects/btn/src/PaymentHub-Bank-BTN/Directory.Build.props)), and the modern `.slnx` solution ([PaymentHub.slnx](file:///C:/Users/tatan.sugiana/projects/btn/src/PaymentHub-Bank-BTN/PaymentHub.slnx)).
- **Architecture**: Microservices + API Gateway + Adapters + Blazor Server UI:
  1. **API Gateway**: `Gateway/Service/PaymentHub.Gateway` (**Ocelot** routing & rate limiting)
  2. **Microservices** (`MicroServices/*`): `Administrasi`, `References (LoaderData)`, `RTGSSystem`, `SKNSystem` (Credit & Debit/Return), `Syncronize` — each split into `APIs` → `Services` → `Repositories` → `Entities`
  3. **Adapter Services** (`AdapterServices/*`): Long-running background workers bridging Core Banking (CBS), BI-RTGS (STPG/SWIFT), and SKN (SPK)
  4. **Web UI** (`WebApps/PaymentHubWebUI`): **Blazor Server** + **Telerik UI for Blazor**, calling APIs through the gateway
  5. **Shared Libraries** (`Library/*`): Custom EF Core & Dapper repositories, Serilog logging, Redis cache, HTTP client helpers, HashiCorp Vault, SKN message serializers/validators
  6. **Tests & Infra**: **xUnit** E2E tests (`tests/PaymentHub.Dke.E2E.Tests`), Docker Compose per service, plus helper scripts (`scripts/paymenthub_dotnet.py`, `scripts/paymenthub_docker.py`)

---

## 2. Key Repo Quirks & Gotchas

Keep these codebase-specific conventions in mind while studying and writing code:

1. **Suppressed nullable & compiler warnings**: [Directory.Build.props](file:///C:/Users/tatan.sugiana/projects/btn/src/PaymentHub-Bank-BTN/Directory.Build.props) suppresses `CS8600`–`CS8625` (plus `CS4014`, `CS8629`, and others), so null-reference issues and unawaited calls won't always warn at compile time.
2. **Npgsql legacy timestamp switches**: `Program.cs` sets `AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true)` and `AppContext.SetSwitch("Npgsql.DisableDateTimeInfinityConversions", true)` before Npgsql is touched so `DateTime` maps to `timestamp without time zone` (see [Pci.Administrasi.APIs/Program.cs](file:///C:/Users/tatan.sugiana/projects/btn/src/PaymentHub-Bank-BTN/MicroServices/Administrasi/APIs/Pci.Administrasi.APIs/Program.cs)).
3. **Mixed hosting styles**: APIs and the Gateway use minimal-host `WebApplication.CreateBuilder`, while Blazor UI still uses `Host.CreateDefaultBuilder` + `Startup.cs`.
4. **Custom `ConfigurationDictionary`**: Configuration values from `appsettings.json`, `.env`, environment variables, and Vault (`Inggit.Vault.Lib`) are loaded into `ConfigurationDictionary` rather than relying solely on `IOptions<T>`.
5. **Standardized `ResponseModel` & bubbling exceptions**: Repositories and services do not swallow exceptions; unhandled errors bubble up to `UseExceptionHandler`, which logs them and returns HTTP 500 with `{"code": "99", "message": "..."}` (string values expected by the WebUI `HttpService`). Normal responses return `ResponseModel { Success, Code, Message, Result }`.
6. **Manual `.ToDto()` / `.ToEntity()` mapping**: There is no AutoMapper—mapping is done via explicit extension methods.

---

## 3. Tailored Re-Learning Roadmap (6 Modules)

### Module 1 — Modern C# Refresher (C# 10–14 idioms used here)

Focus on:
- `async` / `await`, `Task`, `Task<T>`, and propagating `CancellationToken` cleanly (avoiding `.Wait()` / `.Result` deadlocks)
- Generics (`BaseController<TEntity, TDto>`, `IRepository<T>`) & delegates (`Func<TEntity, TDto>`)
- Extension methods (used heavily for DI registration and manual DTO mapping like `.ToDto()` / `.ToEntity()`)
- Nullable reference types (`string?`, `?.`, `??`) — paying extra attention because `CS8600`–`CS8625` are suppressed in [Directory.Build.props](file:///C:/Users/tatan.sugiana/projects/btn/src/PaymentHub-Bank-BTN/Directory.Build.props)
- LINQ & `Expression<Func<T, bool>>` (used for dynamic query predicates translated to SQL)

**Read in repo**:
- [BaseController.cs](file:///C:/Users/tatan.sugiana/projects/btn/src/PaymentHub-Bank-BTN/MicroServices/Administrasi/APIs/Pci.Administrasi.APIs/Controllers/BaseController.cs)
- [BranchService.cs](file:///C:/Users/tatan.sugiana/projects/btn/src/PaymentHub-Bank-BTN/MicroServices/Administrasi/Services/Pci.Administrasi.Services/Branch/BranchService.cs)

---

### Module 2 — ASP.NET Core Hosting, DI, Config & Middleware

Focus on:
- **Two hosting styles in this repo**:
  - Minimal-host `WebApplication.CreateBuilder` in APIs/Gateway ([Pci.Administrasi.APIs/Program.cs](file:///C:/Users/tatan.sugiana/projects/btn/src/PaymentHub-Bank-BTN/MicroServices/Administrasi/APIs/Pci.Administrasi.APIs/Program.cs))
  - Classic `Host.CreateDefaultBuilder` + `Startup.cs` in Blazor UI ([PaymentHub.Web.UI/Program.cs](file:///C:/Users/tatan.sugiana/projects/btn/src/PaymentHub-Bank-BTN/WebApps/PaymentHubWebUI/WebUI/PaymentHub.Web.UI/Program.cs), [Startup.cs](file:///C:/Users/tatan.sugiana/projects/btn/src/PaymentHub-Bank-BTN/WebApps/PaymentHubWebUI/WebUI/PaymentHub.Web.UI/Startup.cs))
- **Dependency Injection lifetimes**: `AddTransient`, `AddScoped`, `AddSingleton`, and creating manual scopes (`IServiceScopeFactory.CreateAsyncScope()`) inside background services
- **Middleware pipeline order**: Request logging (`UsePciRequestLogging`) → Global exception handling (`UseExceptionHandler` returning `{"code": "99", "message": "..."}`) → HTTPS → `UseAuthentication` → `UseAuthorization` → `MapControllers`
- **Configuration & Secrets**: `appsettings.json` + `.env` + environment variables + Vault (`Inggit.Vault.Lib`) loaded into `ConfigurationDictionary`
- **Auth**: JWT Bearer (`[Authorize]`) + LDAP (`Novell.Directory.Ldap` / `System.DirectoryServices`)

**Read in repo**:
- [ApplicationServicesCollectionExtensions.cs](file:///C:/Users/tatan.sugiana/projects/btn/src/PaymentHub-Bank-BTN/MicroServices/Administrasi/APIs/Pci.Administrasi.APIs/Services/ApplicationServices/ApplicationServicesCollectionExtensions.cs)
- [CacheServicesCollectionExtensions.cs](file:///C:/Users/tatan.sugiana/projects/btn/src/PaymentHub-Bank-BTN/MicroServices/Administrasi/APIs/Pci.Administrasi.APIs/Services/ApplicationServices/CacheServicesCollectionExtensions.cs)

---

### Module 3 — Data Access: EF Core 10, Dapper, Multi-DB & Redis

Focus on:
- **Repository & Unit of Work pattern**: `IRepository<T>` + `IUnitOfWork` + `BaseRepository<T>` inside `Library/CommonLib/Pci.CommonLib.EFRepository`
- **Multi-database abstraction**: `DBEngine` switches between PostgreSQL (`Npgsql`), SQL Server (`SqlServer`), and Oracle (`Oracle.EntityFrameworkCore`) via `IContextProvider` (and note the Npgsql legacy timestamp switches in `Program.cs`)
- **LINQ-to-SQL performance**: Server-side pagination (`PageRequest` / `PageResponse`), `Expression<Func<T, bool>>` filtering, and index-friendly date range queries (`>= from && < to` instead of `.Date ==`)
- **Dapper & Bulk Ops**: `Pci.CommonLib.DapperRepository` for raw SQL and `linq2db.EntityFrameworkCore` for bulk inserts/updates
- **Caching**: `IMemoryCache` + `StackExchange.Redis` (`Pci.Common.Redis.Library`)

**Read in repo**:
- [BranchRepository.cs](file:///C:/Users/tatan.sugiana/projects/btn/src/PaymentHub-Bank-BTN/MicroServices/Administrasi/Repository/Pci.Administrasi.Repositories/Branch/BranchRepository.cs)
- [SKNCreditTransactionOutRepository.cs](file:///C:/Users/tatan.sugiana/projects/btn/src/PaymentHub-Bank-BTN/MicroServices/SKNSystem/Repository/Pci.SKNService.Repository/SKNCreditTransactionOut/SKNCreditTransactionOutRepository.cs)

---

### Module 4 — Vertical Slice Walkthrough (How Features Are Built)

Trace one complete feature across all layers before writing your first PR:
1. **Entity & DbContext** (`*.Entities`)
2. **Repository** (`*.Repositories` — inherits `BaseRepository<TEntity>`)
3. **Service + Manual Mapping** (`*.Services` — inherits `BaseService<TEntity>`, maps to shared DTOs in `Pci.Common.Shared.Library`)
4. **Controller** (`*.APIs` — inherits `BaseController<TEntity, TDto>`, returns `ResponseModel { Success, Code, Message, Result }`)
5. **DI Registration** (`ApplicationServicesCollectionExtensions.cs`)
6. **Gateway Route** (`Gateway/Service/PaymentHub.Gateway/Routes/...`)

**Trace this clean example first**:
- [BranchController.cs](file:///C:/Users/tatan.sugiana/projects/btn/src/PaymentHub-Bank-BTN/MicroServices/Administrasi/APIs/Pci.Administrasi.APIs/Controllers/BranchController.cs) → [BranchService.cs](file:///C:/Users/tatan.sugiana/projects/btn/src/PaymentHub-Bank-BTN/MicroServices/Administrasi/Services/Pci.Administrasi.Services/Branch/BranchService.cs) → [BranchRepository.cs](file:///C:/Users/tatan.sugiana/projects/btn/src/PaymentHub-Bank-BTN/MicroServices/Administrasi/Repository/Pci.Administrasi.Repositories/Branch/BranchRepository.cs)

---

### Module 5 — API Gateway (Ocelot) & Background Adapter Workers

Focus on:
- **Ocelot Gateway**: Route configuration files under `Gateway/Service/PaymentHub.Gateway/Routes/`, downstream routing, QoS, and rate limiting (`Oc-Client` header)
- **Hosted/Background Services**: `BackgroundService`, `ExecuteAsync(CancellationToken)`, `Task.Yield()`, `CreateAsyncScope()`, graceful shutdown (`StopAsync`), and failing fast on misconfiguration
- **External Integrations**: Typed `HttpClient` (`IHttpClientFactory`), SOAP/WCF (`System.ServiceModel.*`), SFTP (`SSH.NET`), and custom bank message serializers (`SwiftNet`, `Pci.SpkAdapter.Serializer`)

**Read in repo**:
- [PaymentHub.Gateway/Program.cs](file:///C:/Users/tatan.sugiana/projects/btn/src/PaymentHub-Bank-BTN/Gateway/Service/PaymentHub.Gateway/Program.cs)
- [SknCbsAdapterBackGroundService.cs](file:///C:/Users/tatan.sugiana/projects/btn/src/PaymentHub-Bank-BTN/AdapterServices/SKNCBSAdapterService/APIs/Pci.Skn.Cbs.Credit.Adapter.APIs/HostedServices/SknCbsAdapterBackGroundService.cs)

---

### Module 6 — Blazor Server UI, Reporting, Logging & Testing

Focus on:
- **Blazor Server**: Razor components (`.razor`), lifecycle (`OnInitializedAsync`, `StateHasChanged`), SignalR circuit state, JS Interop (`Microsoft.JSInterop`), and **Telerik UI for Blazor** grids/forms
- **Web Service Clients**: `Administrasi.Web.Service`, `Skn.Web.Service`, `Rtgs.Web.Service` calling APIs via `AddPciGatewayHttpServices()`
- **Reports & Exports**: `ClosedXML` / `ExcelDataReader` (Excel) and `iText` / `Telerik.Documents` (PDF)
- **Observability & Testing**: Serilog structured logging (`Pci.Common.Logging.Library` + `X-Request-Id`), **xUnit** ([PaymentHub.Dke.E2E.Tests.csproj](file:///C:/Users/tatan.sugiana/projects/btn/src/PaymentHub-Bank-BTN/tests/PaymentHub.Dke.E2E.Tests/PaymentHub.Dke.E2E.Tests.csproj)), and local running via `scripts/paymenthub_dotnet.py` or Docker Compose

---

## 4. Starting Options

- **Option A — Hands-on mini-sandbox**: Build a tiny `.NET 10` practice project in `re-learn-dot-net` mirroring PaymentHub's `BaseController → Service → EF/Dapper Repo → BackgroundService → xUnit` pattern, one module at a time with exercises.
- **Option B — Guided codebase deep-dive**: Walk through a real end-to-end flow inside `PaymentHub-Bank-BTN` (e.g., `Branch` CRUD or an `SKN` transaction from Blazor UI → Ocelot → Microservice → Adapter).
- **Option C — Both**: Quick concept drill + mini-exercise in `re-learn-dot-net`, then immediately map it back to the real PaymentHub files.
