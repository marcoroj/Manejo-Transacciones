using Dapper;
using ManejoPresupuesto.Models;
using Microsoft.Data.SqlClient;
using System.Data.Common;

namespace ManejoPresupuesto.Servicios
{

    public interface IRepositorioCuentas
    {
        Task Actualizar(Cuenta cuenta);
        Task Borrar(int id);
        Task Crear(Cuenta cuenta);
        Task<Cuenta> ObtenerCuentaPorId(int id, int usuarioId);
        Task<IEnumerable<Cuenta>> ObtenerCuentas(int usuarioId);
    }
    public class RepositorioCuentas:IRepositorioCuentas
    {
        private readonly string connectionString;
        public RepositorioCuentas(IConfiguration configuration)
        {

            connectionString = configuration.GetConnectionString("DefaultConnection");

        }

        public async Task<IEnumerable<Cuenta>> ObtenerCuentas(int usuarioId)
        {
            using var conn=new SqlConnection(connectionString);
            return await conn.QueryAsync<Cuenta>(@"
            SELECT c.Id,c.Nombre,c.Balance,c.Descripcion,tc.Nombre AS TipoCuenta
            FROM Cuentas c INNER JOIN TiposCuentas tc
            ON c.TipoCuentaId=tc.Id
            WHERE UsuarioId=@UsuarioId
            ORDER BY Orden", new {usuarioId});

        }



        public async Task Crear(Cuenta cuenta)
        {
            using var conn = new SqlConnection(connectionString);
            var id = await conn.QuerySingleAsync<int>(@"
            INSERT INTO  Cuentas (Nombre,TipoCuentaId,Descripcion,Balance)
            VALUES(@Nombre,@TipoCuentaId,@Descripcion,@Balance);
            SELECT SCOPE_IDENTITY();",cuenta);

            var cuentaId = id;

        }

        public async Task Actualizar(Cuenta cuenta)
        {
            using var conn=new SqlConnection(connectionString);
            await conn.ExecuteAsync(@"
                UPDATE Cuentas
                SET Nombre=@Nombre,Balance=@Balance,Descripcion=@Descripcion,
                TipoCuentaId=@TipoCuentaId
                WHERE Id=@Id ",cuenta);
        }

        public async Task Borrar(int id)
        {
            using var conn = new SqlConnection(connectionString);
            await conn.ExecuteAsync("DELETE Cuentas WHERE Id=@Id", new { id });
        }

        public async Task<Cuenta> ObtenerCuentaPorId(int id,int usuarioId)
        {
            using var connection=new SqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Cuenta>(@"
            SELECT c.Id,c.Nombre,c.Balance,c.Descripcion,c.TipoCuentaId
            FROM Cuentas c INNER JOIN TiposCuentas tc
            ON c.TipoCuentaId=tc.Id
            WHERE c.Id=@Id AND tc.UsuarioId=@UsuarioId;
            ;", new {id,usuarioId});

        }

    }
}
