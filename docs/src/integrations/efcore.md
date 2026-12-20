# EF Core

SuperStrong.Types integrates with [Entity Framework Core](https://microsoft.com) to simplify strong type conversion, querying, and more.

## Requirements

This integration targets **EF Core 10** and **EF Core 11**. Each version has its own package, so make sure you install the one your project uses.

## Installation

First, install the package for your EF Core version from NuGet.

### EF Core 11

Install [SuperStrong.Types.EntityFrameworkCore.V11](https://www.nuget.org/packages/SuperStrong.Types.EntityFrameworkCore.V11) from NuGet:

::: code-group

```sh-vue [.NET CLI]
dotnet add package SuperStrong.Types.EntityFrameworkCore.V11 --version {{ $frontmatter.version }}
```

```xml-vue [PackageReference]
<PackageReference Include="SuperStrong.Types.EntityFrameworkCore.V11" Version="{{ $frontmatter.version }}" />
```

:::

### EF Core 10

Install [SuperStrong.Types.EntityFrameworkCore.V10](https://www.nuget.org/packages/SuperStrong.Types.EntityFrameworkCore.V10) from NuGet:

::: code-group

```sh-vue [.NET CLI]
dotnet add package SuperStrong.Types.EntityFrameworkCore.V10 --version {{ $frontmatter.version }}
```

```xml-vue [PackageReference]
<PackageReference Include="SuperStrong.Types.EntityFrameworkCore.V10" Version="{{ $frontmatter.version }}" />
```

:::


## Setup

To enable the integration, call `UseStrongTypes()` after the database provider:

```csharp
optionsBuilder
    .UseSqlServer(connectionString) // use any provider you need
    .UseStrongTypes();
```

Once enabled, every strong type is automatically configured based on its usage, so you don't need to set up value converters manually.

::: tip
When reading from the database, values go through `From(...)`, so they are always validated.
:::

## Querying

Use the `AsPrimitive()` method inside database queries, just like in normal code:

```csharp
var users = await dbContext.Users
    .Where(user => user.Username.AsPrimitive().StartsWith("ihor"))
    .ToListAsync(cancellationToken);
```

Such queries are translated to SQL as if you used the underlying primitives directly.
