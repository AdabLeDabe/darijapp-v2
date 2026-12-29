# Implementing a use case

A use case is one action the application can perform: log in, add an element... Each one is a class implementing `IUseCase<TInput, TOutput>`.

## Where each class goes

The domain and the use cases are at the centre. They define interfaces (**ports**) for what they need, and the outer projects implement them (**adapters**).

| Project | Contains | References |
| --- | --- | --- |
| `<Module>.Domain` | Entities, business rules, domain errors | SharedKernel |
| `<Module>.Application` | Use cases, inputs and outputs, ports such as `ITestElementRepository` | Domain |
| `<Module>.Infrastructure` | Adapters such as `EfTestElementRepository`, `DbContext`, migrations | Application, Domain |
| `Api` | Endpoints, dependency injection | Application, Infrastructure |

Dependencies only point towards the domain: no EF Core in Application, no HTTP in either Domain or Application.

The Identity module has no Domain project: its entities and errors are in `Identity.Application`.

## Example: creating a lesson

### 1. Domain: entity and errors

`Content.Domain/Lesson.cs`. The private constructor makes `Create` the only way to get a lesson, so an invalid one can't exist.

```csharp
public sealed class Lesson
{
    private Lesson()
    {
    }

    public Guid Id { get; private set; }
    public string Title { get; private set; } = "";

    public static Result<Lesson> Create(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            return ContentErrors.EmptyLessonTitle;

        return new Lesson { Id = Guid.NewGuid(), Title = title };
    }
}
```

Add the error to `Content.Domain/ContentErrors.cs` (see [error-handling.md](error-handling.md)):

```csharp
public static readonly Error EmptyLessonTitle = new(
    ErrorType.Invalid, "content.empty_lesson_title", "The lesson title is empty.");
```

### 2. Application: port, input, output, use case

In `Content.Application`, one file per type:

```csharp
public interface ILessonRepository
{
    Task AddAsync(Lesson lesson, CancellationToken token);
}

public sealed record CreateLessonInput(string Title);

public sealed record CreateLessonOutput(Guid Id);

public sealed class CreateLessonUseCase(ILessonRepository lessons)
    : IUseCase<CreateLessonInput, CreateLessonOutput>
{
    public async Task<Result<CreateLessonOutput>> ExecuteAsync(CreateLessonInput input, CancellationToken token)
    {
        var lesson = Lesson.Create(input.Title);
        if (!lesson.IsSuccess)
            return lesson.Error;

        await lessons.AddAsync(lesson.Value, token);
        return new CreateLessonOutput(lesson.Value.Id);
    }
}
```

Use `VoidInput` or `VoidOutput` when there is nothing to pass or return.

### 3. Infrastructure: adapter

`Content.Infrastructure/EfLessonRepository.cs`:

```csharp
public sealed class EfLessonRepository(TestDbContext db) : ILessonRepository
{
    public Task AddAsync(Lesson lesson, CancellationToken token)
    {
        db.Lessons.Add(lesson);
        return Task.CompletedTask;
    }
}
```

For a new entity, add `public DbSet<Lesson> Lessons => Set<Lesson>();` to the `DbContext`, then create a migration (see the [README](../README.md#adding-a-migration)).

### 4. Api: registration and endpoint

In `Program.cs`:

```csharp
builder.Services.AddScoped<ILessonRepository, EfLessonRepository>();
builder.Services.AddWriteUseCase<CreateLessonUseCase, CreateLessonInput, CreateLessonOutput>();
```

```csharp
app.MapPost("/api/lessons", async (
    CreateLessonInput input,
    IUseCase<CreateLessonInput, CreateLessonOutput> useCase,
    CancellationToken ct) =>
{
    var result = await useCase.ExecuteAsync(input, ct);
    return result.ToHttpResult();
});
```

`ToHttpResult()` returns a 200 with the value. For another response, pass a function: `result.ToHttpResult(_ => Results.NoContent())`.

## Saving to the database

| Use case | Register with | Inject in the endpoint |
| --- | --- | --- |
| Content, writes | `AddWriteUseCase<...>()` | `IUseCase<TInput, TOutput>` |
| Content, reads only | `AddScoped<MyUseCase>()` | `MyUseCase` |
| Identity | `AddScoped<MyUseCase>()` | `MyUseCase` |

`AddWriteUseCase` wraps the use case in `Decorator`, which calls `SaveChangesAsync` if the result is a success. Watch out for:

- **Injecting the class instead of the interface**: this bypasses the decorator, so nothing is saved and no error is raised.
- **Sharing input and output types**: two write use cases with the same `TInput` and `TOutput` conflict, and the last one registered wins. Give each its own input record rather than an `int`.
- **Identity**: `IUnitOfWork` only saves the Content `DbContext`. Identity use cases save through `UserManager` or their repository's `SaveChangesAsync`.
