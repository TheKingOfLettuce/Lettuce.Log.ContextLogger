# Lettuce.Log.ContextLogger

A logger that use caller service attributes to log context aware information like class name, method name, or line number.

[![Build](https://github.com/TheKingOfLettuce/Lettuce.Log.ContextLogger/actions/workflows/build.yml/badge.svg)](https://github.com/TheKingOfLettuce/Lettuce.Log.ContextLogger/actions/workflows/build.yml)

## Quick Start

```csharp
public class MyClass {
    private readonly ContextLogger<MyClass> _log;

    public MyClass() {
        _log = ContextLogger<MyClass>.CreateFromGlobal();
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

Log.ReassignLogger(new Logger(ContextLoggerExtension.DEFAULT_TEMPLATE));
_ = new MyClass();
```
The code above would create the output:
```
INFORMATION (MyClass/MyMethod1:11) Something happened here
INFORMATION (MyClass/MyMethod1:15) Something also happened here
```

## See Also
- [Caller Service Attributes](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/attributes/caller-information)
- [Lettuce.Log.Core](https://github.com/TheKingOfLettuce/Lettuce.Log.Core)