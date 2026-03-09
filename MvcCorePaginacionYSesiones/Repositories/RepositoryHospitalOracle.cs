using System.Data;

using Microsoft.EntityFrameworkCore;
using MvcCorePaginacionYSesiones.Data;
using MvcCorePaginacionYSesiones.Models;
using Oracle.ManagedDataAccess.Client;

#region VIEWS Y STORED PROCEDURES ORACLE

/*
-- VISTA DE DEPARTAMENTOS CON POSICIÓN
CREATE OR REPLACE VIEW V_DEPARTAMENTOS_INDIVIDUAL AS
SELECT 
    ROW_NUMBER() OVER (ORDER BY DEPT_NO) AS POSICION,
    DEPT_NO, DNOMBRE, LOC 
FROM DEPT;

-- PROCEDURE GRUPO DEPARTAMENTOS
CREATE OR REPLACE PROCEDURE SP_GRUPO_DEPARTAMENTOS(
    p_posicion IN NUMBER,
    p_cursor OUT SYS_REFCURSOR
)
AS
BEGIN
    OPEN p_cursor FOR
    SELECT DEPT_NO, DNOMBRE, LOC 
    FROM V_DEPARTAMENTOS_INDIVIDUAL
    WHERE POSICION >= p_posicion AND POSICION < (p_posicion + 2);
END;
/

-- VISTA DE EMPLEADOS CON POSICIÓN
CREATE OR REPLACE VIEW V_GRUPO_EMPLEADOS AS
SELECT 
    ROW_NUMBER() OVER (ORDER BY APELLIDO) AS POSICION,
    EMP_NO, APELLIDO, OFICIO, SALARIO, DEPT_NO
FROM EMP;

-- PROCEDURE GRUPO EMPLEADOS
CREATE OR REPLACE PROCEDURE SP_GRUPO_EMPLEADOS(
    p_posicion IN NUMBER,
    p_cursor OUT SYS_REFCURSOR
)
AS
BEGIN
    OPEN p_cursor FOR
    SELECT EMP_NO, APELLIDO, OFICIO, SALARIO, DEPT_NO
    FROM V_GRUPO_EMPLEADOS
    WHERE POSICION >= p_posicion AND POSICION < (p_posicion + 3);
END;
/

-- PROCEDURE GRUPO EMPLEADOS POR OFICIO CON OUT
CREATE OR REPLACE PROCEDURE SP_GRUPO_EMPLEADOS_OFICIO(
    p_posicion IN NUMBER,
    p_oficio IN VARCHAR2,
    p_registros OUT NUMBER,
    p_cursor OUT SYS_REFCURSOR
)
AS
BEGIN
    -- Contar registros
    SELECT COUNT(EMP_NO) INTO p_registros
    FROM EMP
    WHERE OFICIO = p_oficio;
    
    -- Seleccionar empleados paginados
    OPEN p_cursor FOR
    SELECT EMP_NO, APELLIDO, OFICIO, SALARIO, DEPT_NO
    FROM (
        SELECT 
            ROW_NUMBER() OVER (ORDER BY APELLIDO) AS POSICION,
            EMP_NO, APELLIDO, OFICIO, SALARIO, DEPT_NO
        FROM EMP
        WHERE OFICIO = p_oficio
    )
    WHERE POSICION >= p_posicion 
      AND POSICION < (p_posicion + 3);
END;
/

-- PROCEDURE EMPLEADO POR DEPARTAMENTO Y POSICIÓN
CREATE OR REPLACE PROCEDURE SP_EMPLEADO_DEPT_POSICION(
    p_iddept IN NUMBER,
    p_posicion IN NUMBER,
    p_registros OUT NUMBER,
    p_cursor OUT SYS_REFCURSOR
)
AS
BEGIN
    -- Contar total de empleados
    SELECT COUNT(*) INTO p_registros
    FROM EMP
    WHERE DEPT_NO = p_iddept;
    
    -- Seleccionar empleado en posición específica
    OPEN p_cursor FOR
    SELECT EMP_NO, APELLIDO, OFICIO, SALARIO, DEPT_NO
    FROM (
        SELECT
            ROW_NUMBER() OVER (ORDER BY EMP_NO) AS POSICION,
            EMP_NO, APELLIDO, OFICIO, SALARIO, DEPT_NO
        FROM EMP
        WHERE DEPT_NO = p_iddept
    )
    WHERE POSICION = p_posicion;
END;
/

-- PROCEDURE PAGINACIÓN EMPLEADOS POR DEPARTAMENTO
CREATE OR REPLACE PROCEDURE SP_EMPLEADOS_DEPT_PAGINACION(
    p_iddept IN NUMBER,
    p_posicion IN NUMBER,
    p_registros OUT NUMBER,
    p_cursor OUT SYS_REFCURSOR
)
AS
BEGIN
    -- Contar total de empleados en el departamento
    SELECT COUNT(*) INTO p_registros
    FROM EMP
    WHERE DEPT_NO = p_iddept;
    
    -- Obtener grupo de empleados paginados (3 por página)
    OPEN p_cursor FOR
    SELECT EMP_NO, APELLIDO, OFICIO, SALARIO, DEPT_NO
    FROM (
        SELECT 
            ROW_NUMBER() OVER (ORDER BY APELLIDO) AS POSICION,
            EMP_NO, APELLIDO, OFICIO, SALARIO, DEPT_NO
        FROM EMP
        WHERE DEPT_NO = p_iddept
    )
    WHERE POSICION >= p_posicion 
      AND POSICION < (p_posicion + 3);
END;
/
*/
#endregion

