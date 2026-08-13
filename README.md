# DiRegistrationDemo

A .NET 8 demonstration of how a class library can expose **dependency-injection
registration helpers without taking a compile-time dependency on any DI provider
package** — while still letting each consuming application register the library's
services with the container of its choice.

---

## 1. What this solution demonstrates

A reusable library normally faces an ugly choice: reference one DI package (forcing that
provider onto every consumer), reference several (dragging unwanted dependencies into
every consumer), or export bare types and push all registration ceremony onto the
developer. This solution demonstrates two production-quality ways out — the library owns
its registration knowledge (which services, which implementations, which lifetimes), yet
stays completely free of DI package references:

| Library | Technique | One-line summary |
|---|---|---|
| `DiRegistrationDemo.Service1.Lib` | **Container detection (reflection)** | The app hands over its container as a plain `object`; the library identifies the DI provider at runtime and registers through that provider's API via reflection. |
| `DiRegistrationDemo.Service2.Lib` | **Registration delegate (AOT-safe)** | The library *describes* its registrations to a caller-supplied delegate; the app's delegate performs them with its provider's native API. No reflection at all. |

Five mainstream, stable providers are exercised end-to-end: **Microsoft.Extensions.DependencyInjection**,
**Autofac**, **DryIoc**, **Simple Injector**, and **LightInject**. For each provider there is a
production-shaped sample console application and an MSTest project, and each proves the same
matrix: registration succeeds, services resolve, behavior is correct, transient registrations
yield fresh instances, and singleton registrations share one instance and its state.

### Solution layout

```
src/
  DiRegistrationDemo.Service1.Lib       Container-detection registrar + its two services
  DiRegistrationDemo.Service2.Lib       Delegate-based registrar + its two services
samples/
  DiRegistrationDemo.Sample.MicrosoftDi \
  DiRegistrationDemo.Sample.Autofac      \
  DiRegistrationDemo.Sample.DryIoc        > one console app per provider, exercising BOTH libraries
  DiRegistrationDemo.Sample.SimpleInjector/
  DiRegistrationDemo.Sample.LightInject  /
tests/
  DiRegistrationDemo.Tests.<Provider>   one MSTest project per provider, mirroring the samples
```

### The services being registered

Each library deliberately owns distinct service types so both libraries can register into
the same container without collisions:

| Service | Library | Lifetime | Purpose |
|---|---|---|---|
| `ICalculationService` | Service1.Lib | Transient | Simple arithmetic; `InstanceId` proves transient behavior |
| `ISessionCounterService` | Service1.Lib | Singleton | Thread-safe counter; shared state proves singleton behavior |
| `ITextFormattingService` | Service2.Lib | Transient | Text reverse / word count; `InstanceId` proves transient behavior |
| `IVisitTrackerService` | Service2.Lib | Singleton | Thread-safe visit tally; shared state proves singleton behavior |

---

## 2. How each registration helper works

### 2a. Service1.Lib — container detection via reflection

Public surface (in `Registration/ContainerRegistrar.cs`):

```csharp
public static class ContainerRegistrar
{
    public static string IdentifyProvider(object registrationTarget);
    public static void RegisterServices(object registrationTarget);
}
```

The application creates its container exactly as it always would, then hands it over as a
plain `object`. Internally the registrar walks an ordered list of **adapters** — one per
supported provider, each implementing the internal `IContainerAdapter` contract:

```csharp
internal interface IContainerAdapter
{
    string ProviderName { get; }
    string TargetDescription { get; }
    bool CanHandle(object registrationTarget);
    void Register(object registrationTarget, Type serviceType, Type implementationType, RegistrationLifetime lifetime);
}
```

The pipeline has two phases:

1. **Identify.** Each adapter's `CanHandle` inspects the *runtime type* of the passed
   object, matching well-known type or interface names as strings — e.g.
   `"Microsoft.Extensions.DependencyInjection.IServiceCollection"` among the object's
   interfaces, or `"Autofac.ContainerBuilder"` in its base-type chain. Matching the
   handed-in object (rather than scanning loaded assemblies) matters: processes routinely
   carry stray DI packages through transitive dependencies, but the object the application
   actually composes with cannot lie about which provider owns it.

