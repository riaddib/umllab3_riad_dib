# Lab3Uml – Car Class (C# Console Application)

**Author:** Thibault Michaud
**Course:** Oriented Analysis and Design with UML – Lab 3 (individual)

## Description
A simple C# console application (.NET 8) with a `Car` class.
A car has properties (brand, model, year, speed) and methods to display its
information, accelerate, stop and calculate its age.

## Project setup (steps followed)
1. Created a new C# Console App named `Lab3Uml` (PascalCase, no spaces).
2. Replaced the top-level statements with the full classical C# template (`namespace` / `class Program` / `static void Main`).
3. Renamed the namespace from `MyApp` to `Lab3Uml` (same as the folder name).
4. Added a new class `Car` in its own file `Car.cs`.

## How to run
- **Visual Studio:** open `Lab3Uml.sln`, then press **F5**.
- **Command line:** `dotnet run --project Lab3Uml`

## UML Class Diagram

```mermaid
classDiagram
    class Car {
        +string Brand
        +string Model
        +int Year
        +int Speed
        +Car()
        +Car(brand: string, model: string, year: int)
        +DisplayInfo() void
        +Accelerate(amount: int) void
        +Stop() void
        +GetAge(currentYear: int) int
    }
    class Program {
        -Main(args: string[])$ void
    }
    Program ..> Car : uses
```

## Concepts used
| Concept | Where |
|---|---|
| Data types | `string`, `int` |
| Properties | `Brand`, `Model`, `Year`, `Speed` |
| Default and parameterized constructors | `Car()` and `Car(brand, model, year)` |
| `void` methods | `DisplayInfo()`, `Accelerate()`, `Stop()` |
| Method with a return value | `GetAge()` returns an `int` |
| Objects | `car1` and `car2` created with `new` |
