using CarroApp;

public class Pickup : Carro
{
    public double Cacamba {get; set;} 

    public void Carregar(double volume)
    {
        Console.WriteLine($"[AÇÃO] Tentando carregar {volume}m³ na caçamba da {Modelo}...");
        if (volume <= Cacamba)
        {
            Console.WriteLine($"[SUCESSO] Carga carregada com sucesso! Espaço ocupado: {volume}m³ / {Cacamba}m³.\n");
        }
        else
        {
            Console.WriteLine($"[ERRO] Volume excede a capacidade! O limite é {Cacamba}m³.\n");
        }
    }
}