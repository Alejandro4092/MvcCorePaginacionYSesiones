using System.Data;
using MySql.Data.MySqlClient;
using Microsoft.EntityFrameworkCore;
using MvcCorePaginacionYSesiones.Data;
using MvcCorePaginacionYSesiones.Models;

#region VIEWS Y STORED PROCEDURES MYSQL

/*
-- VISTA DE DEPARTAMENTOS CON POSICIÓN
CREATE VIEW V_DEPARTAMENTOS_INDIVIDUAL AS
SELECT 
    CAST(ROW_NUMBER() OVER (ORDER BY DEPT_NO) AS SIGNED) AS POSICION,
    DEPT_NO, DNOMBRE, LOC 
FROM DEPT;

-- PROCEDURE GRUPO DEPARTAMENTOS
DELIMITER //
CREATE PROCEDURE SP_GRUPO_DEPARTAMENTOS(IN p_posicion INT)
BEGIN
    SELECT DEPT_NO, DNOMBRE, LOC 
    FROM V_DEPARTAMENTOS_INDIVIDUAL
    WHERE POSICION >= p_posicion AND POSICION < (p_posicion + 2);
END //
DELIMITER ;

-- CALL SP_GRUPO_DEPARTAMENTOS(1);

-- VISTA DE EMPLEADOS CON POSICIÓN
CREATE VIEW V_GRUPO_EMPLEADOS AS
SELECT 
    CAST(ROW_NUMBER() OVER (ORDER BY APELLIDO) AS SIGNED) AS POSICION,
    EMP_NO, APELLIDO, OFICIO, SALARIO, DEPT_NO
FROM EMP;

-- PROCEDURE GRUPO EMPLEADOS
DELIMITER //
CREATE PROCEDURE SP_GRUPO_EMPLEADOS(IN p_posicion INT)
BEGIN
    SELECT EMP_NO, APELLIDO, OFICIO, SALARIO, DEPT_NO
    FROM V_GRUPO_EMPLEADOS
    WHERE POSICION >= p_posicion AND POSICION < (p_posicion + 3);
END //
DELIMITER ;

-- PROCEDURE GRUPO EMPLEADOS POR OFICIO CON OUT
DELIMITER //
CREATE PROCEDURE SP_GRUPO_EMPLEADOS_OFICIO(
    IN p_posicion INT, 
    IN p_oficio VARCHAR(50),
    OUT p_registros INT
)
BEGIN
    -- Contar registros
    SELECT COUNT(EMP_NO) INTO p_registros
    FROM EMP
    WHERE OFICIO = p_oficio;
    
    -- Seleccionar empleados paginados
    SELECT EMP_NO, APELLIDO, OFICIO, SALARIO, DEPT_NO
    FROM (
        SELECT 
            CAST(ROW_NUMBER() OVER (ORDER BY APELLIDO) AS SIGNED) AS POSICION,
            EMP_NO, APELLIDO, OFICIO, SALARIO, DEPT_NO
        FROM EMP
        WHERE OFICIO = p_oficio
    ) AS QUERY
    WHERE QUERY.POSICION >= p_posicion 
      AND QUERY.POSICION < (p_posicion + 3);
END //
DELIMITER ;

-- PROCEDURE EMPLEADO POR DEPARTAMENTO Y POSICIÓN
DELIMITER //
CREATE PROCEDURE SP_EMPLEADO_DEPT_POSICION(
    IN p_iddept INT,
    IN p_posicion INT,
    OUT p_registros INT
)
BEGIN
    -- Contar total de empleados
    SELECT COUNT(*) INTO p_registros
    FROM EMP
    WHERE DEPT_NO = p_iddept;
    
    -- Seleccionar empleado en posición específica
    SELECT EMP_NO, APELLIDO, OFICIO, SALARIO, DEPT_NO
    FROM (
        SELECT
            CAST(ROW_NUMBER() OVER (ORDER BY EMP_NO) AS SIGNED) AS POSICION,
            EMP_NO, APELLIDO, OFICIO, SALARIO, DEPT_NO
        FROM EMP
        WHERE DEPT_NO = p_iddept
    ) AS QUERY
    WHERE QUERY.POSICION = p_posicion;
END //
DELIMITER ;

-- PROCEDURE PAGINACIÓN EMPLEADOS POR DEPARTAMENTO
DELIMITER //
CREATE PROCEDURE SP_EMPLEADOS_DEPT_PAGINACION(
    IN p_iddept INT,
    IN p_posicion INT,
    OUT p_registros INT
)
BEGIN
    -- Contar total de empleados en el departamento
    SELECT COUNT(*) INTO p_registros
    FROM EMP
    WHERE DEPT_NO = p_iddept;
    
    -- Obtener grupo de empleados paginados (3 por página)
    SELECT EMP_NO, APELLIDO, OFICIO, SALARIO, DEPT_NO
    FROM (
        SELECT 
            CAST(ROW_NUMBER() OVER (ORDER BY APELLIDO) AS SIGNED) AS POSICION,
            EMP_NO, APELLIDO, OFICIO, SALARIO, DEPT_NO
        FROM EMP
        WHERE DEPT_NO = p_iddept
    ) AS QUERY
    WHERE QUERY.POSICION >= p_posicion 
      AND QUERY.POSICION < (p_posicion + 3);
END //
DELIMITER ;
*/
#endregion

