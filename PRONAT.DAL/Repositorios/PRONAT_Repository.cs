using AutoMapper;
using Dapper;
using Microsoft.Data.SqlClient;
using PRONAT.DAL.DBContext;
using PRONAT.DAL.Repositorios.Contrato;
using PRONAT.DTO;
using PRONAT.DTO.Instrumentos;
using PRONAT.Utility;
using System.Data;

namespace PRONAT.DAL.Repositorios
{
    public class PRONAT_Repository : IPRONAT_Repository
    {
        private static string _connectionString => ConnectionUtils.GetConnStr();

        private readonly IMapper _mapper;


        public PRONAT_Repository(admin_PRONATContext dbContext, IMapper mapper)

        {
            _mapper = mapper;
        }

        public async Task<DatosGenerales> DatosGeneralesInstrumento(int iCveTecnico, int iCveProductor, int iCveEca, int iCvePredio)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCveTecnico", iCveTecnico);
                    parameters.Add("@iCveProductor", iCveProductor);
                    parameters.Add("@iCveEca", iCveEca);
                    parameters.Add("@iCvePredio", iCvePredio);

                    // Obtener todos los resultados sin filtrar
                    var respuesta = await connection.QueryAsync("[dbo].[PRONAT_LeerDatosGeneralesInstrumento]",
                                                             parameters,
                                                             commandType: CommandType.StoredProcedure);

                    // Mapear a DTO
                    var resultados = _mapper.Map<DatosGenerales>(respuesta.FirstOrDefault());