2. **Register.** The matching adapter drives that provider's own registration API through
   reflection, resolving everything from the *provider assembly that the target object came
   from* (so version mismatches between side-by-side copies cannot occur). Per provider:

   | Provider | Registration target | Reflection path used by the adapter |
   |---|---|---|
   | Microsoft.Extensions.DependencyInjection | any `IServiceCollection` | `ServiceDescriptor.Describe(svc, impl, lifetime)` → `ICollection<ServiceDescriptor>.Add` |
   | Autofac | `ContainerBuilder` | static `RegistrationExtensions.RegisterType(builder, impl)` → fluent `.As(Type[])` → `.SingleInstance()` / `.InstancePerDependency()` |
   | DryIoc | any `IRegistrator` | static `Registrator.Register(registrator, svc, impl, reuse, …)` with `Reuse.Singleton` / `Reuse.Transient` |
   | Simple Injector | `Container` | instance `Container.Register(Type, Type, Lifestyle)` with `Lifestyle.Singleton` / `Lifestyle.Transient` |
   | LightInject | any `IServiceRegistry` | instance `Register(Type, Type)` for transient; `Register(Type, Type, ILifetime)` with `new PerContainerLifetime()` for singleton |

   Shared reflection primitives (interface lookup, base-type lookup, method/static-member
   resolution with diagnostics, `TargetInvocationException` unwrapping) live in
   `Registration/Adapters/ReflectionSupport.cs`, so each adapter is a short, readable file.

The error model is explicit and typed:

- `ArgumentNullException` — the target was null.
- `UnsupportedRegistrationTargetException` — the object belongs to no supported provider.
  Its message lists every supported target so the failure is self-explanatory in logs.
- `ProviderIntegrationException` — the provider *was* identified, but the installed version's
  API shape didn't match expectations (a missing method/type/member is named in the message).
  This is the exception you will see first if a future provider release breaks the adapter.

### 2b. Service2.Lib — registration described to a delegate

Public surface (in `Registration/`):

```csharp
public enum RegistrationLifetime { Transient, Singleton }

public delegate void ServiceRegistrationCallback(
    Type serviceType, Type implementationType, RegistrationLifetime lifetime);

public static class DelegateRegistrar
{
    public static void RegisterServices(ServiceRegistrationCallback registerService);
}
```

Here the direction of knowledge is inverted. The library knows *what* must be registered;
the application knows *how* to register with its chosen container. `RegisterServices`
simply invokes the callback once per service:

```csharp
registerService(typeof(ITextFormattingService), typeof(TextFormattingService), RegistrationLifetime.Transient);
registerService(typeof(IVisitTrackerService),  typeof(VisitTrackerService),  RegistrationLifetime.Singleton);
```

Because there is no reflection and no provider knowledge at all, this technique is
trimming- and Native-AOT-compatible (the project sets `IsAotCompatible`), survives any
provider API change untouched, and works with containers the library has never heard of —
including in-house ones. The cost: each application writes a small adapter delegate
(typically 1–5 lines) mapping `RegistrationLifetime` onto its provider's lifetime concept.

---

## 3. Consuming the libraries from an application

The full pattern — compose, register (both techniques), build, resolve, use — exactly as
each sample's `Program.cs` demonstrates, inline in `Main` the way real applications compose
(in ASP.NET Core this same code sits at the top of `Program.cs` against `builder.Services`).
Using Autofac as the worked example:

```csharp
using Autofac;
using DiRegistrationDemo.Service1.Lib.Abstractions;
using DiRegistrationDemo.Service1.Lib.Registration;
using DiRegistrationDemo.Service2.Lib.Abstractions;
using DiRegistrationDemo.Service2.Lib.Registration;

var builder = new ContainerBuilder();

// Technique 1 — hand the registration object to Service1.Lib as a plain 'object'.
ContainerRegistrar.RegisterServices(builder);

// Technique 2 — give Service2.Lib a one-line adapter onto Autofac's API.
DelegateRegistrar.RegisterServices((serviceType, implementationType, lifetime) =>
{
    var registration = builder.RegisterType(implementationType).As(serviceType);
    if (lifetime == RegistrationLifetime.Singleton)
    {
        registration.SingleInstance();
    }
});

// Build and consume exactly as usual — the libraries are out of the picture from here on.
using IContainer container = builder.Build();

ICalculationService calculator = container.Resolve<ICalculationService>();
Console.WriteLine(calculator.Add(19, 23));                 // 42

IVisitTrackerService visits = container.Resolve<IVisitTrackerService>();
visits.RecordVisit();                                      // singleton state, shared process-wide
```

