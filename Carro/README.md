# Projeto: C-POO-playground
[Read this in English](README.en.md)

Este é um projeto educacional desenvolvido para praticar conceitos fundamentais de **Programação Orientada a Objetos (POO)** em C#.

## Conceitos Demonstrados

1. **Classe**: O modelo base para representar objetos (`Carro`).
2. **Atributos**: Propriedades que definem as características de um objeto (`Ano`, `Modelo`, `Cor`).
3. **Herança**: A classe `Pickup` herda todas as características de `Carro`, mas adiciona novas funcionalidades (`Cacamba`).
4. **Mensagens (Métodos)**: A capacidade de um objeto executar ações e interagir (`Carregar()`).

## Estrutura do Projeto

- `models/Carro.cs`: Classe base com propriedades comuns.
- `models/Pickup.cs`: Subclasse que estende `Carro` com funcionalidade específica de carga.
- `Program.cs`: Código principal onde instanciamos objetos e observamos a interação.

## Como Executar

Certifique-se de ter o .NET SDK instalado. Navegue até a pasta do projeto no terminal e execute:

```bash
dotnet run
```

Este comando irá compilar e rodar o projeto, exibindo as interações no terminal.
