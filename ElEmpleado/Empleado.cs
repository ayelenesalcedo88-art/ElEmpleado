using System;

namespace ElEmpleado
{
    public class Empleado
    {
        
        private string nombre;
        private string apellido;
        private string sexo;
        private DateTime fechaNacimiento;
        private DateTime fechaIngreso;
        private decimal salario;

        
        public Empleado(string pNombre, string pApellido, string pSexo,
                        DateTime pFechaNacimiento, DateTime pFechaIngreso, decimal pSalario)
        {
            nombre = pNombre;
            apellido = pApellido;
            sexo = pSexo;
            fechaNacimiento = pFechaNacimiento;
            fechaIngreso = pFechaIngreso;
            salario = pSalario;
        }

        
        public string DarNombre()
        {
            return nombre;
        }

        public string DarApellido()
        {
            return apellido;
        }

        public string DarSexo()
        {
            return sexo;
        }

        public DateTime DarFechaNacimiento()
        {
            return fechaNacimiento;
        }

        public DateTime DarFechaIngreso()
        {
            return fechaIngreso;
        }

        public decimal DarSalario()
        {
            return salario;
        }

        
        public void ModificarSalario(decimal pSalario)
        {
            salario = pSalario;
        }

       
        public int CalcularEdad()
        {
            int edad = DateTime.Now.Year - fechaNacimiento.Year;
            if (DateTime.Now < fechaNacimiento.AddYears(edad))
            {
                edad = edad - 1;
            }
            return edad;
        }

        
        public int CalcularAntiguedad()
        {
            int antiguedad = DateTime.Now.Year - fechaIngreso.Year;
            if (DateTime.Now < fechaIngreso.AddYears(antiguedad))
            {
                antiguedad = antiguedad - 1;
            }
            return antiguedad;
        }

        
        public decimal CalcularPrestaciones()
        {
            return (CalcularAntiguedad() * salario) / 12;
        }
    }
}