# Module 1 — Modern C# (.NET 10 / C# 14) Refresher

Tailored for a **Java / Go engineer** and **2015 .NET veteran** stepping into `C:\Users\tatan.sugiana\projects\btn\src\PaymentHub-Bank-BTN`.

---

## 1. 2015 C# / Java / Go → .NET 10 Cheat Sheet

| Concept | 2015 C# / .NET Framework | Java | Go | Modern C# (.NET 10 / PaymentHub) |
| --- | --- | --- | --- | --- |
| **Project & Dependencies** | Verbose `.csproj` + `packages.config` + `.sln` | Maven `pom.xml` `<dependencyManagement>` / Gradle | `go.mod` + `go.sum` | SDK-style `.csproj` + `Directory.Packages.props` (Central Package Management) + `.slnx` |
| **Build Defaults** | Per-project settings & manual `using`s | Parent POM | Module defaults | `Directory.Build.props` (`<TargetFramework>net10.0</TargetFramework>`) + `<ImplicitUsings>` |
| **Namespaces** | `namespace Foo { ... }` (extra indent) | `package foo;` | `package foo` | File-scoped: `namespace Foo;` (no braces) |
| **Object Construction** | `new BranchDto { Code = "001" }` | `new BranchDto()` / builder | `BranchDto{Code: "001"}` | Target-typed `new()` (e.g., `=> new() { Code = entity.Code }`) |
| **Nullability** | All reference types implicitly nullable | `Optional<T>` / `@Nullable` | `*string` (pointer vs value) | Nullable reference types: `string?`, `?.`, `??`, `is not null` |
| **DTO Mapping** | AutoMapper or verbose helper classes | MapStruct / manual mapper | Manual conversion funcs | Static extension methods (`entity.ToDto()`, `dto.ToEntity()`) — **no AutoMapper** in PaymentHub |
| **Query Predicates** | LINQ-to-Objects / EF6 lambdas | JPA `Specification<T>` / QueryDSL | SQL query builder strings | `Func<T, bool>` (in-memory delegate) vs `Expression<Func<T, bool>>` (SQL-translatable AST) |
| **Multiple Returns** | `out` params or custom DTO | `record` / wrapper class | `(items, total, err)` | Named tuples: `Task<(List<T> Items, int TotalCount)>` |
| **Async & Cancellation** | `Task`, often no token or `.Result` | `CompletableFuture` / Virtual Threads | `context.Context` | `async`/`await` + `CancellationToken` threaded end-to-end |
| **Async Resource Cleanup** | `using (...)` (`IDisposable`) | `try-with-resources` | `defer res.Close()` | `await using var scope = ...;` (`IAsyncDisposable`) |
| **Conditional Catch** | `catch (Exception ex) { if (...) throw; }` | `catch` + rethrow | `if errors.Is(err, context.Canceled)` | Exception filters: `catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)` |
| **Collection Literals** | `new List<string> { "A", "B" }` | `List.of("A", "B")` | `[]string{"A", "B"}` | Collection expressions: `["A", "B"]` |
| **Primary Constructors** | Full constructor + field boilerplate | `record Foo(int X)` | Struct literal | `sealed class FakeAsyncScope(Action onDispose) : IAsyncDisposable` |

### Two Crucial Traps to Notice Immediately

