---
name: add-xml-docs
description: 'Add XML documentation comments to C# service and repository methods. Use when: adding /// summary, param, returns, exception tags to backend interfaces and implementations; documenting service methods; adding IntelliSense docs to .NET code.'
argument-hint: 'Optionally specify a file, class, or method to document'
---

# Add XML Documentation Comments to Backend Services

## When to Use
- Add or update `///` XML doc comments on C# service or repository methods
- Cover both interface declarations and concrete implementations
- Each comment must describe: purpose, all parameters, return value, and thrown exceptions

## Procedure

### 1. Read each target file
Load the full content of every file in scope before writing any changes.

### 2. Identify methods requiring documentation
For each `public` or `internal` method (interface members and public class methods only — skip `private` and `protected` methods):
- Record method signature, parameter names/types, return type
- Note any exceptions explicitly thrown (`throw new ...`)

### 3. Write XML doc comments
Place the comment block immediately above the method signature. Use this structure:

```csharp
/// <summary>
/// One-sentence description of what the method does.
/// </summary>
/// <param name="paramName">What this parameter represents and any constraints.</param>
/// <returns>Description of the returned value, including what it contains.</returns>
/// <exception cref="ExceptionType">When this exception is thrown.</exception>
/// <remarks>Optional. Use for async behaviour, side-effects, or caching notes.</remarks>
```

Rules:
- `<summary>` is **always required**, even on private methods
- Add one `<param>` tag per parameter in declaration order
- Add `<returns>` for every non-`void` method; omit for `void`/`Task` (no result) methods — but include it for `Task<T>` describing `T`
- Add `<exception cref="...">` for every exception type explicitly thrown in the method body
- Do **not** duplicate the type name or "async" in the summary — that is already implied by the signature
- Keep summaries concise (≤ 2 sentences); use `<remarks>` for longer explanations
- On interfaces, the comment is the authoritative doc; on implementations, add `/// <inheritdoc/>` only if the implementation adds no new exceptions or behaviour; otherwise write a full comment

### 4. Apply edits
Edit each file using precise, minimal changes — do not reformat unrelated code.

### 5. Verify
After all edits, check for compile errors. Confirm:
- Every `public`/`internal` method in the target files has a `<summary>` tag
- All `<param>` names match the actual parameter identifiers exactly
- No orphaned or mismatched tags remain

## Example — Interface Method

```csharp
/// <summary>
/// Retrieves the current weather conditions for the specified city.
/// </summary>
/// <param name="city">The city name to look up (e.g. "London").</param>
/// <param name="cancellationToken">Token used to cancel the asynchronous operation.</param>
/// <returns>
/// A <see cref="CurrentWeatherDto"/> containing temperature, humidity,
/// wind speed, and condition data for the requested city.
/// </returns>
/// <exception cref="CityNotFoundException">
/// Thrown when the city cannot be resolved by the weather API.
/// </exception>
/// <exception cref="WeatherApiException">
/// Thrown when the upstream API returns an unexpected error or empty response.
/// </exception>
Task<CurrentWeatherDto> GetCurrentWeatherAsync(string city, CancellationToken cancellationToken = default);
```

## Example — Implementation Method (adds no new behaviour)

```csharp
/// <inheritdoc/>
public async Task<CurrentWeatherDto> GetCurrentWeatherAsync(string city, CancellationToken cancellationToken = default)
```
