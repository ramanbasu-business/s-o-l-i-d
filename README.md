# SOLID Design Principles

This project is a small console app that demonstrates the five SOLID principles with simple, runnable examples.

## What You Can Run

When you start the app, you get a menu with these options:

1. Single Responsibility Principle (SRP)
2. Open/Closed Principle (OCP)
3. Liskov Substitution Principle (LSP)
4. Interface Segregation Principle (ISP)
5. Dependency Inversion Principle (DIP)
6. Non-Dependency Inversion example
7. Exit

## Principles

### SRP - Single Responsibility Principle
A class should have one clear responsibility and one reason to change.

This project includes:
- `UserService_Non_SRP` for the mixed-responsibility version
- `UserService` for the cleaner version

### OCP - Open/Closed Principle
A class should be open for extension but closed for modification.

The shape example shows how to add new shapes without changing the area-calculation loop.

### LSP - Liskov Substitution Principle
* Objects of a base type should be replaceable with objects of derived types without breaking the program. *
* Lean interfaces make it easier to avoid design violations.
* Do not bypass functionality: Empty method overrides used to "hide" inherited logic indicate a faulty hierarchy.
* Subclasses cannot throw unexpected exceptions for inherited methods.
* 
* The Cash and Online payment examples show how to use the right abstractions. *

### ISP - Interface Segregation Principle
Clients should not be forced to depend on methods they do not use.

The role example splits one large responsibility into smaller interfaces such as lead work and programmer work.

### DIP - Dependency Inversion Principle
High-level code should depend on abstractions, not concrete classes.

The DIP example uses `ILogger` so the exporter does not care which logger implementation is used.

### Non-DIP Example
This is the contrasting version where the exporter directly creates concrete loggers and becomes tightly coupled.

## Goal

The goal of the project is to keep each principle easy to understand by showing a small before-and-after style example.
