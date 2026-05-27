using spaceEmpleado;

Empleado[] empleados = new Empleado[]
{
    new Empleado("esteban", "moreno", new DateTime(2004, 12,3), 's', new DateTime(2021, 3,3), 650000, Empleado.Cargos.Ingeniero),
    new Empleado("pepito", "aaaaaa", new DateTime(1993, 12,3), 'c', DateTime.Now.AddYears(-15) , 650000, Empleado.Cargos.Ingeniero),
    new Empleado("chavo", "del8", new DateTime(2004, 12,3), 's', new DateTime(2021, 3,3), 650000, Empleado.Cargos.Ingeniero)
};
double montoTotal = 0;
foreach (var empleado in empleados)
{
    montoTotal += empleado.salario();
}

Console.WriteLine("El monto total en salario es: "+montoTotal);

int mayor = 65;
int cual = 0;

for (int i = 0; i < empleados.Length; i++)
{
    if (empleados[i].jubilacion() < mayor)
    {
        mayor = empleados[i].jubilacion();
        cual = i;
    }
}

Console.WriteLine($"empleado mas proximo a jubilarse: ");
empleados[cual].mostrar();
