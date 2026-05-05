// Importa o namespace Carro para usar a classe Carro
using CarroApp;

Console.WriteLine("====================================================");
Console.WriteLine("           PROJETO POO: SISTEMA DE CARROS           ");
Console.WriteLine("====================================================\n");

// 1. Carro
Console.WriteLine("--- Exemplo 1: Classe Base (Carro) ---");
var novoCarro = new Carro();
novoCarro.Ano = 2020;
novoCarro.Modelo = "Corolla";
novoCarro.Cor = "Cinza";

Console.WriteLine($"Carro registrado: {novoCarro.Modelo}, Ano: {novoCarro.Ano}, Cor: {novoCarro.Cor} \n");

// 2. Sub-Classe de Carro - Pickup ( Com atributo Caçamba )
Console.WriteLine("--- Exemplo 2: Herança (Pickup) ---");
var novaPickup = new Pickup{ Ano = 2019, Modelo = "S10", Cor = "Preta", Cacamba = 1.5 };
Console.WriteLine($"Pickup registrada: {novaPickup.Modelo}, Ano: {novaPickup.Ano}, Cor: {novaPickup.Cor}, Capacidade Caçamba: {novaPickup.Cacamba}m³ \n");

// 3. Exemplo de Mensagem/Método para Pickup
Console.WriteLine("--- Exemplo 3: Mensagem entre Objetos (Método) ---");
novaPickup.Carregar(0.5); 
novaPickup.Carregar(2.7); 

Console.WriteLine("====================================================");
Console.WriteLine("           FIM DA EXECUÇÃO                          ");
Console.WriteLine("====================================================");