1. **Suppressed nullable warnings in PaymentHub**:
   [Directory.Build.props](file:///C:/Users/tatan.sugiana/projects/btn/src/PaymentHub-Bank-BTN/Directory.Build.props) disables `CS8600`–`CS8625` (plus `CS4014` unawaited task warnings and `CS8629` nullable value-type `.Value`). In our lab (`re-learn-dot-net`), `<Nullable>enable</Nullable>` stays **strict** so the compiler trains your muscle memory—when editing PaymentHub, assume null warnings are muted and guard defensively.
2. **`Func<T, bool>` vs `Expression<Func<T, bool>>`**:
   - `IEnumerable<T>.Where(Func<T, bool>)` compiles to IL and runs **in memory** (pulls the whole table if called too early on EF Core!).
   - `IQueryable<T>.Where(Expression<Func<T, bool>>)` builds an **expression tree** that EF Core translates to SQL `WHERE ...`.
   - In [SKNCreditTransactionOutRepository.cs](file:///C:/Users/tatan.sugiana/projects/btn/src/PaymentHub-Bank-BTN/MicroServices/SKNSystem/Repository/Pci.SKNService.Repository/SKNCreditTransactionOut/SKNCreditTransactionOutRepository.cs), notice the index-friendly day-range pattern: instead of `x.ValueDate.Date == valueDate.Date` (which defeats indexes), it precomputes `valueDateFrom = valueDate.Date` and `valueDateTo = valueDateFrom.AddDays(1)` and filters with range comparisons.

---

## 2. Codebase Mapping (Real Files in PaymentHub-Bank-BTN)

Read these in order alongside the lab code:

1. **Entity & DTOs** (file-scoped namespace + nullable reference properties + `EnumApprovalStatus`):
   - [BranchEntity.cs](file:///C:/Users/tatan.sugiana/projects/btn/src/PaymentHub-Bank-BTN/MicroServices/Administrasi/Entity/Pci.Administrasi.Entities/Domains/Branch/BranchEntity.cs)
   - [BranchDto.cs](file:///C:/Users/tatan.sugiana/projects/btn/src/PaymentHub-Bank-BTN/Library/Common/Pci.Common.Shared.Library/Models/Dtos/Administrasi/Branch/BranchDto.cs)
   - [BranchViewDto.cs](file:///C:/Users/tatan.sugiana/projects/btn/src/PaymentHub-Bank-BTN/Library/Common/Pci.Common.Shared.Library/Models/Dtos/Administrasi/Branch/BranchViewDto.cs)
2. **Manual Mapping via Extension Methods** (expression-bodied members + target-typed `new()`):
   - [BranchMapping.cs](file:///C:/Users/tatan.sugiana/projects/btn/src/PaymentHub-Bank-BTN/MicroServices/Administrasi/Services/Pci.Administrasi.Services/Mappings/BranchMapping.cs)
3. **Service Layer** (`GetValueOrDefault` dictionary lookup + null check before passing key):
   - [BranchService.cs](file:///C:/Users/tatan.sugiana/projects/btn/src/PaymentHub-Bank-BTN/MicroServices/Administrasi/Services/Pci.Administrasi.Services/Branch/BranchService.cs)
4. **Generic Base Controller & Delegates** (`BaseController<TEntity, TDto>` taking `Func<TEntity, TDto>` and `Func<TDto, TEntity>`):
   - [BaseController.cs](file:///C:/Users/tatan.sugiana/projects/btn/src/PaymentHub-Bank-BTN/MicroServices/Administrasi/APIs/Pci.Administrasi.APIs/Controllers/BaseController.cs)
5. **Generic Repository & Named Tuple Paging** (`Task<(List<T> Items, int TotalCount)>` + `CancellationToken` + `Expression<Func<T, bool>>`):
   - [IRepository.cs](file:///C:/Users/tatan.sugiana/projects/btn/src/PaymentHub-Bank-BTN/Library/CommonLib/Pci.CommonLib.EFRepository/EntityFramework/Repository/IRepository.cs)
   - [SKNCreditTransactionOutRepository.cs](file:///C:/Users/tatan.sugiana/projects/btn/src/PaymentHub-Bank-BTN/MicroServices/SKNSystem/Repository/Pci.SKNService.Repository/SKNCreditTransactionOut/SKNCreditTransactionOutRepository.cs)
6. **Background Worker Idioms** (`await using var scope`, `CancellationToken stoppingToken`, exception filter `when (stoppingToken.IsCancellationRequested)`):
   - [SknCbsAdapterBackGroundService.cs](file:///C:/Users/tatan.sugiana/projects/btn/src/PaymentHub-Bank-BTN/AdapterServices/SKNCBSAdapterService/APIs/Pci.Skn.Cbs.Credit.Adapter.APIs/HostedServices/SknCbsAdapterBackGroundService.cs)

---

## 3. Hands-On Lab Walkthrough

### Solution Layout (in `re-learn-dot-net`)

- [PaymentHubLab.slnx](file:///c:/Users/tatan.sugiana/eureka/re-learn-dot-net/PaymentHubLab.slnx) — modern `.slnx` solution
- [Directory.Build.props](file:///c:/Users/tatan.sugiana/eureka/re-learn-dot-net/Directory.Build.props) & [Directory.Packages.props](file:///c:/Users/tatan.sugiana/eureka/re-learn-dot-net/Directory.Packages.props) — mirrors PaymentHub's central build & package management
- **Reference Implementation**:
  - [BranchModels.cs](file:///c:/Users/tatan.sugiana/eureka/re-learn-dot-net/src/Module01.ModernCSharp/Domain/BranchModels.cs)
  - [BranchMapping.cs](file:///c:/Users/tatan.sugiana/eureka/re-learn-dot-net/src/Module01.ModernCSharp/Mappings/BranchMapping.cs)
  - [InMemoryRepository.cs](file:///c:/Users/tatan.sugiana/eureka/re-learn-dot-net/src/Module01.ModernCSharp/Data/InMemoryRepository.cs)
  - [BranchService.cs](file:///c:/Users/tatan.sugiana/eureka/re-learn-dot-net/src/Module01.ModernCSharp/Services/BranchService.cs)
- **Exercises & Tests**:
  - [Module01Exercises.cs](file:///c:/Users/tatan.sugiana/eureka/re-learn-dot-net/src/Module01.ModernCSharp/Exercises/Module01Exercises.cs)
  - [ReferencePatternTests.cs](file:///c:/Users/tatan.sugiana/eureka/re-learn-dot-net/tests/Module01.ModernCSharp.Tests/ReferencePatternTests.cs)
  - [Module01ExercisesTests.cs](file:///c:/Users/tatan.sugiana/eureka/re-learn-dot-net/tests/Module01.ModernCSharp.Tests/Module01ExercisesTests.cs)

### Running Tests

```powershell
dotnet test PaymentHubLab.slnx
```

If you are offline and want to restore strictly from your local NuGet cache:

```powershell
dotnet restore PaymentHubLab.slnx --source "$env:USERPROFILE\.nuget\packages"
dotnet test PaymentHubLab.slnx --no-restore
```

### Your 4 Exercises

Open [Module01Exercises.cs](file:///c:/Users/tatan.sugiana/eureka/re-learn-dot-net/src/Module01.ModernCSharp/Exercises/Module01Exercises.cs) and implement each method one by one. For each exercise, remove `Skip = "..."` from the matching `[Fact]` in [Module01ExercisesTests.cs](file:///c:/Users/tatan.sugiana/eureka/re-learn-dot-net/tests/Module01.ModernCSharp.Tests/Module01ExercisesTests.cs) and re-run `dotnet test PaymentHubLab.slnx`:

1. **Exercise 1 — `MapBranchesToViewDtos`**: Map branches using `ToViewDto`, safely resolving `CityName` with `GetValueOrDefault` and falling back to `"UNKNOWN"` when `City` is `null` or missing.
2. **Exercise 2 — `BuildBranchFilter`**: Return a single null-safe `Expression<Func<BranchEntity, bool>>` predicate matching optional `cityCode` (case-insensitive) and optional `status`.
3. **Exercise 3 — `GetApprovedBranchesPageAsync`**: Call `repo.GetPagedAsync(...)` for `EnumApprovalStatus.Approved` ordered ascending by `Code`, and return `(List<BranchDto> Items, int TotalCount)`.
4. **Exercise 4 — `ProcessBatchesWithScopeAsync`**: Wrap `await foreach` in `await using var scope = scopeFactory();`, pass `stoppingToken`, catch `OperationCanceledException` **only** when `stoppingToken.IsCancellationRequested`, and let all other errors bubble up.

> **Go mental model tip**: Think of `CancellationToken` as `ctx.Done()` / `ctx.Err()` passed explicitly into every I/O boundary—and `OperationCanceledException` guarded by `when (stoppingToken.IsCancellationRequested)` as `errors.Is(err, context.Canceled)`.