namespace MvcCorePaginacionYSesiones.Repositories
{
    public class RepositoryHospitalOracle
    {
        private HospitalContext context;

        public RepositoryHospitalOracle(HospitalContext context)
        {
            this.context = context;
        }

        public async Task<int> GetNumeroRegistrosVistaDepartamentosAsync()
        {
            return await this.context.VistaDepartamentos.CountAsync();
        }

        public async Task<VistaDepartamento> GetVistaDepartamentoAsync(int posicion)
        {
            VistaDepartamento departamento = await this
                .context.VistaDepartamentos.Where(z => z.Posicion == posicion)
                .FirstOrDefaultAsync();
            return departamento;
        }

        public async Task<List<VistaDepartamento>> GetGrupoVistaDepartamentoAsync(int posicion)
        {
            var consulta =
                from datos in this.context.VistaDepartamentos
                where datos.Posicion >= posicion && datos.Posicion < (posicion + 2)
                select datos;
            return await consulta.ToListAsync();
        }

        public async Task<List<Departamento>> GetGrupoDepartamentosAsync(int posicion)
        {
            string sql = "BEGIN SP_GRUPO_DEPARTAMENTOS(:p_posicion, :p_cursor); END;";
            
            OracleParameter pamPos = new OracleParameter("p_posicion", OracleDbType.Int32);
            pamPos.Value = posicion;
            
            OracleParameter pamCursor = new OracleParameter("p_cursor", OracleDbType.RefCursor);
            pamCursor.Direction = ParameterDirection.Output;

            var consulta = this.context.Departamentos.FromSqlRaw(sql, pamPos, pamCursor);
            return await consulta.ToListAsync();
        }

        public async Task<int> GetEmpleadosCountAsync()
        {
            return await this.context.Empleados.CountAsync();
        }

        public async Task<List<Empleado>> GetGrupoEmpleadosAsync(int posicion)
        {
            string sql = "BEGIN SP_GRUPO_EMPLEADOS(:p_posicion, :p_cursor); END;";
            
            OracleParameter pamPos = new OracleParameter("p_posicion", OracleDbType.Int32);
            pamPos.Value = posicion;
            
            OracleParameter pamCursor = new OracleParameter("p_cursor", OracleDbType.RefCursor);
            pamCursor.Direction = ParameterDirection.Output;

            var consulta = this.context.Empleados.FromSqlRaw(sql, pamPos, pamCursor);
            return await consulta.ToListAsync();
        }

        public async Task<int> GetEmpleadosOficioCountAsync(string oficio)
        {
            return await this.context.Empleados.Where(z => z.Oficio == oficio).CountAsync();
        }

