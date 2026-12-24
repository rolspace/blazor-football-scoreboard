# Football.Application Unit Tests

Unit tests for the [Football.Application](/src/Application/) project.

## Requirements

- .NET 10 SDK 10.0.405 (pinned in `global.json`)

## Running Tests

### Basic Test Run

From the repository root:

```bash
dotnet test tests/Football.Application.UnitTests/Football.Application.UnitTests.csproj
```

### With Coverage

From the repository root:

```bash
# Restore tools
dotnet tool restore

# Run tests with coverage
dotnet dotnet-coverage collect 'dotnet test tests/Football.Application.UnitTests/Football.Application.UnitTests.csproj --no-restore' -f xml -o 'coverage.xml'

# Generate HTML report
dotnet reportgenerator "-reports:coverage.xml" "-reporttypes:Html" "-targetdir:coverage" "-assemblyfilters:+Football.*;-Football.*Tests"
```

Open `coverage/index.html` to view results:

```bash
start coverage/index.html  # Windows
open coverage/index.html   # macOS
```
