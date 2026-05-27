using espacioCalculadora;

Calculadora calc = new Calculadora();

double dato;

Console.WriteLine("Ingrese el numero con el que desea operar: ");
double.TryParse(Console.ReadLine(), out dato);
bool continuar = true;

while (continuar)
{
    Console.Write("Ingrese operación (+, -, *, /, limpiar) o 'salir': ");
    string? operacion = Console.ReadLine();
    if (!string.IsNullOrEmpty(operacion)) operacion.Trim().ToLower();
    if (operacion == "salir")
    {
        continuar = false;
        Console.WriteLine("\n¡Gracias por usar la calculadora! Hasta luego.");
        break;
    }

    if (operacion == "limpiar")
    {
        calc.limpiar();
        Console.WriteLine("Calculadora reiniciada a 0.");
        continue; 
    }

    if (operacion != "+" && operacion != "-" && operacion != "*" && operacion != "/")
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Error: Operación no reconocida. Intente de nuevo.");
        Console.ResetColor();
        continue;
    }
    Console.WriteLine("Ingrese el siguiente numero: ");
    double numero;
    bool num = double.TryParse(Console.ReadLine(), out numero);
    if (!num)
    {
        Console.WriteLine("Valor no numerico ingresado");
        continue;
    }
    switch (operacion)
    {
        case "+":
            calc.Sumar(numero);
            break;
        case "-":
            calc.Resta(numero);
            break;
        case "*":
            calc.Multiplicar(numero);
            break;
        case "/":
            calc.Dividir(numero);
            break;
    }
    Console.WriteLine($"El resultado es: {calc.resultado}");
}