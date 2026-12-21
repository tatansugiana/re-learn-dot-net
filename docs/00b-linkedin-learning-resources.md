# LinkedIn Learning Resource Guide (Grounding Knowledge Base)

Curated LinkedIn Learning courses mapped to the `PaymentHub-Bank-BTN` (.NET 10) re-learning roadmap, using your organization portal ID (`u=387216868`).

> **Note on catalog availability**: Direct links below use verified LinkedIn Learning slugs with `?u=387216868`. Search links are included so you can always pick the newest **.NET 8 / 9 / 10** edition available in your organization's catalog.

---

## 1. Filtering Advice for Your Background

Because you are a **Java / Go engineer** and a **2015 .NET veteran**:

- **Skip**: Beginner *"C# Essential Training"*, basic OOP/classes/loops, and intro Visual Studio tours. You already know the fundamentals.
- **Prioritize**: Modern C# (LINQ, async/await, pattern matching, nullable refs), ASP.NET Core hosting/DI/middleware, EF Core, Blazor Server, and xUnit.
- **Version rule**: **.NET 8 / .NET 9** courses transfer **~95% cleanly to .NET 10**. Hosting (`WebApplication`), DI lifetimes, middleware ordering, EF Core LINQ translation, Blazor Server circuits, and xUnit fundamentals are virtually identical.

---

## 2. Recommended Courses Mapped to Modules 1–6

### Module 1 — Modern C#, LINQ & Async

| Course | Instructor / Source | What to Focus On | Link |
| --- | --- | --- | --- |
| **C#: Advanced Practices** | Mika Dumont / Microsoft .NET | Advanced LINQ composition, EF + LINQ remote queries, `async`/`await`, `Task` composition, async exceptions, async vs multithreading | [Open Course](https://www.linkedin.com/learning/c-sharp-advanced-practices?u=387216868) |
| **Advanced C# Programming Concepts** | Joe Marini | Modern C# syntax improvements, delegates, lambdas, patterns | [Search in Portal](https://www.linkedin.com/learning/search?keywords=Advanced%20C%23%20Programming%20Concepts&u=387216868) |
| **LINQ with C# Essential Training** *(optional)* | LinkedIn Learning | Targeted refresher on query operators & expression trees | [Search in Portal](https://www.linkedin.com/learning/search?keywords=LINQ%20with%20C%23%20Essential%20Training&u=387216868) |

### Module 2 — ASP.NET Core Hosting, DI, Middleware & Auth