namespace MvcCorePaginacionRegistros.Repositories
{
    public class RepositoryHospitalMySQL
    {
        private HospitalContext context;

        public RepositoryHospitalMySQL(HospitalContext context)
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
            string sql = "CALL SP_GRUPO_DEPARTAMENTOS(@p_posicion)";
            MySqlParameter pamPosicion = new MySqlParameter("@p_posicion", posicion);
            var consulta = this.context.Departamentos.FromSqlRaw(sql, pamPosicion);
            return await consulta.ToListAsync();
        }

        public async Task<int> GetEmpleadosCountAsync()
        {
            return await this.context.Empleados.CountAsync();
        }

        public async Task<List<Empleado>> GetGrupoEmpleadosAsync(int posicion)
        {
            string sql = "CALL SP_GRUPO_EMPLEADOS(@p_posicion)";
            MySqlParameter pamPosicion = new MySqlParameter("@p_posicion", posicion);
            var consulta = this.context.Empleados.FromSqlRaw(sql, pamPosicion);
            return await consulta.ToListAsync();
        }

        public async Task<int> GetEmpleadosOficioCountAsync(string oficio)
        {
            return await this.context.Empleados.Where(z => z.Oficio == oficio).CountAsync();
        }

        public async Task<List<Empleado>> GetGrupoEmpleadosOficioAsync(string oficio, int posicion)
        {
            string sql = "CALL SP_GRUPO_EMPLEADOS_OFICIO(@p_posicion, @p_oficio, @p_registros)";
            MySqlParameter pamPos = new MySqlParameter("@p_posicion", posicion);
            MySqlParameter pamOfi = new MySqlParameter("@p_oficio", oficio);
            MySqlParameter pamReg = new MySqlParameter("@p_registros", MySqlDbType.Int32);
            pamReg.Direction = ParameterDirection.Output;
            
            var consulta = this.context.Empleados.FromSqlRaw(sql, pamPos, pamOfi, pamReg);
            return await consulta.ToListAsync();
        }

        public async Task<ModelEmpleadosOficio> GetGrupoEmpleadosOficioOutAsync(
            string oficio,
            int posicion
        )
        {
            string sql = "CALL SP_GRUPO_EMPLEADOS_OFICIO(@p_posicion, @p_oficio, @p_registros)";
            
            MySqlParameter pamPos = new MySqlParameter("@p_posicion", posicion);
            MySqlParameter pamOfi = new MySqlParameter("@p_oficio", oficio);
            MySqlParameter pamReg = new MySqlParameter("@p_registros", MySqlDbType.Int32);
            pamReg.Direction = ParameterDirection.Output;

            var consulta = this.context.Empleados.FromSqlRaw(sql, pamPos, pamOfi, pamReg);
            List<Empleado> empleados = await consulta.ToListAsync();
            
            int registros = (int)pamReg.Value;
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
            string sql = "CALL SP_EMPLEADO_DEPT_POSICION(@p_iddept, @p_posicion, @p_registros)";
            
            MySqlParameter pamDept = new MySqlParameter("@p_iddept", iddept);
            MySqlParameter pamPos = new MySqlParameter("@p_posicion", posicion);
            MySqlParameter pamReg = new MySqlParameter("@p_registros", MySqlDbType.Int32);
            pamReg.Direction = ParameterDirection.Output;

            var consulta = this.context.Empleados.FromSqlRaw(sql, pamDept, pamPos, pamReg);
            var empleados = await consulta.ToListAsync();
            Empleado empleado = empleados.FirstOrDefault();

            int totalRegistros = (int)pamReg.Value;

            return (empleado, totalRegistros);
        }

        public async Task<ModelEmpleadosDept> GetEmpleadosDeptPaginadosAsync(int iddept, int posicion)
        {
            string sql = "CALL SP_EMPLEADOS_DEPT_PAGINACION(@p_iddept, @p_posicion, @p_registros)";
    
            MySqlParameter pamDept = new MySqlParameter("@p_iddept", iddept);
            MySqlParameter pamPos = new MySqlParameter("@p_posicion", posicion);
            MySqlParameter pamReg = new MySqlParameter("@p_registros", MySqlDbType.Int32);
            pamReg.Direction = ParameterDirection.Output;

            var consulta = this.context.Empleados.FromSqlRaw(sql, pamDept, pamPos, pamReg);
            List<Empleado> empleados = await consulta.ToListAsync();
    
            int registros = (int)pamReg.Value;
    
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