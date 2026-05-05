# Project: C-POO-playground
[Leia este projeto em Português](README.md)

This is an educational project designed to practice fundamental concepts of **Object-Oriented Programming (OOP)** in C#.

## Concepts Demonstrated

1. **Class**: The base model to represent objects (`Carro` / `Car`).
2. **Attributes**: Properties that define an object's characteristics (`Ano` / `Year`, `Modelo` / `Model`, `Cor` / `Color`).
3. **Inheritance**: The `Pickup` class inherits all characteristics from `Carro` while adding new functionality (`Cacamba` / `TruckBed`).
4. **Messages (Methods)**: The capability of an object to execute actions and interact (`Carregar()` / `Load()`).

## Project Structure

- `models/Carro.cs`: Base class with shared properties.
- `models/Pickup.cs`: Subclass that extends `Carro` with specific truck bed functionality.
- `Program.cs`: Main code where we instantiate objects and observe interactions.

## How to Run

Ensure you have the .NET SDK installed. Navigate to the project folder in your terminal and run:

```bash
dotnet run
```

This command will compile and run the project, displaying the interactions in your terminal.
