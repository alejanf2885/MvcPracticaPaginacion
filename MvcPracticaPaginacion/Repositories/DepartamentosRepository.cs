using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MvcPracticaPaginacion.Data;
using MvcPracticaPaginacion.Models;
using System.Data;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

#region STORED PROCEDURE

//CREATE OR ALTER PROCEDURE SP_EMPLEADO_PAGINADO_DEPT
//    @iddept INT,
//    @posicion INT,
//    @registros INT OUTPUT 
//AS
//BEGIN
//    SELECT @registros = COUNT(EMP_NO) 
//    FROM EMP 
//    WHERE DEPT_NO = @iddept;

//SELECT EMP_NO, APELLIDO, OFICIO, DEPT_NO
//    FROM (
//        SELECT EMP_NO, APELLIDO, OFICIO, DEPT_NO,
//          CAST (ROW_NUMBER() OVER(ORDER BY APELLIDO) as INT) AS POSICION
//        FROM EMP
//        WHERE DEPT_NO = @iddept
//    ) AS QUERY
//    WHERE POSICION = @posicion;
//--WHERE POSICION >= @posicion AND POSICION< (@posicion + 3)
//    --para lista
//END







#endregion



namespace MvcPracticaPaginacion.Repositories
{
    public class DepartamentosRepository
    {
        private Context context;

        public DepartamentosRepository(Context context)
        {
            this.context = context;
        }


        public async Task<List<Departamento>> GetDepartamentosAsync()
        {
            var consulta = from datos in this.context.Departamentos
                           select datos;
            return await consulta.ToListAsync();
        }

        public async Task<Departamento> FindDepartamentoAsync(int id)
        {
            var consulta = from datos in this.context.Departamentos
                           .Where(z => z.IdDept == id)
                           select datos;
            return await consulta.FirstOrDefaultAsync();
        }

        public async Task<DepartamentoPaginado> GetDepartamentoPaginadoAsync(int id, int posicion)
        {
            string sql = "SP_EMPLEADO_PAGINADO_DEPT @iddept, @posicion, @registros OUT";

            SqlParameter pamId = new SqlParameter("@iddept", id);
            SqlParameter pamPosicion = new SqlParameter("@posicion", posicion);

            SqlParameter pamRegistros = new SqlParameter("@registros", 0);
            pamRegistros.Direction = ParameterDirection.Output;
            pamRegistros.DbType = DbType.Int32;

            List<Empleado> empleados = await this.context.Empleados.FromSqlRaw(sql, pamId, pamPosicion, pamRegistros).ToListAsync();

            Empleado empleado = empleados.FirstOrDefault();

            int registros = (int)pamRegistros.Value;

            return new DepartamentoPaginado
            {
                Departamento = await this.FindDepartamentoAsync(id),
                Empleado = empleado,
                Registros = registros,
                Posicion = posicion
            };
        }
    }
}
