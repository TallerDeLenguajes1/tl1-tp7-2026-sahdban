namespace spaceEmpleado
{
    public class Empleado
    {
        string Nombre;
        string Apellido;
        DateTime FechaNacimiento;
        char EstadoCivil;
        DateTime FechaIngreso;
        double SueldoBasico;

        public enum Cargos
        {
            Auxiliar,
            Administrativo,
            Ingeniero,
            Especialista,
            Investigador
        }
        Cargos Cargo;

        public Empleado(string nombre, string apellido, DateTime fechaNacimiento, char estadoCivil, DateTime fechaIngreso, double sueldo, Cargos cargo)
        {
            Nombre = nombre;
            Apellido = apellido;
            FechaNacimiento = fechaNacimiento;
            EstadoCivil = estadoCivil;
            FechaIngreso = fechaIngreso;
            SueldoBasico = sueldo;
            Cargo = cargo;
        }
        public int Antiguedad()
        {
            return DateTime.Now.Year - FechaIngreso.Year;
        }
        public int edad()
        {
            return DateTime.Now.Year - FechaNacimiento.Year;
        }
        public int jubilacion()
        {
            return 65 - edad();
        }

        public double salario()
        {
            double adicional = (Antiguedad() < 20) ? SueldoBasico*(Antiguedad()/100.0) : SueldoBasico*0.25;

            if (Cargo == Cargos.Especialista || Cargo == Cargos.Ingeniero) adicional *= 1.5;
            if (EstadoCivil == 'c') adicional += 150000;
            return SueldoBasico+adicional;
        }
        public void mostrar()
        {
            Console.WriteLine($"Los datos del empleado son: {Apellido}, {Nombre}, {FechaNacimiento}, {FechaIngreso}, {EstadoCivil}, {FechaIngreso}, {SueldoBasico}, {salario()}");
        }
    }
}