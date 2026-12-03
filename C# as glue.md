# From Projects to Files: C# as glue
**with a side serve of Discriminated Unions**

*This is a write-up of my talk at the Melb.NET .NET Conf afterparty, 1 December 2026. It is not a transcript, but written from memory and contains everything the talk was intended to cover.*

Every year, there is the .NET Conf, a new version of .NET and C# is released, and we get to see the new technologies developed in the .NET ecosystem by a bunch of really talented engineers, new ideas and concepts and products, and most of them are ready for us to use, improve our workflows, and innovate ourselves. It is an exciting time.

But not everyone sees it that way. A co-worker was not interested at all: "I don't care about new C# features any more. They make things simpler, but AI writes my code now, so why should I care?"

I had the feeling that that was not quite right, but I could not put my finger on it. Let's find out if that's true. Here I am only talking about one new thing in .NET 10/11 and C# 15: File-based apps. People have called them Single-File apps, but that is not true anymore. Let's see what we can do with them now.
## What is a file-based app?

Here is a C# file, the standard "Hello world", with top-level statements.

```csharp
// hello.cs
var name = args.Length > 0 ? string.Join(" ", args) : "Melb.NET";
Console.WriteLine($"Hello {name}!");
```

But now, we can do this with it:
```text
> dotnet run hello.cs
Hello Melb.NET!
```
We can call `dotnet run` on it, and it will build and run it. We can also pass parameters:
```
> dotnet run hello.cs Github
Hello Github!
```
Note how `dotnet` directly passed the parameter to the `hello` program it built. It did not use it as one of its own parameters, but passed it to the built program.
Here is another thing we can do with that:
```
> dotnet hello.cs William Liebenberg
Hello William Liebenberg!
```
You see that you do not need to use the `run` command. `dotnet` sees the `hello.cs`, and from its form, concludes that the most likely thing you will want to do with it is run it.

So what about command line arguments to `dotnet` itself? Here is an example:
```text
> dotnet hello.cs --help
Description:  .NET Run Command ...
```
`--help` is a recognised command line argument of `dotnet`. If given that, it will display its help text. This argument trumps the passed file `hello.cs`. In my tests, this was the case, whether the `--help` came before or after the file in the argument list -- `dotnet` would always ignore the file and display the help text.  

If we want to pass an argument to our own program that looks like a command line argument to `dotnet`, put it after a separator `--`:
```
> dotnet hello.cs -- --help
Hello --help!
```

`--help`, `-c Release`, `--no-build` and similar are taken by `dotnet` unless they come after `--`.

## From `C++` to `C#`

When I was still working with C++, I could compile a single file from the IDE. This is not possible in C#. In C#, the source file must be inside a project, and that in a solution, and then you can `Restore`, `Build`, and `Run`. The individual compile was lost. A lot was better: managed memory; the class library; `LINQ`; `async...await`; you name it. File-based apps give that back. `dotnet run foo.cs` runs it, `dotnet publish foo.cs` publishes it.

|               | **C++**      | **C#**                                   | C#, now |
| ------------- | ------------ | ---------------------------------------- | ------- |
| **Structure** | foo.cpp <br> | foo.cs <br>   → project<br>   → solution | foo.cs  |
| **Process**   | → compile    | → restore <br>→ build <br>→ run          | → run   |

The IDEs are not there yet:

* **Visual Studio:** (my current version, 18.12.1): open a folder, right click a `.cs` file: Compile is there, but greyed out. When the file is inside a project, the menu item is not there at all. When trying to start a single file, you get the familiar dialog "Please select a valid startup item".
* **VS Code (1.148.0) with C# Dev Kit (pre-release Nov 2026):** the Run button works, it will run a single file, but its tooltip still says "Run project associated with this file". It builds the file and starts it under the debugger, using the same build as `dotnet run`.
## Directives and Source Code

Directives are placed at the beginning of the source file, and they all start with a `#`. The first line starts with `#!` and tells us what file this is. All the other directives start with `#:`  

