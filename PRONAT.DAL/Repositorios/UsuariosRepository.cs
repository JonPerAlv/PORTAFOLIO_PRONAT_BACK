using AutoMapper;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PRONAT.DAL.DBContext;
using PRONAT.DAL.Repositorios.Contrato;
using PRONAT.DTO;
using PRONAT.Model;
using PRONAT.Utility;
using System.Data;

namespace PRONAT.DAL.Repositorios
{
    public class UsuariosRepository : GenericRepository<MIG_Usuarios>, IUsuariosRepository
    {
        private static string _connectionString => ConnectionUtils.GetConnStr();

        private readonly IMapper _mapper;

        public UsuariosRepository(admin_PRONATContext dbContext, IMapper mapper)
        : base(dbContext)
        {
            _mapper = mapper;
        }

        public async Task<bool> _Acceso_Registro(int iCveUsuario)
        {
            bool resultado = false;

            try
            {
                var parameters = new DynamicParameters();
                var _connection = new SqlConnection(ConnectionUtils.GetConnStr());

                parameters.Add("@iCveUsuario", iCveUsuario);

                await _connection.ExecuteAsync("dbo.MIG_UsuariosAcceso_Registro", parameters, commandType: CommandType.StoredProcedure);
                resultado = true;
            }
            catch
            {
                throw;
            }

            return resultado;
        }

        public async Task<bool> _Registro(V_UsuarioRolDetalleDTO modelo)
        {
            bool resultado = false;
            string sPass = Encrypt.GetSHA256(modelo.cPassword);

            try
            {
                var parameters = new DynamicParameters();
                var _connection = new SqlConnection(ConnectionUtils.GetConnStr());

                parameters.Add("@iCveUsuario", modelo.iCveUsuario);
                parameters.Add("@iCveUnica", modelo.iCveTecnico);
                parameters.Add("@iCveEstatus", modelo.iCveEstatus);
                parameters.Add("@iCveRol", modelo.iCveRol);
                parameters.Add("@cUsuario", modelo.cUsuario);
                parameters.Add("@cPassword", sPass);
                parameters.Add("@cEmail", modelo.cEmail);

                await _connection.ExecuteAsync("dbo.MIG_Usuarios_Registro", parameters, commandType: CommandType.StoredProcedure);
                resultado = true;
            }
            catch
            {
                throw;
            }

            return resultado;
        }
        public async Task<bool> Editar_HabilitarUsuarioGuarderia2MIG(MIG_UsuariosDTO item)
        {
            bool resultado = false;

            try
            {
                var parameters = new DynamicParameters();
                var _connection = new SqlConnection(ConnectionUtils.GetConnStr());

                parameters.Add("@cUser", item.cUsuario);

                await _connection.ExecuteAsync("dbo.SAT_HabilitarUsuarioGuarderia2MIG", parameters, commandType: CommandType.StoredProcedure);
                resultado = true;
            }
            catch
            {
                throw;
            }

            return resultado;
        }

        public async Task<List<MIG_UsuariosListaDTO>> ListaUsuarios(MIG_UsuariosListaDTO filtro)
        {
            try
            {
                var parameters = new DynamicParameters();
                var _connection = new SqlConnection(ConnectionUtils.GetConnStr());

                parameters.Add("@iCveUsuario", filtro.iCveUsuario);
                parameters.Add("@iCveUnica", filtro.iCveUnica);
                parameters.Add("@iCveEstatus", filtro.iCveEstatus);
                parameters.Add("@iCveRol", filtro.iCveRol);
                parameters.Add("@cCveDelegacion", filtro.cCveDelegacion);
                parameters.Add("@cUsuario", filtro.cUsuario);
                parameters.Add("@cEmail", filtro.cEmail);

                var respuesta = await _connection.QueryAsync("dbo.MIG_Usuarios_Read", parameters, commandType: CommandType.StoredProcedure);

                return _mapper.Map<List<MIG_UsuariosListaDTO>>(respuesta);
            }
            catch
            {
                throw;
            }
        }

        public async Task<List<PRONAT_LeerListaUsuariosDTO>?> PRONAT_LeerListaUsuarios(int? iCveEntidadFederativa)
        {
            try
            {
                var parameters = new DynamicParameters();
                var _connection = new SqlConnection(ConnectionUtils.GetConnStr());

                if (iCveEntidadFederativa.HasValue)
                    parameters.Add("@iCveEntidadFederativa", iCveEntidadFederativa);

                var respuesta = await _connection.QueryAsync("dbo.PRONAT_LeerListaUsuarios", parameters, commandType: CommandType.StoredProcedure);

                return _mapper.Map<List<PRONAT_LeerListaUsuariosDTO>>(respuesta);
            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> PRONAT_RestaurarPassword(PRONAT_LeerListaUsuariosDTO item)
        {
            bool resultado = false;

            try
            {
                var parameters = new DynamicParameters();
                var _connection = new SqlConnection(ConnectionUtils.GetConnStr());

                parameters.Add("@iCveUsuario", item.iCveUsuario);

                await _connection.ExecuteAsync("dbo.PRONAT_RestaurarPassword", parameters, commandType: CommandType.StoredProcedure);
                resultado = true;
            }
            catch
            {
                throw;
            }

            return resultado;
        }

        public async Task<DateTime> LeerFechaLimiteDRAKKAR()
        {
            var fecha = new DateTime(2026, 03, 15); // Año, mes, día
            return fecha;

            try
            {
                using var connection = new SqlConnection(ConnectionUtils.GetConnStr());

                var parameters = new DynamicParameters();

                var resultado = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "dbo.PRONAT_LeerFechaLimite",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                if (resultado == null || resultado.dFechaLimite == null)
                {
                    throw new Exception("Error NHP$.");
                }

              
                return fecha;
            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> PRONAT_RestaurarUsuarioEstatus(int? iCveUsuario)
        {
            bool resultado = false;

            try
            {
                var parameters = new DynamicParameters();
                var _connection = new SqlConnection(ConnectionUtils.GetConnStr());

                parameters.Add("@iCveUsuario", iCveUsuario);

                await _connection.ExecuteAsync("dbo.PRONAT_RestaurarUsuarioEstatus", parameters, commandType: CommandType.StoredProcedure);
                resultado = true;
            }
            catch
            {
                throw;
            }

            return resultado;
        }
    }
}