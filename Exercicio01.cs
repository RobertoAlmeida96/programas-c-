static class Exercicio01
{
    public static void Run()
    {
        // Escreva seu código aqui
        Console.WriteLine("\nDigite um número: ");
        int numeroDigitado = int.Parse(Console.ReadLine()!);

        string resultado = Classificar(numeroDigitado);
        Console.WriteLine(resultado);
    }
        static string Classificar(int numero)
        {
            if (numero == 0)
                return "Número igual a 0";
            else if (numero < 0)
                return "Número negativo"; 
            else
                return "Número positivo"; 
        }
}

