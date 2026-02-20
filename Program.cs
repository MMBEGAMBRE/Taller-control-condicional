namespace ConsoleApp1;

class Program
{
    static void Main(string[] args)
    {
        
        int numero; 
Console.Write("Ingrese un número para determinar si es positivo: ");
 numero = int.Parse(Console.ReadLine());

string resultado = CheckNumber(numero);
Console.WriteLine(resultado);
    }
    static string  CheckNumber(int numero)
    {
        if (numero > 0)
        {
            return "el numero es positivo";
        }
        else if (numero < 0)
        {
            return "el numero es negativo";
        }
        else
        {
            return"el numero es cero";
        }
    }

}