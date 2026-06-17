---
name: run-tests-after-backend-change
description: "Use when: any backend C# code is changed, added, or deleted; after editing services, repositories, endpoints, DTOs, entities, middleware, or configuration in WeatherApp.Api; before marking a backend task complete. Automatically runs all unit tests in the WeatherApp.UnitTests project, verifies they pass, and reports failures."
argument-hint: "Optional: specific test class or method to filter (e.g. WeatherServiceTests)"
---

# Run Tests After Backend Change

## When to Use
- After editing any `.cs` file inside `src/WeatherApp.Api/`
- After adding or removing services, repositories, endpoints, DTOs, entities, exceptions, or middleware
- Before marking ANY backend coding task as complete
- When verifying a refactor did not break existing behaviour

## Procedure

### 1. Confirm the change scope
Identify which backend files were modified. If the change touches multiple layers (e.g. service + repository), note them — test failures in unrelated areas should still be investigated.

### 2. Run all unit tests
Execute the full unit test suite using the `runTests` tool with the absolute path to the test file(s) under `tests/WeatherApp.UnitTests/`. If an argument was supplied (e.g. a class or method name), use the `testNames` parameter to filter.

**Test project path:** `tests/WeatherApp.UnitTests/`

```
tests/WeatherApp.UnitTests/**/*Tests.cs
```

### 3. Evaluate results

| Outcome | Action |
|---------|--------|
| All tests pass | Report a brief summary (e.g. "All 12 tests passed") and mark the task complete |
| One or more tests fail | **Do NOT mark the task complete.** Proceed to step 4 |
| Build errors | Fix compilation errors first, then re-run tests |

### 4. Diagnose and fix failures
For each failing test:
1. Read the failure message and stack trace carefully.
2. Identify whether the failure is caused by the recent code change or a pre-existing issue.
3. If caused by the recent change — fix the production code (preferred) or, only if the behaviour intentionally changed, update the test.
4. Re-run the tests after every fix.
5. Repeat until all tests are green.

### 5. Report
After all tests pass, include in your reply:
- Total tests run and passed
- Any tests that were skipped (and why)
- If any test was updated, explain what changed and why

## Rules
- Never skip this procedure after a backend change, even for "trivial" edits.
- Never mark a backend task complete while any test is failing.
- Never delete or comment out a failing test to make the suite pass — fix the underlying issue.
- If a pre-existing failing test is unrelated to the current change, report it separately and continue.
