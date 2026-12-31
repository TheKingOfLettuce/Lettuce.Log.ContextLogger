# Lettuce.Log.ContextLogger

A logger that use caller service attributes to log context aware information like class name, method name, or line number.

[![Build](https://github.com/TheKingOfLettuce/Lettuce.Log.ContextLogger/actions/workflows/build.yml/badge.svg)](https://github.com/TheKingOfLettuce/Lettuce.Log.ContextLogger/actions/workflows/build.yml)

## Quick Start

```csharp
public class MyClass {
    private readonly ContextLogger _log;

    public MyClass() {
        _log = ContextLogger.CreateFromGlobal<MyClass>();
        MyMethod1();
        MyMethod2();
    }

    public void MyMethod1() {
        _log.Info("Something happened here");
    }

    public void MyMethod2() {
        _log.Info("Something also happened here");
    }
}

Log.ReassignLogger(new Logger(ContextLogger.DEFAULT_TEMPLATE));
_ = new MyClass();
```
The code above would create the output:
```
INFORMATION (MyClass/MyMethod1:11) Something happened here
INFORMATION (MyClass/MyMethod2:15) Something also happened here
```

## Logging to the global logger

`ContextLogger.CreateFromGlobal(...)` and `ContextLog<T>` look up `Log.Logger` on every call, so they keep working after `Log.ReassignLogger(...)`. It's safe to create them in static fields before the global logger is configured:

```csharp
static class MyStaticHelper {
    // static classes can't be type arguments, so use CreateFromGlobal here instead of ContextLog<T>
    static readonly ContextLogger _log = ContextLogger.CreateFromGlobal(typeof(MyStaticHelper));
}

ContextLog<MyClass>.Info("no instance needed");
```

To make `ContextLog<T>` read like a plain static, alias it at the top of the file:

```csharp
using Log = Lettuce.Log.Context.ContextLog<MyApp.MyClass>;

Log.Info("no type argument needed");
```

The type in the alias must be fully qualified. Within that file, `Log` now means the alias, so use `Lettuce.Log.Core.Log` to reach the original.

> [!WARNING]
> Don't wrap the global with `Log.Logger.CreateContextLogger<T>()` or `new ContextLogger(Log.Logger, ...)`. Those stay bound to that exact logger instance, and `Log.ReassignLogger(...)` disposes it by default, so later log messages are silently dropped. Use `CreateFromGlobal` or `ContextLog<T>` for the global logger.

## See Also
- [Caller Service Attributes](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/attributes/caller-information)
- [Lettuce.Log.Core](https://github.com/TheKingOfLettuce/Lettuce.Log.Core)