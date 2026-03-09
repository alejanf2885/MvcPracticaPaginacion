namespace MvcPracticaPaginacion.Models
{
    public class DepartamentoPaginado
    {
        public Departamento Departamento { get; set; }
        public int Registros { get; set; }
        public Empleado Empleado { get; set; }
        public int Posicion { get; set; }
    }
}