                    return resultados;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al leer productores por técnico");
                throw;
            }
        }

        public async Task<List<V_DatosECADTO>?> Leer_Lista_PRONAT_ECAS()
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Obtener todos los resultados sin filtrar
                    var resultados = await connection.QueryAsync<V_DatosECADTO>(
      "dbo.PRONAT_Leer_Lista_PRONAT_ECAS",
      parameters,
      commandType: CommandType.StoredProcedure);

                    return resultados.ToList(); // O .ToList() si devuelve múltiples registros
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al leer productores por técnico");
                throw;
            }
        }

        public async Task<List<V_DatosECADTO>?> Leer_Lista_PRONAT_ECAS_Disponibles(V_DatosTecnicoDTO item)
        {

            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCveTecnico", item.iCveTecnico);

                    // Obtener todos los resultados sin filtrar
                    var respuesta = await connection.QueryAsync("dbo.Leer_Lista_PRONAT_ECAS_Disponibles",
                                                             parameters,
                                                             commandType: CommandType.StoredProcedure);

                    // Mapear a DTO
                    var resultados = _mapper.Map<List<V_DatosECADTO>>(respuesta);

                    return resultados;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al leer productores por técnico");
                throw;
            }



        }

        public async Task<List<V_DatosECADTO>?> Leer_Lista_PRONAT_ECASxPRODUCTOR(int iCveProductor)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCveProductor", iCveProductor);

                    // Obtener todos los resultados sin filtrar
                    var resultados = await connection.QueryAsync<V_DatosECADTO>(
                      "dbo.Leer_Lista_PRONAT_ECASxPRODUCTOR",
                      parameters,
                      commandType: CommandType.StoredProcedure);

                    return resultados.ToList(); // O .ToList() si devuelve múltiples registros
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al leer productores por técnico");
                throw;
            }
        }

        public async Task<List<V_DatosECADTO>?> Leer_Lista_PRONAT_ECASxTECNICO(int? iCveTecnico)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    
                    if(iCveTecnico!=null)
                    parameters.Add("@iCveTecnico", iCveTecnico);

                    // Obtener todos los resultados sin filtrar
                    var resultados = await connection.QueryAsync<V_DatosECADTO>(
      "dbo.Leer_Lista_PRONAT_ECASxTECNICO",
      parameters,
      commandType: CommandType.StoredProcedure);

                    return resultados.ToList(); // O .ToList() si devuelve múltiples registros
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al leer productores por técnico");
                throw;
            }
        }

        public async Task<List<V_DatosECADTO>?> Leer_Lista_PRONAT_ECASxCVESADER(string cCveECA_SADER)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@cCveECA_SADER", cCveECA_SADER);

                    var resultados = await connection.QueryAsync<V_DatosECADTO>(
                        "dbo.Leer_Lista_PRONAT_ECASxCVESADER",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    return resultados.ToList();
                }
            }
            catch (Exception ex)
            {
                // _logger.LogError(ex, "Error al leer ECA por clave SADER");
                throw;
            }
        }

        public async Task<bool> PRONAT_Actualizar_EstatusTecnico(V_DatosTecnicoDTO item)
        {
            bool resultado = false;

            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    var _connection = new SqlConnection(ConnectionUtils.GetConnStr());

                    // Parámetros obligatorios
                    parameters.Add("@cCURP", item.cCURP);
                    parameters.Add("@iCveEstatusOperacion", item.iCveEstatusOperacion);
                    parameters.Add("@iCveUsuarioUltimaActualizacion", item.iCveUsuarioUltimaActualizacion);


                    await connection.ExecuteAsync("dbo.PRONAT_Actualizar_EstatusTecnico", parameters, commandType: CommandType.StoredProcedure);
                    return true;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al actualizar técnico");
                throw;
            }

            return resultado;
        }

        public async Task<bool> PRONAT_ADD_Masivo_Tecnico(V_DatosTecnicoDTO item)
        {
            bool resultado = false;

            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    var _connection = new SqlConnection(ConnectionUtils.GetConnStr());

                    // Parámetros obligatorios
                    parameters.Add("@iCveUsuarioUltimaActualizacion", item.iCveUsuarioUltimaActualizacion);
                    parameters.Add("@iCveUsuarioRegistro", item.iCveUsuarioRegistro);

                    parameters.Add("@cREGION_SADER", item.cREGION_SADER);
                    parameters.Add("@iCveEntidadFederativa", item.iCveEntidadFederativa);
                    if (item.iCveMunicipio.HasValue)
                        parameters.Add("@iCveMunicipio", item.iCveMunicipio);
                    if (item.iCveCultivoSistema.HasValue)
                        parameters.Add("@iCveCultivoSistema", item.iCveCultivoSistema);
                    if (item.iCveTecnicoCargo.HasValue)
                        parameters.Add("@iCveTecnicoCargo", item.iCveTecnicoCargo);
                    if (item.iCvePerfilAcademico.HasValue)
                        parameters.Add("@iCvePerfilAcademico", item.iCvePerfilAcademico);

                    // Campos de texto
                    if (!string.IsNullOrEmpty(item.cPrimerApellido))
                        parameters.Add("@cPrimerApellido", item.cPrimerApellido);
                    if (!string.IsNullOrEmpty(item.cSegundoApellido))
                        parameters.Add("@cSegundoApellido", item.cSegundoApellido);
                    parameters.Add("@cNombre", item.cNombre);
                    parameters.Add("@cCURP", item.cCURP);
                    if (!string.IsNullOrEmpty(item.cTelefono))
                        parameters.Add("@cTelefono", item.cTelefono);
                    parameters.Add("@cEmail", item.cEmail);

                    // Fechas
                    if (item.dFechaIngreso.HasValue)
                        parameters.Add("@dFechaIngreso", item.dFechaIngreso);
                    parameters.Add("@iCveEstatusOperacion", item.iCveEstatusOperacion);

                    if (item.iCveLenguaIndigena.HasValue)
                        parameters.Add("@iCveLenguaIndigena", item.iCveLenguaIndigena);

                    if (item.iCveGrupoIndigena.HasValue)
                        parameters.Add("@iCveGrupoIndigena", item.iCveGrupoIndigena);

                    var tecnicoResult = await connection.QueryFirstOrDefaultAsync<dynamic>(
          "dbo.PRONAT_ADD_Masivo_Tecnico",
          parameters,
          commandType: CommandType.StoredProcedure
      );

                    if (tecnicoResult == null)
                    {
                        throw new Exception("No se pudo registrar el técnico.");
                    }

                    // Suponiendo que el procedimiento regresa un campo llamado 'iCveTecnico'
                    int iCveTecnico = tecnicoResult.iCveTecnico;
                    string sPass2 = Encrypt.GetSHA256(item.cCURP);

                    var parameters2 = new DynamicParameters();
                    parameters2.Add("@iCveTecnico", iCveTecnico);
                    parameters2.Add("@sPass2", sPass2);

                    await connection.ExecuteAsync(
                        "dbo.PRONAT_EcriptFirstPass",
                        parameters2,
                        commandType: CommandType.StoredProcedure
                    );

                    return true;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al actualizar técnico");
                throw;
            }

            return resultado;
        }

        public async Task<bool> PRONAT_ADD_V_DatosProductor(V_DatosProductorDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCveUsuarioRegistro", item.iCveUsuarioUltimaActualizacion);
                    parameters.Add("@cNombre", item.cNombre);
                    parameters.Add("@iCveEstatusOperacion", item.iCveEstatusOperacion ?? 5); // Default: 5 (Activo)

                    // Parámetros opcionales
                    if (item.iCveEntidadFederativa.HasValue)
                        parameters.Add("@iCveEntidadFederativa", item.iCveEntidadFederativa);
                    if (item.iCveMunicipio.HasValue)
                        parameters.Add("@iCveMunicipio", item.iCveMunicipio);



                    // Parámetros opcionales
                    if (item.iCveEntidadFederativa_Part.HasValue)
                        parameters.Add("@iCveEntidadFederativa_Part", item.iCveEntidadFederativa_Part);
                    if (item.iCveMunicipio_Part.HasValue)
                        parameters.Add("@iCveMunicipio_Part", item.iCveMunicipio_Part);




                    if (!string.IsNullOrEmpty(item.cPrimerApellido))
                        parameters.Add("@cPrimerApellido", item.cPrimerApellido);
                    if (!string.IsNullOrEmpty(item.cSegundoApellido))
                        parameters.Add("@cSegundoApellido", item.cSegundoApellido);
                    if (!string.IsNullOrEmpty(item.cSexo))
                        parameters.Add("@cSexo", item.cSexo);
                    if (!string.IsNullOrEmpty(item.cCURP))
                        parameters.Add("@cCURP", item.cCURP);
                    if (!string.IsNullOrEmpty(item.cLocalidad_Comunidad))
                        parameters.Add("@cLocalidad_Comunidad", item.cLocalidad_Comunidad);

                    if (item.iCveEntidadFederativa.HasValue)
                        parameters.Add("@iCveEntidadFederativa", item.iCveEntidadFederativa);

                    if (item.iCveLenguaIndigena.HasValue)
                        parameters.Add("@iCveLenguaIndigena", item.iCveLenguaIndigena);

                    if (item.iCveGrupoIndigena.HasValue)
                        parameters.Add("@iCveGrupoIndigena", item.iCveGrupoIndigena);

                    if (item.iCveRegimenAgrario.HasValue)
                        parameters.Add("@iCveRegimenAgrario", item.iCveRegimenAgrario);


                    if (!string.IsNullOrEmpty(item.cRFC))
                        parameters.Add("@cRFC", item.cRFC);

                    if (item.bCreditoCosechandoS.HasValue)
                        parameters.Add("@bCreditoCosechandoS", item.bCreditoCosechandoS.Value);

                    if (item.bProductorInovador.HasValue)
                        parameters.Add("@bProductorInovador", item.bProductorInovador.Value);

                    if (item.dFechaBaja.HasValue)
                        parameters.Add("@dFechaBaja", item.dFechaBaja.Value);

                    if (item.dFechaInicio.HasValue)
                        parameters.Add("@dFechaInicio", item.dFechaInicio.Value);

                    parameters.Add("@iCveCategoriaCultivo", item.iCveCategoriaCultivo);
                    parameters.Add("@iCveCultivoSistema", item.iCveCultivoSistema);

                    


                    // Output parameter for the new ID
                    parameters.Add("@iCveProductor", dbType: DbType.Int32, direction: ParameterDirection.Output);

                    await connection.ExecuteAsync(
                        "dbo.PRONAT_ADD_V_DatosProductor",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    // Get the new ID
                    item.iCveProductor = parameters.Get<int>("@iCveProductor");

                    return item.iCveProductor > 0;
                }
            }
            catch (Exception ex)
            {
                // Log error
                throw;
            }
        }

        public async Task<bool> PRONAT_ADD_V_DatosTecnico(V_DatosTecnicoDTO item)
        {
            bool resultado = false;

            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    var _connection = new SqlConnection(ConnectionUtils.GetConnStr());

                    // Parámetros obligatorios
                    parameters.Add("@iCveUsuarioUltimaActualizacion", item.iCveUsuarioUltimaActualizacion);
                    parameters.Add("@iCveUsuarioRegistro", item.iCveUsuarioRegistro);

                    parameters.Add("@cREGION_SADER", item.cREGION_SADER);
                    parameters.Add("@iCveEntidadFederativa", item.iCveEntidadFederativa);
                    parameters.Add("@iCveMunicipio", item.iCveMunicipio);
                    parameters.Add("@iCveCultivoSistema", item.iCveCultivoSistema);
                    parameters.Add("@iCveTecnicoCargo", item.iCveTecnicoCargo);
                    parameters.Add("@iCvePerfilAcademico", item.iCvePerfilAcademico);

                    // Campos de texto
                    parameters.Add("@cPrimerApellido", item.cPrimerApellido);
                    if (!string.IsNullOrEmpty(item.cSegundoApellido))
                        parameters.Add("@cSegundoApellido", item.cSegundoApellido);
                    parameters.Add("@cNombre", item.cNombre);
                    parameters.Add("@cCURP", item.cCURP);
                    parameters.Add("@cTelefono", item.cTelefono);
                    parameters.Add("@cEmail", item.cEmail);

                    if (!string.IsNullOrEmpty(item.cLocalidad))
                        parameters.Add("@cLocalidad", item.cLocalidad);

                    // Fechas
                    parameters.Add("@dFechaIngreso", item.dFechaIngreso);
                    parameters.Add("@iCveEstatusOperacion", item.iCveEstatusOperacion);

                    if (item.iCveLenguaIndigena.HasValue)
                        parameters.Add("@iCveLenguaIndigena", item.iCveLenguaIndigena);

                    if (item.iCveGrupoIndigena.HasValue)
                        parameters.Add("@iCveGrupoIndigena", item.iCveGrupoIndigena);

                    var tecnicoResult = await connection.QueryFirstOrDefaultAsync<dynamic>(
          "dbo.PRONAT_ADD_V_DatosTecnico",
          parameters,
          commandType: CommandType.StoredProcedure
      );

                    if (tecnicoResult == null)
                    {
                        throw new Exception("No se pudo registrar el técnico.");
                    }

                    // Suponiendo que el procedimiento regresa un campo llamado 'iCveTecnico'
                    int iCveTecnico = tecnicoResult.iCveTecnico;
                    string sPass2 = Encrypt.GetSHA256(item.cCURP);

                    var parameters2 = new DynamicParameters();
                    parameters2.Add("@iCveTecnico", iCveTecnico);
                    parameters2.Add("@sPass2", sPass2);

                    await connection.ExecuteAsync(
                        "dbo.PRONAT_EcriptFirstPass",
                        parameters2,
                        commandType: CommandType.StoredProcedure
                    );

                    return true;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al actualizar técnico");
                throw;
            }

            return resultado;
        }

        public async Task<bool> PRONAT_AgregarRelacionECA(PRONAT_Tecnico_ECADTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCveECA", item.iCveECA);
                    parameters.Add("@iCveTecnico", item.iCveTecnico);
                    parameters.Add("@iCveUsuarioRegistro", item.iCveUsuarioUltimaActualizacion);

                    await connection.ExecuteAsync(
                        "dbo.PRONAT_AgregarRelacionECA",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    return true;
                }
            }
            catch (Exception ex)
            {
                // Log error
                throw;
            }
        }

        public async Task<bool> PRONAT_AgregarRelacionECA_Productor(PRONAT_ECA_PRODUCTORDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCveECA", item.iCveECA);
                    parameters.Add("@iCveProductor", item.iCveProductor);
                    parameters.Add("@iCveUsuarioRegistro", item.iCveUsuarioUltimaActualizacion);

                    if (item.dFechaInicioParticipacion.HasValue)
                        parameters.Add("@dFechaInicioParticipacion", item.dFechaInicioParticipacion);


                    if (item.dFechaBajaParticipacion.HasValue)
                        parameters.Add("@dFechaBajaParticipacion", item.dFechaBajaParticipacion);


                    await connection.ExecuteAsync(
                        "dbo.PRONAT_AgregarRelacionECA_Productor",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    return true;
                }
            }
            catch (Exception ex)
            {
                // Log error
                throw;
            }
        }

        public async Task<bool> PRONAT_AsignarProductorAECA(PRONAT_ECA_PRODUCTORDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@iCveECA", item.iCveECA);
                    parameters.Add("@iCveProductor", item.iCveProductor);
                    parameters.Add("@iCveUsuarioRegistro", item.iCveUsuarioRegistro ?? item.iCveUsuarioUltimaActualizacion);

                    await connection.ExecuteAsync(
                        "dbo.PRONAT_AsignarProductorAECA",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    return true;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<bool> PRONAT_AsignarProductorATecnico(PRONAT_Tecnico_ProductorDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCveProductor", item.iCveProductor);
                    parameters.Add("@iCveTecnico", item.iCveTecnico);
                    parameters.Add("@iCveUsuarioUltimaActualizacion", item.iCveUsuarioUltimaActualizacion);

                    await connection.ExecuteAsync(
                        "dbo.PRONAT_AsignarProductorATecnico",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    return true;
                }
            }
            catch (Exception ex)
            {
                // Log error
                throw;
            }
        }
        

        public async Task<bool> PRONAT_AsignarProductorInstrumento(PRONAT_LeerProductoresXTecnicoXAsignacionDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCveProductor", item.iCveProductor);
                    parameters.Add("@iCveCicloAsignacion", item.iCveCicloAsignacion);
                    parameters.Add("@iCveCategoriaCultivo", item.iCveCategoriaCultivo);
                    parameters.Add("@iCveCultivoSistema", item.iCveCultivoSistema);
                    parameters.Add("@iIdProductoSubTipo", item.iIdProductoSubTipo);
                    parameters.Add("@iCveUsuarioRegistro", item.iCveUsuarioRegistro);

                    await connection.ExecuteAsync(
                        "dbo.PRONAT_AsignarProductorInstrumento",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    return true;
                }
            }
            catch (Exception ex)
            {
                // Log error
                throw;
            }
        }

        public async Task<PRONAT_ConteoProdcutorEcasXTecnico> PRONAT_ConteoCultivosXTecnico(int iCveTecnico)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCveTecnico", iCveTecnico);

                    // Obtener todos los resultados sin filtrar
                    var respuesta = await connection.QueryAsync("[dbo].[PRONAT_ConteoCultivosXTecnico]",
                                                             parameters,
                                                             commandType: CommandType.StoredProcedure);

                    // Mapear a DTO
                    var resultados = _mapper.Map<PRONAT_ConteoProdcutorEcasXTecnico>(respuesta.FirstOrDefault());

                    return resultados;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al leer productores por técnico");
                throw;
            }
        }

        public async Task<PRONAT_ConteoDashInicioDTO?> PRONAT_ConteoDashInicio(PRONAT_TecnicoDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Asegúrate de que el parámetro tenga el nombre exacto que espera el SP
                    if (item.iCveTecnico.HasValue)
                        parameters.Add("@iCveTecnico", item.iCveTecnico);

                    if (item.iCveEntidadFederativa.HasValue)
                        parameters.Add("@iCveEntidadFederativa", item.iCveEntidadFederativa);

                    if (item.iCveUsuarioUltimaActualizacion.HasValue)
                        parameters.Add("@iCveUsuarioUltimaActualizacion", item.iCveUsuarioUltimaActualizacion);



                    // Pasa los parámetros al método QueryAsync
                    var respuesta = await connection.QueryAsync<PRONAT_ConteoDashInicioDTO>(
                        "dbo.PRONAT_ConteoDashInicio",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    var resultadoUnico = respuesta.FirstOrDefault(); // ⬅️ Tomar el único resultado

                    return resultadoUnico;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al leer productores por técnico");
                throw;
            }
        }

        public async Task<PRONAT_ConteoProdcutorEcasXTecnico> PRONAT_ConteoEcasXTecnico(int iCveTecnico)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCveTecnico", iCveTecnico);

                    // Obtener todos los resultados sin filtrar
                    var respuesta = await connection.QueryAsync("[dbo].[PRONAT_ConteoEcasXTecnico]",
                                                             parameters,
                                                             commandType: CommandType.StoredProcedure);

                    // Mapear a DTO
                    var resultados = _mapper.Map<PRONAT_ConteoProdcutorEcasXTecnico>(respuesta.FirstOrDefault());

                    return resultados;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al leer productores por técnico");
                throw;
            }
        }

        public async Task<List<PRONAT_TecnicosRegional_Entidad>> PRONAT_ConteoEntidadTecnicos(PRONAT_TecnicoDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCveUsuarioUltimaActualizacion", item.iCveUsuarioUltimaActualizacion);
                    // Obtener todos los resultados sin filtrar
                    var respuesta = await connection.QueryAsync("dbo.PRONAT_ConteoEntidadTecnicos",
                                                             parameters,
                                                             commandType: CommandType.StoredProcedure);

                    // Mapear a DTO
                    var resultados = _mapper.Map<List<PRONAT_TecnicosRegional_Entidad>>(respuesta);

                    return resultados;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al leer productores por técnico");
                throw;
            }
        }

        public async Task<PRONAT_VisorDireccionTecnicos> PRONAT_ConteoNacionalTecnicos()
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    //parameters.Add("@iCveTecnico", iCveTecnico);

                    // Obtener todos los resultados sin filtrar
                    var respuesta = await connection.QueryAsync("[dbo].[PRONAT_ConteoNacionalTecnicos]",
                                                             //parameters,
                                                             commandType: CommandType.StoredProcedure);

                    // Mapear a DTO
                    var resultados = _mapper.Map<PRONAT_VisorDireccionTecnicos>(respuesta.FirstOrDefault());

                    return resultados;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al leer productores por técnico");
                throw;
            }
        }

        public async Task<PRONAT_ConteoProdcutorEcasXTecnico> PRONAT_ConteoPrediosXTecnico(int iCveTecnico)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCveTecnico", iCveTecnico);

                    // Obtener todos los resultados sin filtrar
                    var respuesta = await connection.QueryAsync("[dbo].[PRONAT_ConteoPrediosXTecnico]",
                                                             parameters,
                                                             commandType: CommandType.StoredProcedure);

                    // Mapear a DTO
                    var resultados = _mapper.Map<PRONAT_ConteoProdcutorEcasXTecnico>(respuesta.FirstOrDefault());

                    return resultados;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al leer productores por técnico");
                throw;
            }
        }

        public async Task<PRONAT_ConteoProdcutorEcasXTecnico> PRONAT_ConteoProductoresXTecnico(int iCveTecnico)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCveTecnico", iCveTecnico);

                    // Obtener todos los resultados sin filtrar
                    var respuesta = await connection.QueryAsync("[dbo].[PRONAT_ConteoProductoresXTecnico]",
                                                             parameters,
                                                             commandType: CommandType.StoredProcedure);

                    // Mapear a DTO
                    var resultados = _mapper.Map<PRONAT_ConteoProdcutorEcasXTecnico>(respuesta.FirstOrDefault());

                    return resultados;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al leer productores por técnico");
                throw;
            }
        }

        public async Task<List<PRONAT_TecnicosRegional_Entidad>> PRONAT_ConteoRegionTecnicos(PRONAT_TecnicoDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCveUsuarioUltimaActualizacion", item.iCveUsuarioUltimaActualizacion);

                    // Obtener todos los resultados sin filtrar
                    var respuesta = await connection.QueryAsync("dbo.PRONAT_ConteoRegionTecnicos",
                                                             parameters,
                                                             commandType: CommandType.StoredProcedure);

                    // Mapear a DTO
                    var resultados = _mapper.Map<List<PRONAT_TecnicosRegional_Entidad>>(respuesta);

                    return resultados;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al leer productores por técnico");
                throw;
            }
        }

        public async Task<bool> PRONAT_CrearECA(V_DatosECADTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@cCveECA_SADER", item.cCveECA_SADER);
                    parameters.Add("@cCveECA_PRONAT", item.cCveECA_PRONAT);
                    parameters.Add("@iCveEntidadFederativa", item.iCveEntidadFederativa);
                    parameters.Add("@iCveMunicipio", item.iCveMunicipio);
                    parameters.Add("@iCveCategoriaCultivo", item.iCveCategoriaCultivo);
                    parameters.Add("@iCveCultivoSistema", item.iCveCultivoSistema);
                    parameters.Add("@iCveCicloProductivo", item.iCveCicloProductivo);
                    parameters.Add("@iCveRegimenHidrico", item.iCveRegimenHidrico);
                    parameters.Add("@cLocalidad", item.cLocalidad);
                    parameters.Add("@fLatitud", item.fLatitud);
                    parameters.Add("@fLongitud", item.fLongitud);
                    parameters.Add("@fSuperficie", item.fSuperficie);
                    parameters.Add("@fTerritorioFuncional", item.fTerritorioFuncional);
                    parameters.Add("@bProductorInovador", item.bProductorInovador);
                    parameters.Add("@cNombreECA", item.cNombreECA);
                    parameters.Add("@iCveEstatusOperacion", item.iCveEstatusOperacion);
                    parameters.Add("@cDetalleBioInsumos", item.cDetalleBioInsumos);
                    parameters.Add("@cDetalleGermoplasma", item.cDetalleGermoplasma);
                    parameters.Add("@iCveUsuarioRegistro", item.iCveUsuarioRegistro);

                    await connection.ExecuteAsync(
                        "dbo.PRONAT_CrearECA",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    return true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> PRONAT_CrearPredioXProductor(PRONAT_LeerPredioActivoXProductorDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios

                    parameters.Add("@iCveProductor", item.iCveProductor);
                    parameters.Add("@iCveEntidadFederativa", item.iCveEntidadFederativa);
                    parameters.Add("@iCveMunicipio", item.iCveMunicipio);
                    parameters.Add("@iCveCategoriaCultivo", item.iCveCategoriaCultivo);
                    parameters.Add("@iCveCultivoSistema", item.iCveCultivoSistema);
                    parameters.Add("@iCveRegimenHidrico", item.iCveRegimenHidrico);
                    parameters.Add("@cLocalidad_Comunidad", item.cLocalidad_Comunidad);
                    parameters.Add("@fSuperficie", item.fSuperficie);
                    parameters.Add("@fLatitud", item.fLatitud);
                    parameters.Add("@fLongitud", item.fLongitud);


                    parameters.Add("@iNumeroCabezasGanado", item.iNumeroCabezasGanado);
                    parameters.Add("@iNumColmenas", item.iNumColmenas);
                    
      
                    parameters.Add("@cTelefono", item.cTelefono);
                    parameters.Add("@iCveUsuarioRegistro", item.iCveUsuarioUltimaActualizacion);

                    await connection.ExecuteAsync(
                        "dbo.PRONAT_CrearPredioXProductor",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    return true;
                }
            }
            catch (Exception ex)
            {
                // Log error
                throw;
            }
        }

        public async Task<bool> PRONAT_CrearprogramaXProductor(PRONAT_Productor_ProgramasDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios

                    parameters.Add("@iCveProductor", item.iCveProductor);
                    parameters.Add("@iCveProgramaPertenencia", item.iCveProgramaPertenencia);
                    parameters.Add("@dFechaInicio", item.dFechaInicio);
                    parameters.Add("@dFechaFin", item.dFechaFin);
                    parameters.Add("@iCveUsuarioRegistro", item.iCveUsuarioRegistro);

                    await connection.ExecuteAsync(
                        "dbo.PRONAT_CrearprogramaXProductor",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    return true;
                }
            }
            catch (Exception ex)
            {
                // Log error
                throw;
            }
        }

        public async Task<bool> PRONAT_CrearTransicionXProductor(PRONAT_LeerTransicionActivoXProductorDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios

                    parameters.Add("@iCveProductor", item.iCveProductor);
                    parameters.Add("@iCveCicloProductivo", item.iCveCicloProductivo);
                    parameters.Add("@iCveProgramaPertenencia", item.iCveProgramaPertenencia);
                    parameters.Add("@fSuperficieTransicion", item.fSuperficieTransicion);
                    parameters.Add("@iCveUsuarioRegistro", item.iCveUsuarioUltimaActualizacion);
                    parameters.Add("@bActivo", item.bActivo);

                    await connection.ExecuteAsync(
                        "dbo.PRONAT_CrearTransicionXProductor",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    return true;
                }
            }
            catch (Exception ex)
            {
                // Log error
                throw;
            }
        }

        public async Task<bool> PRONAT_DarDeBajaTecnico(PRONAT_TecnicoDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCveTecnico", item.iCveTecnico);
                    parameters.Add("@iCveUsuarioRegistro", item.iCveUsuarioRegistro);

                    await connection.ExecuteAsync(
                        "dbo.[PRONAT_BajaTecnico]",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    return true;
                }
            }
            catch (Exception ex)
            {
                // Log error
                throw;
            }
        }

        public async Task<bool> PRONAT_DeleteTecnicoCultivoSecundario(PRONAT_TecnicoCultivoSecundarioDTO dto)
        {
            try
            {
                using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
                await connection.OpenAsync();

                var parameters = new DynamicParameters();
                parameters.Add("@iCveRegistro", dto.iCveRegistro);
                parameters.Add("@iCveUsuarioUltimaActualizacion", dto.iCveUsuarioUltimaActualizacion);

                var result = await connection.ExecuteAsync(
                    "dbo.PRONAT_DeleteTecnicoCultivoSecundario",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return result > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en PRONAT_DeleteTecnicoCultivoSecundario", ex);
            }
        }

        public async Task<bool> PRONAT_DeleteTecnicoEntidadMunicipioSecundario(PRONAT_TecnicoEntidadMunicipioSecundarioDTO dto)
        {
            try
            {
                using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
                await connection.OpenAsync();

                var parameters = new DynamicParameters();
                parameters.Add("@iCveRegistro", dto.iCveRegistro);
                parameters.Add("@iCveUsuarioUltimaActualizacion", dto.iCveUsuarioUltimaActualizacion);

                var result = await connection.ExecuteAsync(
                    "dbo.PRONAT_DeleteTecnicoEntidadMunicipioSecundario",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return result > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en PRONAT_DeleteTecnicoEntidadMunicipioSecundario", ex);
            }
        }

        public async Task<bool> PRONAT_DesasignarProductorATecnico(PRONAT_Tecnico_ProductorDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCveProductor", item.iCveProductor);
                    parameters.Add("@iCveTecnico", item.iCveTecnico);
                    parameters.Add("@iCveUsuarioUltimaActualizacion", item.iCveUsuarioUltimaActualizacion);

                    await connection.ExecuteAsync(
                        "dbo.PRONAT_DesasignarProductorATecnico",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    return true;
                }
            }
            catch (Exception ex)
            {
                // Log error
                throw;
            }
        }

        public async Task<bool> PRONAT_Editar_V_DatosProductor(V_DatosProductorDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCveProductor", item.iCveProductor);
                    parameters.Add("@iCveUsuarioUltimaActualizacion", item.iCveUsuarioUltimaActualizacion);

                    // Parámetros opcionales
                    if (item.iCveEntidadFederativa.HasValue)
                        parameters.Add("@iCveEntidadFederativa", item.iCveEntidadFederativa);
                    if (item.iCveMunicipio.HasValue)
                        parameters.Add("@iCveMunicipio", item.iCveMunicipio);



                    if (item.iCveEntidadFederativa_Part.HasValue)
                        parameters.Add("@iCveEntidadFederativa_Part", item.iCveEntidadFederativa_Part);
                    if (item.iCveMunicipio_Part.HasValue)
                        parameters.Add("@iCveMunicipio_Part", item.iCveMunicipio_Part);



                    if (!string.IsNullOrEmpty(item.cPrimerApellido))
                        parameters.Add("@cPrimerApellido", item.cPrimerApellido);
                    if (!string.IsNullOrEmpty(item.cSegundoApellido))
                        parameters.Add("@cSegundoApellido", item.cSegundoApellido);
                    if (!string.IsNullOrEmpty(item.cNombre))
                        parameters.Add("@cNombre", item.cNombre);
                    if (!string.IsNullOrEmpty(item.cSexo))
                        parameters.Add("@cSexo", item.cSexo);
                    if (!string.IsNullOrEmpty(item.cCURP))
                        parameters.Add("@cCURP", item.cCURP);
                    if (!string.IsNullOrEmpty(item.cLocalidad_Comunidad))
                        parameters.Add("@cLocalidad_Comunidad", item.cLocalidad_Comunidad);
                    if (item.iCveEstatusOperacion.HasValue)
                        parameters.Add("@iCveEstatusOperacion", item.iCveEstatusOperacion);
                    if (item.iCveLenguaIndigena.HasValue)
                        parameters.Add("@iCveLenguaIndigena", item.iCveLenguaIndigena);
                    if (item.iCveGrupoIndigena.HasValue)
                        parameters.Add("@iCveGrupoIndigena", item.iCveGrupoIndigena);
                    if (item.iCveRegimenAgrario.HasValue)
                        parameters.Add("@iCveRegimenAgrario", item.iCveRegimenAgrario);

                    if (!string.IsNullOrEmpty(item.cRFC))
                        parameters.Add("@cRFC", item.cRFC);

                    if (item.bCreditoCosechandoS.HasValue)
                        parameters.Add("@bCreditoCosechandoS", item.bCreditoCosechandoS.Value);

                    if (item.bProductorInovador.HasValue)
                        parameters.Add("@bProductorInovador", item.bProductorInovador.Value);

                    if (item.dFechaBaja.HasValue)
                        parameters.Add("@dFechaBaja", item.dFechaBaja.Value);

                    if (item.dFechaInicio.HasValue)
                        parameters.Add("@dFechaInicio", item.dFechaInicio.Value);


                    if (item.bSemillaEspecial.HasValue)
                        parameters.Add("@bSemillaEspecial", item.bSemillaEspecial.Value);


                    if (item.iCveCategoriaCultivo.HasValue)
                        parameters.Add("@iCveCategoriaCultivo", item.iCveCategoriaCultivo);
                    if (item.iCveCultivoSistema.HasValue)
                        parameters.Add("@iCveCultivoSistema", item.iCveCultivoSistema);

                    if (item.iCveTipoComercializacion.HasValue)
                        parameters.Add("@iCveTipoComercializacion", item.iCveTipoComercializacion);

                    await connection.ExecuteAsync(
                        "dbo.PRONAT_Editar_V_DatosProductor",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    return true;
                }
            }
            catch (Exception ex)
            {
                // Log error
                throw;
            }
        }

        public async Task<bool> PRONAT_Editar_V_DatosTecnico(V_DatosTecnicoDTO item)
        {
            bool resultado = false;

            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    var _connection = new SqlConnection(ConnectionUtils.GetConnStr());

                    // Parámetros obligatorios
                    parameters.Add("@iCveTecnico", item.iCveTecnico);
                    parameters.Add("@iCveUsuarioUltimaActualizacion", item.iCveUsuarioUltimaActualizacion);

                    // Parámetros opcionales (solo se enviarán si no son nulos)
                    if (item.cREGION_SADER.HasValue)
                        parameters.Add("@cREGION_SADER", item.cREGION_SADER);
                    if (item.iCveEntidadFederativa.HasValue)
                        parameters.Add("@iCveEntidadFederativa", item.iCveEntidadFederativa);
                    if (item.iCveMunicipio.HasValue)
                        parameters.Add("@iCveMunicipio", item.iCveMunicipio);

                    if (item.iCveEntidadFederativa_Part.HasValue)
                        parameters.Add("@iCveEntidadFederativa_Part", item.iCveEntidadFederativa_Part);
                    if (item.iCveMunicipio_Part.HasValue)
                        parameters.Add("@iCveMunicipio_Part", item.iCveMunicipio_Part);


                    if (item.iCveCultivoSistema.HasValue)
                        parameters.Add("@iCveCultivoSistema", item.iCveCultivoSistema);
                    if (item.iCveTecnicoCargo.HasValue)
                        parameters.Add("@iCveTecnicoCargo", item.iCveTecnicoCargo);
                    if (item.iCvePerfilAcademico.HasValue)
                        parameters.Add("@iCvePerfilAcademico", item.iCvePerfilAcademico);

                    if (!string.IsNullOrEmpty(item.cLocalidad))
                        parameters.Add("@cLocalidad", item.cLocalidad);
                    // Campos de texto
                    if (!string.IsNullOrEmpty(item.cPrimerApellido))
                        parameters.Add("@cPrimerApellido", item.cPrimerApellido);
                    if (!string.IsNullOrEmpty(item.cSegundoApellido))
                        parameters.Add("@cSegundoApellido", item.cSegundoApellido);
                    if (!string.IsNullOrEmpty(item.cNombre))
                        parameters.Add("@cNombre", item.cNombre);
                    if (!string.IsNullOrEmpty(item.cCURP))
                        parameters.Add("@cCURP", item.cCURP);
                    if (!string.IsNullOrEmpty(item.cTelefono))
                        parameters.Add("@cTelefono", item.cTelefono);
                    if (!string.IsNullOrEmpty(item.cEmail))
                        parameters.Add("@cEmail", item.cEmail);

                    // Fechas
                    if (item.dFechaIngreso.HasValue)
                        parameters.Add("@dFechaIngreso", item.dFechaIngreso);
                    if (item.iCveEstatusOperacion.HasValue)
                        parameters.Add("@iCveEstatusOperacion", item.iCveEstatusOperacion);

                    if (item.iCveLenguaIndigena.HasValue)
                        parameters.Add("@iCveLenguaIndigena", item.iCveLenguaIndigena);
                    if (item.iCveGrupoIndigena.HasValue)
                        parameters.Add("@iCveGrupoIndigena", item.iCveGrupoIndigena);

                    await connection.ExecuteAsync("dbo.PRONAT_Editar_V_DatosTecnico", parameters, commandType: CommandType.StoredProcedure);
                    return true;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al actualizar técnico");
                throw;
            }

            return resultado;
        }

        public async Task<bool> PRONAT_EditarECA(V_DatosECADTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@iCveECA", item.iCveECA);
                    parameters.Add("@cCveECA_SADER", item.cCveECA_SADER);
                    parameters.Add("@cCveECA_PRONAT", item.cCveECA_PRONAT);
                    parameters.Add("@iCveEntidadFederativa", item.iCveEntidadFederativa);
                    parameters.Add("@iCveMunicipio", item.iCveMunicipio);
                    parameters.Add("@iCveCategoriaCultivo", item.iCveCategoriaCultivo);
                    parameters.Add("@iCveCultivoSistema", item.iCveCultivoSistema);
                    parameters.Add("@iCveCicloProductivo", item.iCveCicloProductivo);
                    parameters.Add("@iCveRegimenHidrico", item.iCveRegimenHidrico);
                    parameters.Add("@cLocalidad", item.cLocalidad);
                    parameters.Add("@fLatitud", item.fLatitud);
                    parameters.Add("@fLongitud", item.fLongitud);
                    parameters.Add("@fSuperficie", item.fSuperficie);
                    parameters.Add("@fTerritorioFuncional", item.fTerritorioFuncional);
                    parameters.Add("@bProductorInovador", item.bProductorInovador);
                    parameters.Add("@cNombreECA", item.cNombreECA);
                    parameters.Add("@iCveEstatusOperacion", item.iCveEstatusOperacion);
                    parameters.Add("@cDetalleBioInsumos", item.cDetalleBioInsumos);
                    parameters.Add("@cDetalleGermoplasma", item.cDetalleGermoplasma);
                    parameters.Add("@cMotivoBaja", item.cMotivoBaja);
                    parameters.Add("@dFechaBaja", item.dFechaBaja);
                    parameters.Add("@dFechaCreacion", item.dFechaCreacion);

                    parameters.Add("@iCveUsuarioUltimaActualizacion", item.iCveUsuarioUltimaActualizacion);

                    var sqlPreview = $@"
EXEC dbo.PRONAT_EditarECA
    @iCveECA = {item.iCveECA},
    @cCveECA_SADER = '{item.cCveECA_SADER?.Replace("'", "''")}',
    @cCveECA_PRONAT = '{item.cCveECA_PRONAT?.Replace("'", "''")}',
    @iCveEntidadFederativa = {item.iCveEntidadFederativa},
    @iCveMunicipio = {item.iCveMunicipio},
    @iCveCategoriaCultivo = {item.iCveCategoriaCultivo},
    @iCveCultivoSistema = {item.iCveCultivoSistema},
    @iCveCicloProductivo = {item.iCveCicloProductivo},
    @iCveRegimenHidrico = {item.iCveRegimenHidrico},
    @cLocalidad = '{item.cLocalidad?.Replace("'", "''")}',
    @fLatitud = {item.fLatitud},
    @fLongitud = {item.fLongitud},
    @fSuperficie = {item.fSuperficie},
    @fTerritorioFuncional = {item.fTerritorioFuncional},
@bProductorInovador = {(item.bProductorInovador.HasValue ? (item.bProductorInovador.Value ? 1 : 0) : "NULL")},
    @cNombreECA = '{item.cNombreECA?.Replace("'", "''")}',
    @iCveEstatusOperacion = {item.iCveEstatusOperacion},
    @cDetalleBioInsumos = '{item.cDetalleBioInsumos?.Replace("'", "''")}',
    @cDetalleGermoplasma = '{item.cDetalleGermoplasma?.Replace("'", "''")}',
    @cMotivoBaja = {(string.IsNullOrWhiteSpace(item.cMotivoBaja) ? "NULL" : $"'{item.cMotivoBaja.Replace("'", "''")}'")},
    @dFechaBaja = {(item.dFechaBaja.HasValue ? $"'{item.dFechaBaja.Value:yyyy-MM-dd}'" : "NULL")},
    @iCveUsuarioUltimaActualizacion = {item.iCveUsuarioUltimaActualizacion};
";


                    Console.WriteLine(sqlPreview); // Puedes loguearlo, o guardarlo en archivo o base de datos si lo deseas


                    await connection.ExecuteAsync(
                        "dbo.PRONAT_EditarECA",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    return true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> PRONAT_EditarPredioXProductor(PRONAT_LeerPredioActivoXProductorDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCvePredio", item.iCvePredio);
                    parameters.Add("@iCveProductor", item.iCveProductor);
                    parameters.Add("@iCveEntidadFederativa", item.iCveEntidadFederativa);
                    parameters.Add("@iCveMunicipio", item.iCveMunicipio);
                    parameters.Add("@iCveCategoriaCultivo", item.iCveCategoriaCultivo);
                    parameters.Add("@iCveCultivoSistema", item.iCveCultivoSistema);
                    parameters.Add("@iCveRegimenHidrico", item.iCveRegimenHidrico);
                    parameters.Add("@cLocalidad_Comunidad", item.cLocalidad_Comunidad);
                    parameters.Add("@fSuperficie", item.fSuperficie);
                    parameters.Add("@fLatitud", item.fLatitud);
                    parameters.Add("@fLongitud", item.fLongitud);
                    parameters.Add("@cTelefono", item.cTelefono);
                    parameters.Add("@iNumeroCabezasGanado", item.iNumeroCabezasGanado);
                    parameters.Add("@iNumColmenas", item.iNumColmenas);
                    parameters.Add("@iCveUsuarioRegistro", item.iCveUsuarioUltimaActualizacion);

                    await connection.ExecuteAsync(
                        "dbo.PRONAT_EditarPredioXProductor",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    return true;
                }
            }
            catch (Exception ex)
            {
                // Log error
                throw;
            }
        }

        public async Task<bool> PRONAT_EditarprogramaXProductor(PRONAT_Productor_ProgramasDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios

                    parameters.Add("@iCveRegistro", item.iCveRegistro);
                    parameters.Add("@iCveProductor", item.iCveProductor);
                    parameters.Add("@iCveProgramaPertenencia", item.iCveProgramaPertenencia);
                    parameters.Add("@dFechaInicio", item.dFechaInicio);
                    parameters.Add("@dFechaFin", item.dFechaFin);
                    parameters.Add("@iCveUsuarioUltimaActualizacion", item.iCveUsuarioUltimaActualizacion);
                    parameters.Add("@bActivo", item.bActivo);

                    await connection.ExecuteAsync(
                        "dbo.PRONAT_EditarprogramaXProductor",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    return true;
                }
            }
            catch (Exception ex)
            {
                // Log error
                throw;
            }
        }

        public async Task<bool> PRONAT_EditarTransicionXProductor(PRONAT_LeerTransicionActivoXProductorDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios

                    parameters.Add("@iCveRegistro", item.iCveRegistro);
                    parameters.Add("@iCveProductor", item.iCveProductor);
                    parameters.Add("@iCveCicloProductivo", item.iCveCicloProductivo);
                    parameters.Add("@iCveProgramaPertenencia", item.iCveProgramaPertenencia);
                    parameters.Add("@fSuperficieTransicion", item.fSuperficieTransicion);
                    parameters.Add("@iCveUsuarioRegistro", item.iCveUsuarioUltimaActualizacion);
                    parameters.Add("@bActivo", item.bActivo);

                    await connection.ExecuteAsync(
                        "dbo.PRONAT_EditarTransicionXProductor",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    return true;
                }
            }
            catch (Exception ex)
            {
                // Log error
                throw;
            }
        }

        public async Task<bool> PRONAT_EliminarECA(PRONAT_ECADTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCveECA", item.iCveECA);
                    parameters.Add("@iCveUsuarioUltimaActualizacion", item.iCveUsuarioUltimaActualizacion);

                    await connection.ExecuteAsync(
                        "dbo.PRONAT_EliminarECA",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    return true;
                }
            }
            catch (Exception ex)
            {
                // Log error
                throw;
            }
        }

        public async Task<bool> PRONAT_EliminarPredioXProductor(PRONAT_LeerPredioActivoXProductorDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCvePredio", item.iCvePredio);
                    parameters.Add("@iCveProductor", item.iCveProductor);
                    parameters.Add("@iCveUsuarioRegistro", item.iCveUsuarioUltimaActualizacion);

                    await connection.ExecuteAsync(
                        "dbo.PRONAT_EliminarPredioXProductor",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    return true;
                }
            }
            catch (Exception ex)
            {
                // Log error
                throw;
            }
        }

        public async Task<bool> PRONAT_EliminarProgramaXProductor(PRONAT_LeerProductor_ProgramasDTO item)
        {
            bool resultado = false;

            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    var _connection = new SqlConnection(ConnectionUtils.GetConnStr());

                    // Parámetros obligatorios
                    parameters.Add("@iCveRegistro", item.iCveRegistro);


                    await connection.ExecuteAsync("dbo.PRONAT_EliminarProgramaXProductor"
                        , parameters, commandType: CommandType.StoredProcedure);
                    return true;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al actualizar técnico");
                throw;
            }

            return resultado;
        }

        public async Task<bool> PRONAT_EliminarRelacionECA(PRONAT_Tecnico_ECADTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCveECA", item.iCveECA);
                    parameters.Add("@iCveTecnico", item.iCveTecnico);
                    parameters.Add("@iCveUsuarioRegistro", item.iCveUsuarioUltimaActualizacion);

                    await connection.ExecuteAsync(
                        "dbo.PRONAT_EliminarRelacionECA",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    return true;
                }
            }
            catch (Exception ex)
            {
                // Log error
                throw;
            }
        }

        public async Task<bool> PRONAT_EliminarRelacionECAxPRODUCTOR(PRONAT_ECA_PRODUCTORDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCveECA", item.iCveECA);
                    parameters.Add("@iCveProductor", item.iCveProductor);
                    parameters.Add("@iCveUsuarioRegistro", item.iCveUsuarioUltimaActualizacion);

                    await connection.ExecuteAsync(
                        "dbo.PRONAT_EliminarRelacionECAxPRODUCTOR",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    return true;
                }
            }
            catch (Exception ex)
            {
                // Log error
                throw;
            }
        }

        public async Task<bool> PRONAT_EliminarTransicionXProductor(PRONAT_LeerTransicionActivoXProductorDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCveRegistro", item.iCveRegistro);
                    parameters.Add("@iCveProductor", item.iCveProductor);
                    parameters.Add("@iCveUsuarioRegistro", item.iCveUsuarioUltimaActualizacion);

                    await connection.ExecuteAsync(
                        "dbo.PRONAT_EliminarTransicionXProductor",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    return true;
                }
            }
            catch (Exception ex)
            {
                // Log error
                throw;
            }
        }

        public async Task<List<PRONAT_TecnicoCultivoSecundarioDTO>?> PRONAT_GetTecnicoCultivosSecundarios(int iCveTecnico)
        {
            try
            {
                using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
                await connection.OpenAsync();

                var parameters = new DynamicParameters();
                parameters.Add("@iCveTecnico", iCveTecnico);

                var result = await connection.QueryAsync<PRONAT_TecnicoCultivoSecundarioDTO>(
                    "dbo.PRONAT_GetTecnicoCultivosSecundarios",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en PRONAT_GetTecnicoCultivosSecundarios", ex);
            }
        }

        public async Task<List<PRONAT_TecnicoEntidadMunicipioSecundarioDTO>?> PRONAT_GetTecnicoEntidadesMunicipiosSecundarios(int iCveTecnico)
        {
            try
            {
                using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
                await connection.OpenAsync();

                var parameters = new DynamicParameters();
                parameters.Add("@iCveTecnico", iCveTecnico);

                var result = await connection.QueryAsync<PRONAT_TecnicoEntidadMunicipioSecundarioDTO>(
                    "dbo.PRONAT_GetTecnicoEntidadesMunicipiosSecundarios",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error en PRONAT_GetTecnicoEntidadesMunicipiosSecundarios", ex);
            }
        }

        public async Task<int> PRONAT_InsertTecnicoCultivoSecundario(PRONAT_TecnicoCultivoSecundarioDTO dto)
        {
            try
            {
                using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
                await connection.OpenAsync();

                var parameters = new DynamicParameters();
                parameters.Add("@iCveTecnico", dto.iCveTecnico);
                parameters.Add("@iCveCategoriaCultivo", dto.iCveCategoriaCultivo);
                parameters.Add("@iCveCultivoSistema", dto.iCveCultivoSistema);
                parameters.Add("@iCveUsuarioRegistro", dto.iCveUsuarioRegistro);

                return await connection.ExecuteScalarAsync<int>(
                    "dbo.PRONAT_InsertTecnicoCultivoSecundario",
                    parameters,
                    commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en PRONAT_InsertTecnicoCultivoSecundario", ex);
            }
        }

        public async Task<int> PRONAT_InsertTecnicoEntidadMunicipioSecundario(PRONAT_TecnicoEntidadMunicipioSecundarioDTO dto)
        {
            try
            {
                using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
                await connection.OpenAsync();

                var parameters = new DynamicParameters();
                parameters.Add("@iCveTecnico", dto.iCveTecnico);
                parameters.Add("@iCveEntidadFederativa", dto.iCveEntidadFederativa);
                parameters.Add("@iCveMunicipio", dto.iCveMunicipio);
                parameters.Add("@iCveUsuarioRegistro", dto.iCveUsuarioRegistro);

                return await connection.ExecuteScalarAsync<int>(
                    "dbo.PRONAT_InsertTecnicoEntidadMunicipioSecundario",
                    parameters,
                    commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                throw new Exception("Error en PRONAT_InsertTecnicoEntidadMunicipioSecundario", ex);
            }
        }

        public async Task<List<V_DatosTecnicoDTO>?> PRONAT_Leer_Lista_V_DatosTecnico(PRONAT_TecnicoDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();


                    if (item.iCveEntidadFederativa.HasValue)
                        parameters.Add("@iCveEntidadFederativa", item.iCveEntidadFederativa);

                    // Pasa los parámetros al método QueryAsync
                    var respuesta = await connection.QueryAsync<V_DatosTecnicoDTO>(
                        "dbo.PRONAT_Leer_Lista_V_DatosTecnico",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    var resultadoUnico = respuesta.ToList(); // ⬅️ Tomar el único resultado

                    return resultadoUnico;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al leer productores por técnico");
                throw;
            }
        }

        public async Task<List<V_DatosTecnico_ConteosDTO>?> PRONAT_Leer_Lista_V_DatosTecnico_Conteos(PRONAT_TecnicoDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();


                    if (item.iCveEntidadFederativa.HasValue)
                        parameters.Add("@iCveEntidadFederativa", item.iCveEntidadFederativa);

                    // Pasa los parámetros al método QueryAsync
                    var respuesta = await connection.QueryAsync<V_DatosTecnico_ConteosDTO>(
                        "dbo.PRONAT_Leer_Lista_V_DatosTecnicoConteo",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    var resultadoUnico = respuesta.ToList(); // ⬅️ Tomar el único resultado

                    return resultadoUnico;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al leer productores por técnico");
                throw;
            }
        }

        public async Task<List<PRONAT_LeerPredioActivoXProductorDTO>> PRONAT_LeerPredioActivoXProductor(PRONAT_LeerPredioActivoXProductorDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCveProductor", item.iCveProductor);

                    // Obtener todos los resultados sin filtrar
                    var respuesta = await connection.QueryAsync("dbo.PRONAT_LeerPredioActivoXProductor",
                                                             parameters,
                                                             commandType: CommandType.StoredProcedure);

                    // Mapear a DTO
                    var resultados = _mapper.Map<List<PRONAT_LeerPredioActivoXProductorDTO>>(respuesta);

                    return resultados;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al leer productores por técnico");
                throw;
            }
        }

        public async Task<List<V_DatosProductorDTO>?> PRONAT_LeerProductoresAsignadosATecnico(PRONAT_TecnicoDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCveTecnico", item.iCveTecnico);

                    // Obtener todos los resultados sin filtrar
                    var respuesta = await connection.QueryAsync("dbo.PRONAT_LeerProductoresAsignadosATecnico",
                                                             parameters,
                                                             commandType: CommandType.StoredProcedure);

                    // Mapear a DTO
                    var resultados = _mapper.Map<List<V_DatosProductorDTO>>(respuesta);

                    return resultados;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al leer productores por técnico");
                throw;
            }
        }

        public async Task<List<V_DatosProductorDTO>?> PRONAT_LeerProductoresNOAsignadosATecnico(PRONAT_TecnicoDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCveTecnico", item.iCveTecnico);
                    parameters.Add("@cCURP", item.cCURP);

                    // Obtener todos los resultados sin filtrar
                    var respuesta = await connection.QueryAsync("dbo.PRONAT_LeerProductoresNOAsignadosATecnico",
                                                             parameters,
                                                             commandType: CommandType.StoredProcedure);

                    // Mapear a DTO
                    var resultados = _mapper.Map<List<V_DatosProductorDTO>>(respuesta);

                    return resultados;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al leer productores por técnico");
                throw;
            }
        }

        public async Task<List<V_DatosProductorDTO>?> PRONAT_LeerProductoresSinECA(int iCveTecnico)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();


                    parameters.Add("@iCveTecnico", iCveTecnico);

                    // Pasa los parámetros al método QueryAsync
                    var respuesta = await connection.QueryAsync<V_DatosProductorDTO>(
                        "dbo.PRONAT_LeerProductoresSinECA",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    var resultadoUnico = respuesta.ToList(); // ⬅️ Tomar el único resultado

                    return resultadoUnico;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al leer productores por técnico");
                throw;
            }

        }

        public async Task<List<V_DatosProductorDTO>?> PRONAT_LeerProductoresXECA(int iCveECA)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();


                    parameters.Add("@iCveECA", iCveECA);

                    // Pasa los parámetros al método QueryAsync
                    var respuesta = await connection.QueryAsync<V_DatosProductorDTO>(
                        "dbo.PRONAT_LeerProductoresXECA",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    var resultadoUnico = respuesta.ToList(); // ⬅️ Tomar el único resultado

                    return resultadoUnico;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al leer productores por técnico");
                throw;
            }

        }

        public async Task<List<PRONAT_LeerProductoresXTecnicoXAsignacionDTO>> PRONAT_LeerProductoresXTecnico(PRONAT_LeerProductoresXTecnicoXAsignacionDTO item)
        {
            bool resultado = false;

            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    var _connection = new SqlConnection(ConnectionUtils.GetConnStr());

                    // Parámetros obligatorios
                    parameters.Add("@iCveTecnico", item.iCveTecnico);

                    var respuesta = await _connection.QueryAsync("dbo.PRONAT_LeerProductoresXTecnico", parameters, commandType: CommandType.StoredProcedure);

                    return _mapper.Map<List<PRONAT_LeerProductoresXTecnicoXAsignacionDTO>>(respuesta);
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al actualizar técnico");
                throw;
            }
        }

        public async Task<List<PRONAT_LeerProductoresXTecnicoXAsignacionDTO>> PRONAT_LeerProductoresXTecnicoXAsignacion(PRONAT_LeerProductoresXTecnicoXAsignacionDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCveTecnico", item.iCveTecnico);
                    parameters.Add("@iCveCicloAsignacion", item.iCveCicloAsignacion);

                    // Obtener todos los resultados sin filtrar
                    var respuesta = await connection.QueryAsync("dbo.PRONAT_LeerProductoresXTecnicoXAsignacion",
                                                             parameters,
                                                             commandType: CommandType.StoredProcedure);

                    // Mapear a DTO
                    var resultados = _mapper.Map<List<PRONAT_LeerProductoresXTecnicoXAsignacionDTO>>(respuesta);

                    // Aplicar filtros según los parámetros proporcionados
                    if (item.iCveEntidadFederativa.HasValue)
                    {
                        resultados = resultados.Where(x => x.iCveEntidadFederativa == item.iCveEntidadFederativa.Value).ToList();
                    }

                    if (item.iCveMunicipio.HasValue)
                    {
                        resultados = resultados.Where(x => x.iCveMunicipio == item.iCveMunicipio.Value).ToList();
                    }

                    if (!string.IsNullOrEmpty(item.cPrimerApellido))
                    {
                        resultados = resultados.Where(x => x.cPrimerApellido?.Contains(item.cPrimerApellido, StringComparison.OrdinalIgnoreCase) == true).ToList();
                    }

                    if (!string.IsNullOrEmpty(item.cSegundoApellido))
                    {
                        resultados = resultados.Where(x => x.cSegundoApellido?.Contains(item.cSegundoApellido, StringComparison.OrdinalIgnoreCase) == true).ToList();
                    }

                    if (!string.IsNullOrEmpty(item.cNombre))
                    {
                        resultados = resultados.Where(x => x.cNombre?.Contains(item.cNombre, StringComparison.OrdinalIgnoreCase) == true).ToList();
                    }

                    if (!string.IsNullOrEmpty(item.cCURP))
                    {
                        resultados = resultados.Where(x => x.cCURP?.Equals(item.cCURP, StringComparison.OrdinalIgnoreCase) == true).ToList();
                    }

                    return resultados;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al leer productores por técnico");
                throw;
            }
        }

        public async Task<List<PRONAT_LeerProductor_ProgramasDTO>?> PRONAT_LeerProductorProgramasXProductor(int iCveProductor)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();


                    parameters.Add("@iCveProductor", iCveProductor);

                    // Pasa los parámetros al método QueryAsync
                    var respuesta = await connection.QueryAsync<PRONAT_LeerProductor_ProgramasDTO>(
                        "dbo.PRONAT_LeerProductorProgramasXProductor",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    var resultadoUnico = respuesta.ToList(); // ⬅️ Tomar el único resultado

                    return resultadoUnico;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al leer productores por técnico");
                throw;
            }

        }

        public async Task<List<PRONAT_LeerTransicionActivoXProductorDTO>> PRONAT_LeerTransicionActivoXProductor(PRONAT_LeerTransicionActivoXProductorDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCveProductor", item.iCveProductor);

                    // Obtener todos los resultados sin filtrar
                    var respuesta = await connection.QueryAsync("dbo.PRONAT_LeerTransicionActivoXProductor",
                                                             parameters,
                                                             commandType: CommandType.StoredProcedure);

                    // Mapear a DTO
                    var resultados = _mapper.Map<List<PRONAT_LeerTransicionActivoXProductorDTO>>(respuesta);

                    return resultados;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al leer productores por técnico");
                throw;
            }
        }

        public async Task<List<PRONAT_MapeoPredioProductoresXTecnicoDTO>?> PRONAT_MapeoPredioProductoresXTecnico(PRONAT_TecnicoDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    if (item.iCveTecnico.HasValue)
                        parameters.Add("@iCveTecnico", item.iCveTecnico);

                    if (item.iCveEntidadFederativa.HasValue)
                        parameters.Add("@iCveEntidadFederativa", item.iCveEntidadFederativa);

                    // Pasa los parámetros al método QueryAsync
                    var respuesta = await connection.QueryAsync<dynamic>(
                        "dbo.PRONAT_MapeoPredioProductoresXTecnico",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    // Mapear a DTO
                    var resultados = _mapper.Map<List<PRONAT_MapeoPredioProductoresXTecnicoDTO>>(respuesta);

                    return resultados;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al leer productores por técnico");
                throw;
            }
        }

        public async Task<CatEntidadFederativaDTO?> PRONAT_ObtenerEntidadXUbicacion(PRONAT_LeerPredioActivoXProductorDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@fLatitud", item.fLatitud);
                    parameters.Add("@fLongitud", item.fLongitud);

                    // Obtener todos los resultados sin filtrar
                    var respuesta = await connection.QueryAsync("[dbo].[PRONAT_ObtenerEntidadXUbicacion]",
                                                             parameters,
                                                             commandType: CommandType.StoredProcedure);

                    // Mapear a DTO
                    var resultados = _mapper.Map<CatEntidadFederativaDTO>(respuesta.FirstOrDefault());

                    return resultados;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al leer productores por técnico");
                throw;
            }
        }

        public async Task<bool> PRONAT_QuitarAsignacionProductorInstrumento(PRONAT_LeerProductoresXTecnicoXAsignacionDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@iCveProductor", item.iCveProductor);
                    parameters.Add("@iCveTecnico", item.iCveTecnico);
                    parameters.Add("@iIdInstrumento", item.IdAsignacion);
                    parameters.Add("@iCveUsuarioUltimaActualizacion", item.iCveUsuarioUltimaActualizacion);
                    parameters.Add("@iCveRolUsuario", item.iCveRolUsuario ?? 99); // Si no se provee rol, usar 99 (sin permisos especiales)

                    await connection.ExecuteAsync(
                        "dbo.PRONAT_QuitarAsignacionProductorInstrumento",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    return true;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<bool> PRONAT_ReasignarEcas(CambioPRONATTecnicoECASDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCveTecnicoOrigen", item.tecnicoOrigen.iCveTecnico);
                    parameters.Add("@cCURPDestino", item.tecnicodestino.cCURP);
                    parameters.Add("@iCveECA", (int)item.iCveECA);
                    parameters.Add("@iCveUsuarioRegistro", item.iCveUsuarioRegistro);



                    await connection.ExecuteAsync(
                        "dbo.PRONAT_ReasignarEcas",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    return true;
                }
            }
            catch (Exception ex)
            {
                // Log error
                throw ex;
            }

        }

        public async Task<bool> PRONAT_ReasignarProductores(CambioPRONATTecnicoDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros: permitir tecnicoOrigen nulo
                    parameters.Add("@iCveTecnicoOrigen", item.tecnicoOrigen != null ? (object)item.tecnicoOrigen.iCveTecnico : null, dbType: System.Data.DbType.Int32);
                    parameters.Add("@cCURPDestino", item.tecnicodestino != null ? item.tecnicodestino.cCURP : null);
                    parameters.Add("@iCveProductor", item.iCveProductor);
                    parameters.Add("@iCveUsuarioRegistro", item.iCveUsuarioRegistro);



                    await connection.ExecuteAsync(
                        "dbo.PRONAT_ReasignarProductores",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    return true;
                }
            }
            catch (Exception ex)
            {
                // Log error
                throw;
            }

 }

        public async Task<bool> PRONAT_ReasignarProductorXID(CambioPRONATTecnicoDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCveTecnicoOrigen", item.tecnicoOrigen.iCveTecnico);
                    parameters.Add("@cCURPDestino", item.tecnicodestino.cCURP);
                    parameters.Add("@iCveProductorCambio", (int)item.iCveProductor);
                    parameters.Add("@iCveUsuarioRegistro", item.iCveUsuarioRegistro);



                    await connection.ExecuteAsync(
                        "dbo.[PRONAT_ReasignarProductorXID]",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    return true;
                }
            }
            catch (Exception ex)
            {
                // Log error
                throw;
            }
        }

        public async Task<bool> PRONAT_ReasignarTodoTecnico(CambioPRONATTecnicoDTO item)
        {

            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCveTecnicoOrigen", item.tecnicoOrigen.iCveTecnico);
                    parameters.Add("@cCURPDestino", item.tecnicodestino.cCURP);
                    parameters.Add("@iCveUsuarioRegistro", item.iCveUsuarioRegistro);



                    await connection.ExecuteAsync(
                        "dbo.PRONAT_ReasignarTodoTecnico",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    return true;
                }
            }
            catch (Exception ex)
            {
                // Log error
                throw;
            }

        }

        public async Task<bool> PRONAT_ReincorporarTecnico(PRONAT_TecnicoDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCveTecnico", item.iCveTecnico);
                    parameters.Add("@iCveUsuarioRegistro", item.iCveUsuarioRegistro);

                    await connection.ExecuteAsync(
                        "dbo.PRONAT_ReincorporarTecnico",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    return true;
                }
            }
            catch (Exception ex)
            {
                // Log error
                throw;
            }
        }

        public async Task<PRONAT_Tecnico_DASH_AsignacionDTO> PRONAT_Tecnico_DASH_Asignacion(PRONAT_Tecnico_DASH_AsignacionDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCveTecnico", item.iCveTecnico);
                    parameters.Add("@iCveCicloAsignacion", item.iCveCicloAsignacion);

                    // Obtener todos los resultados sin filtrar
                    var respuesta = await connection.QueryAsync("dbo.PRONAT_Tecnico_DASH_Asignacion",
                                                             parameters,
                                                             commandType: CommandType.StoredProcedure);

                    // Mapear a DTO
                    var resultados = _mapper.Map<PRONAT_Tecnico_DASH_AsignacionDTO>(respuesta);

                    return resultados;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al leer productores por técnico");
                throw;
            }
        }

        public async Task<PRONAT_Tecnico_DASH_OverviewDTO?> PRONAT_Tecnico_DASH_Overview(int iCveTecnico)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCveTecnico", iCveTecnico);

                    // Obtener todos los resultados sin filtrar
                    var resultados = await connection.QueryAsync<PRONAT_Tecnico_DASH_OverviewDTO>(
      "dbo.PRONAT_Tecnico_DASH_Overview",
      parameters,
      commandType: CommandType.StoredProcedure);

                    return resultados.FirstOrDefault(); // O .ToList() si devuelve múltiples registros
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al leer productores por técnico");
                throw;
            }
        }

        public async Task<bool> PRONAT_UpdateTecnicoCultivoSecundario(PRONAT_TecnicoCultivoSecundarioDTO dto)
        {
            try
            {
                using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
                await connection.OpenAsync();

                var parameters = new DynamicParameters();
                parameters.Add("@iCveRegistro", dto.iCveRegistro);
                parameters.Add("@iCveTecnico", dto.iCveTecnico);
                parameters.Add("@iCveCategoriaCultivo", dto.iCveCategoriaCultivo);
                parameters.Add("@iCveCultivoSistema", dto.iCveCultivoSistema);
                parameters.Add("@iCveUsuarioUltimaActualizacion", dto.iCveUsuarioUltimaActualizacion);

                var result = await connection.ExecuteAsync(
                    "dbo.PRONAT_UpdateTecnicoCultivoSecundario",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return result > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en PRONAT_UpdateTecnicoCultivoSecundario", ex);
            }
        }

        public async Task<bool> PRONAT_UpdateTecnicoEntidadMunicipioSecundario(PRONAT_TecnicoEntidadMunicipioSecundarioDTO dto)
        {
            try
            {
                using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
                await connection.OpenAsync();

                var parameters = new DynamicParameters();
                parameters.Add("@iCveRegistro", dto.iCveRegistro);
                parameters.Add("@iCveTecnico", dto.iCveTecnico);
                parameters.Add("@iCveEntidad", dto.iCveEntidadFederativa);
                parameters.Add("@iCveMunicipio", dto.iCveMunicipio);
                parameters.Add("@iCveUsuarioUltimaActualizacion", dto.iCveUsuarioUltimaActualizacion);

                var result = await connection.ExecuteAsync(
                    "dbo.PRONAT_UpdateTecnicoEntidadMunicipioSecundario",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return result > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error en PRONAT_UpdateTecnicoEntidadMunicipioSecundario", ex);
            }
        }

        public async Task<bool> PRONAT_ValidarTecnico(PRONAT_TecnicoDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iCveTecnico", item.iCveTecnico);
                    parameters.Add("@iCveUsuarioUltimaActualizacion", item.iCveUsuarioUltimaActualizacion);

                    await connection.ExecuteAsync(
                        "dbo.PRONAT_ValidarTecnico",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    return true;
                }
            }
            catch (Exception ex)
            {
                // Log error
                throw;
            }
        }

        public async Task<bool> PRONAT_VerificarProductor(PRONAT_ProductorDTO item)
        {
            bool resultado = false;
            using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await connection.OpenAsync();

                var parameters = new DynamicParameters();
                parameters.Add("@iCveProductor", item.iCveProductor);
                parameters.Add("@iCveUsuarioUltimaActualizacion", item.iCveUsuarioUltimaActualizacion);

                await connection.ExecuteAsync(
                    "dbo.PRONAT_VerificarProductor",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                resultado=true;
            }
            return resultado;
        }
        public async Task<List<SP_PRONAT_ProductoresConAsignacion_DetalleDTO>?> SP_PRONAT_ProductoresConAsignacion_Detalle(PRONAT_TecnicoDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    if (item.iCveTecnico.HasValue)
                        parameters.Add("@iCveTecnico", item.iCveTecnico);

                    if (item.iCveEntidadFederativa.HasValue)
                        parameters.Add("@iCveEntidadFederativa", item.iCveEntidadFederativa);

                    // Pasa los parámetros al método QueryAsync
                    var respuesta = await connection.QueryAsync<SP_PRONAT_ProductoresConAsignacion_DetalleDTO>(
                        "dbo.SP_PRONAT_ProductoresConAsignacion_Detalle",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    // Mapear a DTO
                    var resultados = respuesta.ToList();

                    return resultados;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al leer productores por técnico");
                throw;
            }
        }

        public async Task<SP_PRONAT_ProductoresConAsignacion_ResumenDTO?> SP_PRONAT_ProductoresConAsignacion_Resumen(PRONAT_TecnicoDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Asegúrate de que el parámetro tenga el nombre exacto que espera el SP
                    if (item.iCveTecnico.HasValue)
                        parameters.Add("@iCveTecnico", item.iCveTecnico);

                    if (item.iCveEntidadFederativa.HasValue)
                        parameters.Add("@iCveEntidadFederativa", item.iCveEntidadFederativa);

                    // Pasa los parámetros al método QueryAsync
                    var respuesta = await connection.QueryAsync<SP_PRONAT_ProductoresConAsignacion_ResumenDTO>(
                        "dbo.SP_PRONAT_ProductoresConAsignacion_Resumen",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    var resultadoUnico = respuesta.FirstOrDefault(); // ⬅️ Tomar el único resultado

                    return resultadoUnico;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al leer productores por técnico");
                throw;
            }
        }

        public async Task<List<SP_PRONAT_ProductoresConVerificacion_DetalleDTO>?> SP_PRONAT_ProductoresConVerificacion_Detalle(PRONAT_TecnicoDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    if (item.iCveTecnico.HasValue)
                        parameters.Add("@iCveTecnico", item.iCveTecnico);

                    if (item.iCveEntidadFederativa.HasValue)
                        parameters.Add("@iCveEntidadFederativa", item.iCveEntidadFederativa);

                    // Pasa los parámetros al método QueryAsync
                    var respuesta = await connection.QueryAsync<SP_PRONAT_ProductoresConVerificacion_DetalleDTO>(
                        "dbo.SP_PRONAT_ProductoresConVerificacion_Detalle",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    // Mapear a DTO
                    var resultados = respuesta.ToList();

                    return resultados;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al leer productores por técnico");
                throw;
            }
        }

        public async Task<SP_PRONAT_ProductoresConVerificacion_ResumenDTO?> SP_PRONAT_ProductoresConVerificacion_Resumen(PRONAT_TecnicoDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Asegúrate de que el parámetro tenga el nombre exacto que espera el SP
                    if (item.iCveTecnico.HasValue)
                        parameters.Add("@iCveTecnico", item.iCveTecnico);

                    if (item.iCveEntidadFederativa.HasValue)
                        parameters.Add("@iCveEntidadFederativa", item.iCveEntidadFederativa);

                    // Pasa los parámetros al método QueryAsync
                    var respuesta = await connection.QueryAsync<SP_PRONAT_ProductoresConVerificacion_ResumenDTO>(
                        "dbo.SP_PRONAT_ProductoresConVerificacion_Resumen",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    var resultadoUnico = respuesta.FirstOrDefault(); // ⬅️ Tomar el único resultado

                    return resultadoUnico;
                }
            }
            catch (Exception ex)
            {
                // Considera registrar el error antes de relanzar la excepción
                // _logger.LogError(ex, "Error al leer productores por técnico");
                throw;
            }
        }


        public async Task<List<PRONAT_ReporteProductorDTO>?> Leer_PRONAT_ReporteProductor()
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var resultados = await connection.QueryAsync<PRONAT_ReporteProductorDTO>(
                        "dbo.Leer_PRONAT_ReporteProductor",
                        commandType: CommandType.StoredProcedure);

                    return resultados.ToList();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        // ✅ NUEVOS MÉTODOS
        public async Task<ValidarTecnicoConDatosDTO?> PRONAT_ValidarTecnicoConDatos(int iCveTecnico)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@iCveTecnico", iCveTecnico);

                    var resultado = await connection.QueryFirstOrDefaultAsync<ValidarTecnicoConDatosDTO>(
                        "dbo.SP_PRONAT_ValidarTecnicoConDatos",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    return resultado;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<bool> PRONAT_ReactivarAsignacionInstrumento(ReactivarAsignacionDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@iCveInstrumentoAsignacion", item.iCveInstrumentoAsignacion);
                    parameters.Add("@iCveUsuarioUltimaActualizacion", item.iCveUsuarioUltimaActualizacion);
                    parameters.Add("@iCveRolUsuario", item.iCveRolUsuario);

                    await connection.ExecuteAsync(
                        "dbo.PRONAT_ReactivarAsignacionInstrumento",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    return true;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}