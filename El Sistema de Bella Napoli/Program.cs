namespace El_Sistema_de_Bella_Napoli;

class Program
{
    static void Main(string[] args)
    {
   
        List<string> ingredientesBase = new List<string> { "Mozzarella", "Tomate" };
        
    
        List<string> ingredientesVegetarianos = new List<string> 
        { 
            "Pimiento", 
            "Tofu" 
        };
        
     
        List<string> ingredientesNoVegetarianos = new List<string> 
        { 
            "Peperoni", 
            "Jamón", 
            "Salmón" 
        };
        

        Console.WriteLine("=== Bienvenido a Bella Napoli ===");
        Console.WriteLine("\n¿Desea una pizza vegetariana? (S/N): ");
        string? respuesta = Console.ReadLine()?.Trim().ToUpper();
        
        bool esVegetariana = respuesta == "S";
        
        
        List<string> ingredientesDisponibles;
        

        if (esVegetariana)
        {
            ingredientesDisponibles = ingredientesVegetarianos;
            Console.WriteLine("\n--- Ingredientes Vegetarianos Disponibles ---");
        }
        else
        {
            ingredientesDisponibles = ingredientesNoVegetarianos;
            Console.WriteLine("\n--- Ingredientes No Vegetarianos Disponibles ---");
        }
        
   
        for (int i = 0; i < ingredientesDisponibles.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {ingredientesDisponibles[i]}");
        }
        

        Console.Write($"\nSeleccione UN ingrediente (1-{ingredientesDisponibles.Count}): ");
        int opcion = int.Parse(Console.ReadLine());
        string ingredienteElegido = ingredientesDisponibles[opcion - 1];

        Console.WriteLine("\n========================================");
        Console.WriteLine("         RESUMEN DE SU PEDIDO");
        Console.WriteLine("========================================");
        Console.WriteLine($"Tipo de Pizza: {(esVegetariana ? "VEGETARIANA" : "NO VEGETARIANA")}");
        Console.WriteLine("\nIngredientes:");
        
        foreach (string ingrediente in ingredientesBase)
        {
            Console.WriteLine($"  - {ingrediente}");
        }
        
        Console.WriteLine($"  - {ingredienteElegido}");
        
        Console.WriteLine("\n¡Gracias por su pedido en Bella Napoli!");
        Console.WriteLine("========================================");
    }
}