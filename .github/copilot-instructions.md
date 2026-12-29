When reviewing, report real problems, not style. Check first:
- A module references another module's implementation instead of its .Contracts.
- A query or endpoint is missing the HouseholdId scope or a permission check.
- Domain code uses EF Core, ASP.NET Core or messaging types.
- A missing nutrition value is treated as 0 instead of null.
- A test was removed or weakened, or would pass even if the code were wrong.
- Secrets, recipe content, diary entries or body data are committed or logged