        public async Task<ModelEmpleadosOficio> GetGrupoEmpleadosOficioOutAsync(
            string oficio,
            int posicion
        )
        {
            string sql = "BEGIN SP_GRUPO_EMPLEADOS_OFICIO(:p_posicion, :p_oficio, :p_registros, :p_cursor); END;";
            
            OracleParameter pamPos = new OracleParameter("p_posicion", OracleDbType.Int32);
            pamPos.Value = posicion;
            
            OracleParameter pamOfi = new OracleParameter("p_oficio", OracleDbType.Varchar2);
            pamOfi.Value = oficio;
            
            OracleParameter pamReg = new OracleParameter("p_registros", OracleDbType.Int32);
            pamReg.Direction = ParameterDirection.Output;
            
            OracleParameter pamCursor = new OracleParameter("p_cursor", OracleDbType.RefCursor);
            pamCursor.Direction = ParameterDirection.Output;

            var consulta = this.context.Empleados.FromSqlRaw(sql, pamPos, pamOfi, pamReg, pamCursor);
            List<Empleado> empleados = await consulta.ToListAsync();
            
            int registros = Convert.ToInt32(pamReg.Value.ToString());
            return new ModelEmpleadosOficio { Empleados = empleados, NumeroRegistros = registros };
        }

        public async Task<List<Departamento>> GetDepartamentosAsync()
        {
            return await this.context.Departamentos.ToListAsync();
        }

        public async Task<Departamento> FindDepartamentoAsync(int id)
        {
            return await this
                .context.Departamentos.Where(z => z.IdDepartamento == id)
                .FirstOrDefaultAsync();
        }

        public async Task<List<Empleado>> GetEmpleadosDeptAsync(int iddept)
        {
            return await this
                .context.Empleados.Where(z => z.IdDepartamento == iddept)
                .OrderBy(e => e.IdEmpleado)
                .ToListAsync();
        }

        public async Task<int> GetNumeroEmpleadosDeptAsync(int iddept)
        {
            return await this.context.Empleados.Where(z => z.IdDepartamento == iddept).CountAsync();
        }

        public async Task<(
            Empleado empleado,
            int totalRegistros
        )> GetEmpleadoDeptPosicionConTotalAsync(int iddept, int posicion)
        {
            string sql = "BEGIN SP_EMPLEADO_DEPT_POSICION(:p_iddept, :p_posicion, :p_registros, :p_cursor); END;";
            
            OracleParameter pamDept = new OracleParameter("p_iddept", OracleDbType.Int32);
            pamDept.Value = iddept;
            
            OracleParameter pamPos = new OracleParameter("p_posicion", OracleDbType.Int32);
            pamPos.Value = posicion;
            
            OracleParameter pamReg = new OracleParameter("p_registros", OracleDbType.Int32);
            pamReg.Direction = ParameterDirection.Output;
            
            OracleParameter pamCursor = new OracleParameter("p_cursor", OracleDbType.RefCursor);
            pamCursor.Direction = ParameterDirection.Output;

            var consulta = this.context.Empleados.FromSqlRaw(sql, pamDept, pamPos, pamReg, pamCursor);
            var empleados = await consulta.ToListAsync();
            Empleado empleado = empleados.FirstOrDefault();

            int totalRegistros = Convert.ToInt32(pamReg.Value.ToString());

            return (empleado, totalRegistros);
        }

        public async Task<ModelEmpleadosDept> GetEmpleadosDeptPaginadosAsync(int iddept, int posicion)
        {
            string sql = "BEGIN SP_EMPLEADOS_DEPT_PAGINACION(:p_iddept, :p_posicion, :p_registros, :p_cursor); END;";
    
            OracleParameter pamDept = new OracleParameter("p_iddept", OracleDbType.Int32);
            pamDept.Value = iddept;
            
            OracleParameter pamPos = new OracleParameter("p_posicion", OracleDbType.Int32);
            pamPos.Value = posicion;
            
            OracleParameter pamReg = new OracleParameter("p_registros", OracleDbType.Int32);
            pamReg.Direction = ParameterDirection.Output;
            
            OracleParameter pamCursor = new OracleParameter("p_cursor", OracleDbType.RefCursor);
            pamCursor.Direction = ParameterDirection.Output;

            var consulta = this.context.Empleados.FromSqlRaw(sql, pamDept, pamPos, pamReg, pamCursor);
            List<Empleado> empleados = await consulta.ToListAsync();
    
            int registros = Convert.ToInt32(pamReg.Value.ToString());
    
            return new ModelEmpleadosDept 
            { 
                Empleados = empleados, 
                NumeroRegistros = registros 
            };
        }

        public async Task<List<Empleado>> GetEmpleadosSeleccionadosAsync(List<int> idsEmpleados)
        {
            var consulta = from emp in this.context.Empleados
                           where idsEmpleados.Contains(emp.IdEmpleado)
                           select emp;
            return await consulta.ToListAsync();
        }
    }
}