```csharp
#!/usr/bin/env dotnet
#:sdk      Microsoft.NET.Sdk.Web
#:package  Humanizer@2.14.1
#:property Version=1.2.3
#:project  ../Shared/Shared.csproj

using Humanizer;
var app = WebApplication.Create(args);
var start = DateTime.Now;
app.MapGet("/", () => $"Started {(DateTime.Now - start).Humanize()} ago");
app.Start();
```

With these directives, you can specify:
* The SDK you want to use. For example, `Microsoft.NET.Sdk.Web` brings the whole of ASP.NET. You can even write your own SDK. Some good examples are [here](https://github.com/microsoft/MSBuildSdks).
* Any `NuGet` packages you want to use.
* Any `MSBuild` property you want to set.
* You can even reference other existing projects.

To specify this information, you previously needed the project file, `.csproj`. Now, you can specify this within the file. That is what makes a file-based app independent and able to stand on its own, and it is a huge change. For example, you can write a minimal Web API in one single file.

The `C#` source code comes after the directives in the file. 
## The caching mechanism

While you now only need your source code file and call `dotnet run` on it, under the hood there is indeed still a project associated with it, but you normally don't see it. The SDK generates one, and builds it into a cache folder:

```text
%TEMP%\dotnet\runfile\<filename>-<hash>\
```

There is one folder per source file path. In it are the usual items you expect in a project: the `bin` and `obj` folders, a `csc.rsp` (the full compiler command line) and a `build-success.cache`. `dotnet` is doing its best to use caching as much as possible, and so running the same file-based app can take wildly different time, depending on how the cache can be leveraged:

| Situation                  | What dotnet does                                          | Time on my machine (with a simple hello.cs) |
| -------------------------- | --------------------------------------------------------- | ------------------------------------------- |
| First run after startup    | full initialisation, full MSBuild restore and build       | 22 s                                        |
| First run                  | full MSBuild restore and build                            | about 2 s                                   |
| Nothing changed            | runs the cached program                                   | 0.3 s                                       |
| The C# source code changed | calls the compiler directly with `csc.rsp`, skips MSBuild | 0.9 s                                       |
| A directive changed        | full MSBuild restore and build                            | 2-4 s                                       |

### Consequences of the caching mechanism

* **Environment variables are ignored.** `#:property MyProp=$(ENV_VAR)` : If the environment variable changed, the mechanism does not notice. Use `dotnet run --no-cache`, or `dotnet build`.
* **Warnings disappear.** A cached run shows no compiler warnings, because nothing is compiled. Even `--no-cache` does not bring them back when nothing changed. To see the compiler warnings, use `dotnet clean myfile.cs` before `dotnet myfile.cs`.
* **VS Code builds into the same cache.** When compiling a file in the command line that is also open in VS Code, C# Dev Kit may build into the same folder while you are not looking. Because of the caching mechanism, that may lead to unexpected behaviour (like the warnings not showing, environment variable changes picked up or not picked up).

To clear the cache for all file-based apps `dotnet clean file-based-apps --days 0`.
To clear the cache for one file: `dotnet clean hello.cs`.
In my experience, `dotnet clean file-based-apps --days 0` sometimes does not fully clean the cache for individual file-based apps.
## .NET 11: file-based apps find their feet
What .NET 11 adds is `#:include` and `#:ref`. We already had `#:project` before; but now, it is truly not a single-file app anymore. We can have a tree of dependencies with data layer, business layer, and orchestration layer. 
```text
app.cs
 └─ domain.cs
      ├─ customer.cs
      └─ order.cs
```
This tree shows the inclusion structure, not the folder structure -- these files may be sitting next to each other in the same folder. But they include each other, and includes can even be nested:
```csharp
// app.cs
#!/usr/bin/env dotnet
#:include domain.cs
```

```csharp
// domain.cs
#:include customer.cs
#:include order.cs
```
What this means: The included file is compiled into the file that includes it. They all get built into the same executable.
You can now have a fully designed model with different layers in your file-based app.

### Consequences of `#:include`

* Only one file can be the top-level file, with the orchestrating `main`. That is the file with the top-level statements. This file should also now have the shebang line. When your file-based app has only one file, the shebang line is optional, but not anymore when you start including other files.
* If you include files, and your top-level file is missing the shebang line, you get compiler warning CA2266. Interestingly, to satisfy the compiler, you only need to add a line that starts with `#!`, not a full well-formed shebang line, at least at the moment.
* If more than one file has a shebang line, the compiler does not mind, but the file with the top-level statements needs to have it, or warning CA2266.
* If a file has a shebang line and no top-level statements, it cannot be built or run alone: compiler error CS5001.
* This is true even more without a shebang line, of course: A file that contains only classes, types, enums and the like, but no top-level statements, cannot be run with dotnet. 
* If more than one file in an include tree has top level statements, the compiler gives error CS8802.
* You can include a file more than once, for example two times through different dependent files. The compiler resolves that correctly, but it gives you compiler warning CS2002 ("Source file '...' specified multiple times").
 
## Three ways to reuse code
Now we have multiple ways to reuse code in a file-based app:
* `#:include`: The code is shared between files and gets compiled into the same executable.
* `#:ref`: You can also include another source file with the `#:ref` directive, but then it gets compiled into its own `dll`. 
	* The other file must have the directive `#:property OutputType=Library`. Otherwise you get compiler error CS5001: No entry point.
	* `#:ref` only takes `.cs` files. A precompiled `dll` gives an error ("binary file instead of a text file"). For a `dll`, use `#:project` with a `.csproj`, or `#:package` with a NuGet package.
	* Including the same file A twice in different library files B and C which are both included via `#:ref`, the file A is compiled into two different `dlls` `B.dll` and `C.dll`. Any type that is defined in file A creates two different types with the same name.
* `#:project`: Includes an entire different project, which gets built into its own `dll`, like a project reference. But that makes `dotnet run` slow, so if you do that, you are better off actually running the compiled executable. 

| Directive | Reuses | Use it for | Cost |
|---|---|---|---|
| `#:include` | source | shared code, compiled into each tool | none |
| `#:ref` | another `.cs` file, built as its own DLL | a library that is itself a file | the referenced file needs `#:property OutputType=Library` |
| `#:project` | a `.csproj` | an existing class library | no fast path: every run checks the library, 1.7 s instead of 0.2 s |

Mixing them can bite: if `a.cs` and `b.cs` both *include* the same class and your program *refs* both, you have the class twice, as two different types. Use it by name and you get CS0433.

## `C#` becomes a Tool: `./tool.cs`

The shebang line `#!/usr/bin/env dotnet` tells a system how to run this file. This is a convention on Unix-based systems, like Linux and MacOS. It even works in a BASH shell (Git Bash) on Windows.

Assuming we have the file `tool.cs`:
```csharp
// tool.cs
#!/usr/bin/env dotnet
Console.WriteLine($"Hello {(args.Count() > 0 ? string.Join(" ", args) : "Melb.NET")}! ...from .NET {System.Environment.Version}.");
```
Then the shebang line tells the system to run this file with `dotnet`. This also works for other files: Python files have a shebang line for Python, shell scripts specify the shell they want to be run with, and now C# joins this club.
On a Unix-based system, files have a mode which specifies that they are executable. We can now specify our `tool.cs` as being executable.
```bash
$ chmod +x tool.cs
```
which makes it executable:
```shell
$ ls -lgo
total 1
-rwxr-xr-x 1 110 Dec  1 15:08 tool.cs*
```
And now, we can run it directly as if it were an executable:
```bash
$ ./tool.cs GitHub
Hello GitHub!
```
Note that we have not made the `.exe` file executable. That is already executable. The big thing is that it is the **source** file which we mark as executable. Now C# seems to behave like a script -- but it is still compiled and then run.

## `C#` as glue: Tools Compose

And with that, C# now enters the space of small, chainable components: the Unix "small is beautiful" shell architecture, where you build functionality with small, reusable components, chained together and piping the data to each other. That space used to belong to Bash, Python and PowerShell.

We can now do this:

```bash
./extract.cs orders.csv | ./analyse.cs | ./report.cs > report.md
```

So here, we have an `extract.cs` which reads some data, an `analyse.cs` which processes them, and the `report.cs` formats the output:
```md
| Customer | Total |
|---|---|
| Northwind | 339.90 |
| Fabrikam | 285.50 |
| Contoso | 235.25 |

```
## `C#` as glue: CI/CD

Up to now, we had to use a plethora of scripting languages for CI/CD work: shell files, Python, PowerShell, Ant, `Jenkinsfile`, you name it. Now, we can do all this with C#.

Here is a test how to insert a version in a CI/CD system into a file-based app. Let's assume that in your CI/CD system, the version will be in an environment variable.

```shell
$ head -2 ver.cs
#!/usr/bin/env dotnet
#:property Version=$(BUILD_VERSION)
$ dotnet ver.cs
RuntimeType 'Program' from assembly System.Private.CoreLib 11.0.0.0
Money 'Money { value = 0 }' from assembly ver 1.0.0.0
$ export BUILD_VERSION=7.8.9
$ dotnet ver.cs --no-cache
RuntimeType 'Program' from assembly System.Private.CoreLib 11.0.0.0
Money 'Money { value = 0 }' from assembly ver 7.8.9.0
```
Note how we have to specify `--no-cache` to the compilation so that the directives get evaluated again.

## But is it fast enough?

The question is of course how it performs. Here is a comparison, running both Python and C# on similar tasks: One simple `hello.cs` and one small workload. Because a file-based app can have wildly different runtimes depending on cache status, but in a real scenario you would expect it to run from the cache.
Still, Python is good:

| Run                           | hello     | word count, 10 MB |
| ----------------------------- | --------- | ----------------- |
| `python x.py`                 | 67 ms     | 365 ms            |
| `dotnet run x.cs` (cached)    | 220 ms    | 484 ms            |
| `dotnet publish` → native exe | **36 ms** | **277 ms**        |

`dotnet run` is slower than Python, even cached. It has a constant overhead of about 150 ms, which is the `dotnet` CLI checking the cache. The cached program itself starts about as fast as Python (77 ms).

But when you build the file-based app (natively), then run the native executable directly, that is a little bit faster (no surprise there). But in a case where you need to run very very often very very fast, that is probably what you should do.

If you do that, the question is the size footprint on the machine - native AOT gets big. For the `hello.cs` used in this demo, building it the default way as native AOT gave one large executable with 1.1 MB. This can be ported onto a machine with no .NET. If the machine has .NET installed (like a machine that has `dotnet` installed probably will), you can use `#:property PublishAot=false`, and then you get the classic small exe plus a `dll`, which needs the .NET runtime.

## Discriminated Unions (vs Closed Hierarchies)

Coming from C, you know what a union is. It gives you the ability to interpret a piece of memory as two different things:
```C
// C: same memory, two views
union Value
{
    int i;
    float f;
};
```
But we need nothing new for that in C#, C# already has that:

```C#
// C#: the same with StructLayout
[StructLayout(LayoutKind.Explicit)]
struct Value
{
    [FieldOffset(0)] public int I;
    [FieldOffset(0)] public float F;
}
```


C# 15 now has **Discriminated unions**. That is a *different concept* from a C `union`.

*Discriminated unions* are about modelling (instead of memory). It is about making "closed" types: Types where the compiler has complete knowledge about what the type can be. C# 15 brings two new features for that: Closed hierarchies and discriminated unions.

### Problem 1
```C#
static string Describe(PaymentResult r) => r switch <-- CS8509
{
    Approved a => $"Approved {a.Amount}",
    Declined d => $"Declined: {d.Reason}",
    FraudSuspected f => $"Fraud score {f.Score}",
};

abstract record PaymentResult;
record Approved(decimal Amount) : PaymentResult;
record Declined(string Reason) : PaymentResult;
record FraudSuspected(int Score) : PaymentResult;
```

Even though we have only 3 choices for a `PaymentResult`, the compiler does not know. This switch statement exhaustively enumerates all `PaymentResult`s, but the compiler still shows a warning, telling you you should handle other cases, at least the general case (`_`).
### Problem 2

Before C# 15, you can define hierarchies of types, but the compiler has no knowledge what is part of the hierarchy.

Here is an example: A `PaymentResult` is an abstract record, and can exactly be an `Approved` or a `Declined`.
```C#
Console.WriteLine(Describe(new Declined("Card expired")));
static string Describe(PaymentResult r) => r switch
{
    Approved a => $"Approved {a.Amount}",
    Declined d => $"Declined: {d.Reason}",
    _ => throw
};

abstract record PaymentResult;
record Approved(decimal Amount) : PaymentResult;
record Declined(string Reason) : PaymentResult;
```
Tomorrow, someone adds another `PaymentResult`:
```C#
record FraudSuspected(int Score) : PaymentResult;
```
The `switch` in the `Describe` method will not know that a case was added, and the code will compile and ship with an exception to be discovered later.

C# has two new features to help with these problems:
## Closed Hierarchies

Instead of making the parent record `abstract`, you can now make it `closed`. That tells the compiler that the children of that `closed` abstract record are all defined within its assembly, and that is the exhaustive list of all its children.
This means the compiler knows every possible child class of the `closed` record, and so knows if an enumeration is exhaustive or not:

```C#
static string Describe(PaymentResult r) => r switch <-- no warning
{
    Approved a => $"Approved {a.Amount}",
    Declined d => $"Declined: {d.Reason}",
    FraudSuspected f => $"Fraud score {f.Score}",
};

closed record PaymentResult;
record Approved(decimal Amount) : PaymentResult;
record Declined(string Reason) : PaymentResult;
record FraudSuspected(int Score) : PaymentResult;
```

If here, the `PaymentResult` is declared closed, and does not have any more children. The compiler warning then goes away. This solves **Problem 1**.

It does not solve Problem 2: For that, we need **Discriminated Unions**

### Discriminated Unions

Discriminated Unions allow you to enumerate the types explicitly that you want to deal with. These types do not need a common base class, and they don't all need to be in the same assembly. You can even use types that are defined elsewhere.

```C#
static string Describe(PaymentResult r) => r switch
{
    Approved a => $"Approved {a.Amount}",
    Declined d => $"Declined: {d.Reason}",
    FraudSuspected f => $"Fraud suspected: {f.Score}",
    HttpRequestException e => $"Gateway error {(int?)e.StatusCode}: {e.Message}"
};

record Approved(decimal Amount);
record Declined(string Reason);
record FraudSuspected(int Score);

union PaymentResult(Approved, Declined, FraudSuspected, HttpRequestException);
```

* You can combine any types you like into your `union`.
* The compiler knows when you have enumerated them all, and does not warn.
* The compiler knows when you are missing one, and does warn in that case.

This solves **Problem 2**.
### Comparison

|                            | Abstract record        | Closed record | C# 15 `union`                 |
| -------------------------- | ---------------------- | ------------- | ----------------------------- |
| The list of cases          | open                   | closed        | closed                        |
| Common base class required | yes                    | yes           | no                            |
| External types can be used | no                     | no            | yes                           |
| All cases handled          | still warns, wants `_` | no warning    | no warning                    |
| A case missing             | same warning           | no warning    | names the missing case        |
| A case added later         | hidden by `_ => throw` | no warning    | every incomplete switch warns |

## "AI writes the code"

Going back to the original thought: "Why care about new language features? AI writes the code now". I think we see here that a new language version can give us something AI alone cannot provide. Nothing in this is just about "making typing faster" (even though it sometimes does that too).

AI writes boilerplate, code and tests. Humans design form and architecture, define constraints, and adapt to the real world.
* File-based apps are about more than coding convenience. They open the door to new architectures. AI may help with design -- but I can now give it new architecture styles to design with me.
* Closed records and unions are not at all about coding convenience, but about a stronger modelling concept, from which AI-generated code benefits as well.
* AI makes mistakes. Closed records and unions now give better warning messages, which improves code correctness.

Why care about new language features? Decide for yourself.

## Try it yourself

All examples from the talk: [CSharp_As_Glue/experiments at main · bbmmcodegirl/CSharp_As_Glue](https://github.com/bbmmcodegirl/CSharp_As_Glue/tree/main/experiments)

You need the .NET 11 SDK. Every folder is one experiment; the README in the folder says what to run and what to look for.