The equivalent delegate adapters for the other providers:

```csharp
// Microsoft.Extensions.DependencyInjection (IServiceCollection services)
DelegateRegistrar.RegisterServices((svc, impl, lifetime) =>
    services.Add(ServiceDescriptor.Describe(svc, impl,
        lifetime == RegistrationLifetime.Singleton ? ServiceLifetime.Singleton : ServiceLifetime.Transient)));

// DryIoc (Container container)
DelegateRegistrar.RegisterServices((svc, impl, lifetime) =>
    container.Register(svc, impl,
        reuse: lifetime == RegistrationLifetime.Singleton ? Reuse.Singleton : Reuse.Transient));

// Simple Injector (Container container)
DelegateRegistrar.RegisterServices((svc, impl, lifetime) =>
    container.Register(svc, impl,
        lifetime == RegistrationLifetime.Singleton ? Lifestyle.Singleton : Lifestyle.Transient));

// LightInject (ServiceContainer container)
DelegateRegistrar.RegisterServices((svc, impl, lifetime) =>
{
    if (lifetime == RegistrationLifetime.Singleton)
        container.Register(svc, impl, new PerContainerLifetime());
    else
        container.Register(svc, impl);
});
```

For Technique 1 the call is identical for every provider — `ContainerRegistrar.RegisterServices(target)` —
where `target` is a `ServiceCollection`, `ContainerBuilder`, DryIoc `Container`,
Simple Injector `Container`, or LightInject `ServiceContainer`. Registration must happen
**before** the container is built/first resolved (Autofac builds explicitly; Simple Injector
locks on first resolution; MS.DI snapshots at `BuildServiceProvider()`).

`ContainerRegistrar.IdentifyProvider(target)` is also public, useful for startup logging —
the samples print the detected provider before registering.

---

## 4. Maintaining and extending the provider support (Service1.Lib)

All provider knowledge is isolated in `src/DiRegistrationDemo.Service1.Lib/Registration/Adapters/` —
one file per provider plus the shared `ReflectionSupport` helpers. Nothing outside that
folder knows any provider exists.

### Adding support for a new DI provider

1. **Learn the provider's registration surface.** You need three facts: what object the
   application registers into (class or interface — that becomes your detection anchor),
   which method performs a type-against-type registration, and how lifetimes are expressed.
2. **Create `<Provider>ContainerAdapter.cs`** alongside the existing adapters, implementing
   `IContainerAdapter`:
   - Put the anchor type's full name in a `private const string`.
   - `CanHandle` → `ReflectionSupport.TryFindInterface(...)` when the anchor is an interface,
     `ReflectionSupport.TryFindClass(...)` when it is a concrete class.
   - `Register` → locate the provider's registration method **through the anchor type's own
     `Assembly`** (never `Assembly.Load` — resolving from the target object's assembly is what
     keeps the adapter version-safe), then invoke it via `ReflectionSupport.InvokeUnwrapped`
     so provider exceptions surface unaltered. Throw `ProviderIntegrationException` with the
     missing member's name for anything you cannot find.
3. **Register the adapter** by adding one entry to the `Adapters` array in
   `ContainerRegistrar.cs`. Order matters only if two providers could both match one object;
   put the more specific match first.
4. **Add the consumer projects**: copy the closest existing sample and test project, swap the
   NuGet package and the composition/resolution calls (the top of `Program.Main` and the two
   test helpers are the only provider-specific code), and add both projects to the solution.
5. **Verify the full matrix**: `dotnet test`, then run the new sample and check 8/8 passes
   with exit code 0.

### When a supported provider ships a breaking API change

The blast radius is a single adapter file. The failure announces itself as a
`ProviderIntegrationException` naming the missing type/method/member (the per-provider test
project will fail the moment the package reference is bumped). Update the reflection lookups
in that adapter — or, if the provider now exposes two incompatible API generations, branch
inside the adapter on which members exist. No other file changes.

### Maintenance ground rules baked into the design