| Course / Path | Instructor / Source | What to Focus On | Link |
| --- | --- | --- | --- |
| **Become an ASP.NET Core Developer** *(Learning Path)* | LinkedIn Learning | Cherry-pick Web API, DI, middleware & security modules; skip intro fluff | [Search in Portal](https://www.linkedin.com/learning/search?keywords=Become%20an%20ASP.NET%20Core%20Developer&u=387216868) |
| **Building Web APIs with ASP.NET Core** | Christian Wenz *(pick latest .NET 8+ edition)* | RESTful endpoints, controllers vs Minimal APIs, HTTP pipeline, request/response handling | [Search in Portal](https://www.linkedin.com/learning/search?keywords=Building%20Web%20APIs%20with%20ASP.NET%20Core&u=387216868) |
| **ASP.NET Core: Dependency Injection** | LinkedIn Learning | `Transient` / `Scoped` / `Singleton` lifetimes, registering in `Program.cs`, avoiding captive dependencies | [Search in Portal](https://www.linkedin.com/learning/search?keywords=ASP.NET%20Core%20Dependency%20Injection&u=387216868) |
| **ASP.NET Core Identity: Authorization Management** | LinkedIn Learning | Auth middleware, JWT Bearer, `[Authorize]`, role/policy-based access control | [Search in Portal](https://www.linkedin.com/learning/search?keywords=ASP.NET%20Core%20Identity%20Authorization%20Management&u=387216868) |

### Module 3 — EF Core & Data Access

| Course | Instructor / Source | What to Focus On | Link |
| --- | --- | --- | --- |
| **Introducing Entity Framework** / **Entity Framework Core** | Richard Goforth *(or latest EF Core edition)* | `DbContext`, Fluent API entity configuration, LINQ-to-SQL translation, change tracking, existing DBs & migrations | [Search in Portal](https://www.linkedin.com/learning/search?keywords=Entity%20Framework%20Core&u=387216868) |

### Module 5 — Microservices & Containers

| Course | Instructor / Source | What to Focus On | Link |
| --- | --- | --- | --- |
| **.NET Microservices for Azure Developers** | LinkedIn Learning | **Skip Azure deployment chapters**; focus on ASP.NET Core microservice boundaries, Dockerization, sync/async inter-service communication, testing | [Open Course](https://www.linkedin.com/learning/net-microservices-for-azure-developers?u=387216868) |
| **Advanced Azure Microservices with .NET for Developers** *(optional)* | LinkedIn Learning | Follow-up on distributed .NET patterns & resilience | [Search in Portal](https://www.linkedin.com/learning/search?keywords=Advanced%20Azure%20Microservices%20with%20.NET&u=387216868) |

### Module 6 — Blazor Server & xUnit

| Course | Instructor / Source | What to Focus On | Link |
| --- | --- | --- | --- |
| **Blazor: Getting Started** | Richard Goforth | Focus on **Blazor Server** (SignalR circuit model), component lifecycle, data binding, routing, DI, debugging & testing | [Open Course](https://www.linkedin.com/learning/blazor-getting-started?u=387216868) |
| **C# Unit Testing with xUnit** | Jesse Freeman *(or latest .NET edition)* | `[Fact]` / `[Theory]`, assertions, mocking, TDD workflows | [Search in Portal](https://www.linkedin.com/learning/search?keywords=xUnit%20.NET&u=387216868) |

---

## 3. Priority Watch Order (Fastest Path — ~10–14 Hours Total)

Recommended cadence: **watch 1 focused topic → immediately do the matching lab module & read the real PaymentHub files**.

1. **C#: Advanced Practices** (~2–3 hrs) → Complete **Module 1** exercises in [Module01Exercises.cs](file:///c:/Users/tatan.sugiana/eureka/re-learn-dot-net/src/Module01.ModernCSharp/Exercises/Module01Exercises.cs)
2. **Building Web APIs with ASP.NET Core** *(latest .NET 8+ edition)* + **ASP.NET Core: Dependency Injection** (~3–4 hrs) → **Module 2** (`Program.cs`, `Startup.cs`, middleware, DI lifetimes)
3. **Entity Framework Core** (~2–3 hrs) → **Module 3** (`IRepository`, `BaseRepository`, `SKNCreditTransactionOutRepository`)
4. **C# Unit Testing with xUnit** (~1–2 hrs) → Apply TDD habits across Modules 1–6
5. **.NET Microservices for Azure Developers** *(core chapters only)* (~1–2 hrs) → **Module 5** (Gateway + service boundaries + Docker Compose)
6. **Blazor: Getting Started** *(Blazor Server sections)* (~2 hrs) → **Module 6** (`PaymentHub.Web.UI`)

---

## 4. Gaps LinkedIn Learning Does NOT Cover Well

Don't waste time searching LinkedIn Learning for these—we will cover them directly through our hands-on lab and real `PaymentHub-Bank-BTN` walkthroughs:

- **Ocelot API Gateway** (`Gateway/Service/PaymentHub.Gateway` — routes, QoS, `Oc-Client` rate limiting)
- **Dapper & `linq2db.EntityFrameworkCore`** + PaymentHub's custom `Pci.CommonLib.EFRepository` and `Pci.CommonLib.DapperRepository`
- **`BackgroundService` / `IHostedService` bank adapter workers** (e.g., [SknCbsAdapterBackGroundService.cs](file:///c:/Users/tatan.sugiana/projects/btn/src/PaymentHub-Bank-BTN/AdapterServices/SKNCBSAdapterService/APIs/Pci.Skn.Cbs.Credit.Adapter.APIs/HostedServices/SknCbsAdapterBackGroundService.cs))
- **Telerik UI for Blazor** components & grids (`WebApps/PaymentHubWebUI/WebUI/PaymentHub.Web.UI`)
- **Serilog structured logging** (`Pci.Common.Logging.Library`), **`StackExchange.Redis`** (`Pci.Common.Redis.Library`), and **HashiCorp Vault** (`Inggit.Vault.Lib`)
- **Payment domain & bank messaging**: SKN (`Pci.SpkAdapter.Serializer`), BI-RTGS / SWIFT (`SwiftNet`), and Core Banking adapter contracts