- **String-based names only** for provider types — no provider `using` directives may ever
  appear in Service1.Lib. The compiler cannot catch a provider rename; the per-provider test
  projects are the guard, so keep them green in CI against the provider versions you claim
  to support.
- **Resolve members from the target's assembly**, never by loading assemblies by name.
- **Fail loudly and specifically** — every lookup failure names the provider and the member,
  because a silent no-op registration is the worst outcome a registrar can have.

---

## 5. Applying the pattern to your own library

Both registrars are deliberately small so the pattern can be lifted into any library you
are building. Say your library exposes `IWidgetService` / `WidgetService`:

### Step 1 — keep your service types provider-free

Define interfaces and implementations with plain constructor injection. Nothing in your
domain code should mention a container.

### Step 2 — pick the technique(s) to offer

- **Delegate-based (recommended baseline, and the cheapest to own):** copy the three tiny
  files from `Service2.Lib/Registration/` (`RegistrationLifetime`, `ServiceRegistrationCallback`,
  `DelegateRegistrar`), rename the registrar for your library, and edit one method body:

  ```csharp
  public static class WidgetRegistrar
  {
      public static void RegisterServices(ServiceRegistrationCallback registerService)
      {
          ArgumentNullException.ThrowIfNull(registerService);
          registerService(typeof(IWidgetService), typeof(WidgetService), RegistrationLifetime.Transient);
          // ...one line per additional service.
      }
  }
  ```

  That is the entire cost. Extend the callback signature if your services need more than a
  type-pair-plus-lifetime (e.g. an instance or factory overload).

- **Container-detection (add when you want zero-adapter ergonomics for consumers):** copy the
  whole `Service1.Lib/Registration/` folder — the two exception types, `RegistrationLifetime`,
  the `Adapters/` folder (all adapters plus `ReflectionSupport`) — then edit **only** the two
  `adapter.Register(...)` lines in `ContainerRegistrar.RegisterServices` to list your services:

  ```csharp
  adapter.Register(registrationTarget, typeof(IWidgetService), typeof(WidgetService), RegistrationLifetime.Transient);
  ```

  The adapters and reflection support are service-agnostic — they never need editing for new
  services, only for new providers (section 4). Drop the adapters for providers you don't
  intend to support, and keep a per-provider test project for each one you do.

Offering **both**, as this solution does, lets consumers choose: one-line convenience on the
five mainstream containers, or the explicit AOT-safe delegate everywhere else.

### Step 3 — ship the consumption story

Document (or template) the per-provider delegate adapters from section 3 — they are the only
code your consumers write. In the consumer's `Program.Main` (or the top of `Program.cs` in an
ASP.NET Core app) the sequence is always: create container → call your registrar(s) →
build/lock the container → resolve and use services normally.

### Step 4 — prove it the way this solution does

For every provider you claim to support, add a test project asserting the four invariants:
resolves, behaves, transient-is-fresh, singleton-is-shared. Give demo/verification services
an `InstanceId` GUID — it makes lifetime verification trivial (compare IDs across two
resolutions) in both tests and smoke-test console apps that exit non-zero on failure.

---

## 6. Trade-offs between the two techniques

**Container detection (Service1.Lib)**
- Minimal call surface — one line, no knowledge of the library's services required.
- Detection grounded in the object the app actually composes with; stray transitive DI
  packages cannot mislead it.

- NOTE: This method uses Reflection emit, which is not trimming/Native-AOT friendly, and the library must track each supported
  provider's API shape (mitigated by the per-adapter isolation and typed failures above).

**Registration delegate (Service2.Lib)**
- Zero reflection — fully trimming/Native-AOT compatible.
- Provider-proof: works with any container ever written, with no maintenance when
  providers change.

- NOTE: Each application writes a small (1–5 line) adapter delegate.

---

## 7. Building and running

```bash
dotnet build DiRegistrationDemo.sln
dotnet test DiRegistrationDemo.sln
dotnet run --project samples/DiRegistrationDemo.Sample.Autofac
```

Every sample prints a per-check verification report and exits with `0` on success, `1` if
any check fails, and `2` on an unhandled error — suitable for CI smoke runs.

All projects target .NET 8, build deterministically with warnings-as-errors, and the
libraries ship XML documentation for their entire public surface.
