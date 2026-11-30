using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DAL.Repositorios.Contrato;
using PRONAT.DTO;
using PRONAT.Model;
using PRONAT.Utility;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PRONAT.BLL.Servicios
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IGenericRepository<MIG_Usuarios> _iMIG_Usuarios;
        private readonly IGenericRepository<V_MIG_RolPaginaPermisos> _iV_MIG_RolPaginaPermisos;
        private readonly IMapper _mapper;
        private readonly IGenericRepository<MIG_UsuariosAcceso> _mIG_UsuariosAccesoRepositorio;
        private readonly IUsuariosRepository _mIG_UsuariosRepositorio;

        private readonly IGenericRepository<V_UsuarioRolDetalle> _v_UsuarioRolDetalleRepositorio;

        public UsuarioService(
        IUsuariosRepository iUsuariosRepository,
        IGenericRepository<V_UsuarioRolDetalle> v_UsuarioRolDetalleRepositorio,
        IGenericRepository<MIG_UsuariosAcceso> mIG_UsuariosAccesoRepositorio,

        IGenericRepository<MIG_Usuarios> iMIG_Usuarios,
        IGenericRepository<V_MIG_RolPaginaPermisos> iV_MIG_RolPaginaPermisos,
        IMapper mapper)
        {
            _mIG_UsuariosRepositorio = iUsuariosRepository;
            _mIG_UsuariosAccesoRepositorio = mIG_UsuariosAccesoRepositorio;
            _v_UsuarioRolDetalleRepositorio = v_UsuarioRolDetalleRepositorio;
            _iV_MIG_RolPaginaPermisos = iV_MIG_RolPaginaPermisos;
            _iMIG_Usuarios = iMIG_Usuarios;

            _mapper = mapper;
        }

        public async Task<bool> _Acceso_Registro(int iCveUsuario)
        {
            await _mIG_UsuariosRepositorio._Acceso_Registro(iCveUsuario);
            return true;
        }

        public async Task<MIG_UsuariosAccesoDTO> _IniciarSesion(MIG_UsuariosLoginDTO modelo, IConfiguration _config)

        {
            DateTime fechaActual = DateTime.Now;
            DateTime fechaLimite = fechaActual;//await this._mIG_UsuariosRepositorio.LeerFechaLimiteDRAKKAR();

            if (fechaActual <= fechaLimite)
            {
                string sPass = Encrypt.GetSHA256(modelo.cPassword);

                var User = await _v_UsuarioRolDetalleRepositorio.Obtener(u =>
                     u.cUsuario == modelo.cUsuario &&
                     u.cPassword == sPass);

                if (User == null)
                {
                    throw new TaskCanceledException("Usuario o contraseña incorrecto, revisar que esté en mayúsculas o minúsculas según corresponda.");
                }



                if (User.iCveEstatus == 2)
                {
                    throw new TaskCanceledException("Usuario Inactivo por no utilizarse en más de 1 mes, solicitar reactivación a Soporte Técnico");
                }

                if (User.iCveEstatus == 3 || User.iCveEstatus==0)
                {
                    throw new TaskCanceledException("Usuario deshabilitado, solicitar reactivación a Soporte Técnico");
                }

                var acceso0 = await _mIG_UsuariosAccesoRepositorio.Obtener(u => u.iCveUsuario == User.iCveUsuario);

                if (acceso0 == null)
                {
                    await _mIG_UsuariosRepositorio._Acceso_Registro(User.iCveUsuario);
                }
                else
                {
                    if (Funciones.DiferenciaDiasHoy((DateTime)acceso0.dFechaUltimoAcceso) >= 60)
                    {
                        var usuario = await _mIG_UsuariosRepositorio.Obtener(u => u.iCveUsuario == User.iCveUsuario);

                        if (usuario != null)
                        {
                            usuario.iCveEstatus = 3;
                            await _mIG_UsuariosRepositorio.Editar(usuario);
                            throw new TaskCanceledException("Usuario inhabilitado por falta de uso");
                        }
                        else
                        {
                            throw new TaskCanceledException("Usuario no encontrado.");
                        }
                    }
                    else
                    {
                        await _mIG_UsuariosRepositorio._Acceso_Registro(User.iCveUsuario);
                    }
                }

                var resultado = _mapper.Map<MIG_UsuariosAccesoDTO>(User);
                resultado.Token = GenerarToken(User, _config);
                resultado.dFechaUltimoAcceso = DateTime.Now;

                return resultado;
            }
            else
            {
                throw new TaskCanceledException("Error C8$");
            }
        }

        public async Task<bool> _Registro(V_UsuarioRolDetalleDTO modelo)
        {
            await _mIG_UsuariosRepositorio._Registro(_mapper.Map<V_UsuarioRolDetalleDTO>(modelo));
            return true;
        }

        public async Task<MIG_UsuariosAccesoDTO> _RenewToken(MIG_UsuariosAccesoDTO modelo, IConfiguration _config)
        {
            var User = await _v_UsuarioRolDetalleRepositorio.Obtener(u => u.iCveUsuario == modelo.iCveUsuario);

            var resultado = _mapper.Map<MIG_UsuariosAccesoDTO>(User);
            resultado.Token = GenerarToken(User, _config);

            return resultado;
        }

        public async Task<V_UsuarioRolDetalleDTO> Detalle(int iCveUsuario)
        {
            var queryUsuario = await _v_UsuarioRolDetalleRepositorio.Consultar();
            var listaUsuarios = queryUsuario.FirstOrDefault(u => u.iCveUsuario == iCveUsuario);
            return _mapper.Map<V_UsuarioRolDetalleDTO>(listaUsuarios);
        }

        public async Task<bool> Editar(MIG_UsuariosDTO modelo)
        {
            var usuarioModelo = _mapper.Map<MIG_Usuarios>(modelo);
            var usuarioEncontrado = await _mIG_UsuariosRepositorio.Obtener(u => u.iCveUsuario == usuarioModelo.iCveUsuario);

            if (usuarioEncontrado == null)
                throw new TaskCanceledException("El usuario no existe");

            string sPass = Encrypt.GetSHA256(modelo.cPassword);

            usuarioEncontrado.iCveEstatus = usuarioModelo.iCveEstatus;
            usuarioEncontrado.iCveRol = usuarioModelo.iCveRol;
            usuarioEncontrado.iCveEntidadFederativa = usuarioModelo.iCveEntidadFederativa;
            usuarioEncontrado.cUsuario = usuarioModelo.cUsuario;
            usuarioEncontrado.cPassword = sPass;
            usuarioEncontrado.cEmail = usuarioModelo.cEmail;
            usuarioEncontrado.dFechaUltimaActualizacion = DateTime.Now;

            bool respuesta = await _mIG_UsuariosRepositorio.Editar(usuarioEncontrado);

            if (!respuesta)
                throw new TaskCanceledException("No se pudo editar");

            return respuesta;
        }

        public async Task<bool> Editar_HabilitarUsuarioGuarderia2MIG(MIG_UsuariosDTO item)
        {
            bool resultado = false;
            resultado = await _mIG_UsuariosRepositorio.Editar_HabilitarUsuarioGuarderia2MIG(item);
            return resultado;
        }

        public async Task<bool> Editar_RestartUsuarioPass(MIG_UsuariosDTO item)
        {
            var usuarioModelo = _mapper.Map<MIG_Usuarios>(item);
            var usuarioEncontrado = await _mIG_UsuariosRepositorio.Obtener(u => u.iCveUsuario == usuarioModelo.iCveUsuario);

            if (usuarioEncontrado == null)
                throw new TaskCanceledException("El usuario no existe");

            string sPass = Encrypt.GetSHA256(item.cUsuario);

            usuarioEncontrado.cPassword = sPass;
            usuarioEncontrado.dFechaUltimaActualizacion = DateTime.Now;

            bool respuesta = await _mIG_UsuariosRepositorio.Editar(usuarioEncontrado);

            if (!respuesta)
                throw new TaskCanceledException("No se pudo editar");

            return respuesta;
        }

        //public string? GenerarToken(V_UsuarioRolDetalle user, IConfiguration _config)
        //{
        //    // Obtener la clave de seguridad desde la configuración
        //    var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
        //    var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        //    // Crear una lista de claims
        //    var claims = new List<Claim>
        //{
        //    new Claim(ClaimTypes.NameIdentifier, user.iCveUsuario.ToString()),
        //    new Claim(ClaimTypes.Name, user.cUsuario.ToString())
        //};

        //    // Crear el token
        //    var tokenDescriptor = new JwtSecurityToken(
        //        issuer: _config["Jwt:Issuer"],
        //        audience: _config["Jwt:Issuer"],
        //        claims: claims,
        //        expires: DateTime.Now.AddMinutes(120),
        //        signingCredentials: credentials);

        //    // Escribir el token
        //    var token = new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);

        //    return token;
        //}

        public string GenerarToken(V_UsuarioRolDetalle user, IConfiguration _config)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            if (_config == null)
                throw new ArgumentNullException(nameof(_config));

            // Validar configuración JWT
            var jwtKey = _config["Jwt:Key"];
            var jwtIssuer = _config["Jwt:Issuer"];
            var jwtAudience = _config["Jwt:Audience"];
            var jwtExpireMinutes = _config["Jwt:ExpireMinutes"];

            if (string.IsNullOrEmpty(jwtKey) ||
                string.IsNullOrEmpty(jwtIssuer) ||
                string.IsNullOrEmpty(jwtAudience) ||
                string.IsNullOrEmpty(jwtExpireMinutes))
            {
                throw new ApplicationException("Configuración JWT incompleta en appsettings.json");
            }

            // Configurar clave y credenciales
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            // Crear claims (información del usuario)
            var claims = new[]
            {
          new Claim(JwtRegisteredClaimNames.Sub, user.cUsuario),
    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
    new Claim(ClaimTypes.NameIdentifier, user.iCveUsuario.ToString()), // Mejor estándar
    new Claim("cDescEntidadFederativa", user.cDescEntidadFederativa?.Trim() ?? "N/A"),
    new Claim(ClaimTypes.Role, user.cDescRol ?? "Usuario"),
    // Agrega más claims si es necesario    // Agregar más claims según necesidades
    };

            // Crear el token
            var token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtAudience,
                claims: claims,
                expires: DateTime.Now.AddMinutes(Convert.ToDouble(jwtExpireMinutes)),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<List<V_MIG_RolPaginaPermisosDTO>> LeerRolPermisos(int iCveRol)
        {
            var res = await _iV_MIG_RolPaginaPermisos.Consultar(u =>
                    u.iCveRol == iCveRol &&
                    u.iCveEstatusRol == 1 &&
                    u.bActivoHerramienta == true &&
                    u.bActivoPagina == true);

            var resultado = _mapper.Map<List<V_MIG_RolPaginaPermisosDTO>>(res);
            return resultado;
        }

        public async Task<List<MIG_UsuariosListaDTO>> ListaUsuarios(MIG_UsuariosListaDTO filtro)
        {
            var respuesta = await _mIG_UsuariosRepositorio.ListaUsuarios(filtro);
            return _mapper.Map<List<MIG_UsuariosListaDTO>>(respuesta);
        }

        public async Task<bool> RestartUsuariosPass()
        {
            bool resultado = false;
            try
            {
                var listUsuarios = await _iMIG_Usuarios.Consultar();
                var lista = listUsuarios.ToList();
                foreach (var item in lista)
                {
                    if (item.cPassword != null)
                    {
                        if (item.cPassword.Length < 20)
                        {
                            var sPass = Encrypt.GetSHA256(item.cPassword);
                            item.cPassword = sPass;
                            var cambio = await _iMIG_Usuarios.Editar(item);
                        }
                    }
                }
                resultado = true;
            }
            catch (Exception e)
            {
            }
            return resultado;
        }

        public async Task<bool> ValidarToken(string token, IConfiguration config)
        {
            try
            {
                return JWT.validarToken(token, config);
            }
            catch
            {
                throw;
            }
            return false;
        }

        public async Task<bool> cambiarPassword(CambioPasswordDTO modelo)
        {
            var usuarioModelo = _mapper.Map<MIG_Usuarios>(modelo);
            string sPass2 = Encrypt.GetSHA256(modelo.cPasswordActual);

            var usuarioEncontrado = await _mIG_UsuariosRepositorio.Obtener(u => u.iCveUsuario == usuarioModelo.iCveUsuario && u.cPassword == sPass2);

            if (usuarioEncontrado == null)
                throw new TaskCanceledException("La contraseña actual es incorrecta");

            string sPass = Encrypt.GetSHA256(modelo.cPasswordNuevo);

            usuarioEncontrado.cPassword = sPass;
            usuarioEncontrado.dFechaUltimaActualizacion = DateTime.Now;

            bool respuesta = await _mIG_UsuariosRepositorio.Editar(usuarioEncontrado);

            if (!respuesta)
                throw new TaskCanceledException("No se pudo cambiar la contraseña");

            return respuesta;
        }

        public async Task<bool> MIG_Usuario_EditarEmail(MIG_UsuariosDTO item)
        {
            var usuarioEncontrado = await _mIG_UsuariosRepositorio.Obtener(u => u.iCveUsuario == item.iCveUsuario);

            if (usuarioEncontrado == null)
                throw new TaskCanceledException("El usuario no existe");

            usuarioEncontrado.cEmail = item.cEmail;
            usuarioEncontrado.dFechaUltimaActualizacion = DateTime.Now;

            bool respuesta = await _mIG_UsuariosRepositorio.Editar(usuarioEncontrado);

            if (!respuesta)
                throw new TaskCanceledException("No se pudo editar email");

            return respuesta;
        }

        public async Task<List<PRONAT_LeerListaUsuariosDTO>?> PRONAT_LeerListaUsuarios(int? iCveEntidadFederativa)
        {
            var respuesta = await _mIG_UsuariosRepositorio.PRONAT_LeerListaUsuarios(iCveEntidadFederativa);
            return _mapper.Map<List<PRONAT_LeerListaUsuariosDTO>>(respuesta);
        }

        public async Task<bool> PRONAT_RestaurarPassword(PRONAT_LeerListaUsuariosDTO item)
        {
            bool resultado = false;
            try
            {
                var usuario = await _iMIG_Usuarios.Obtener(f => f.iCveUsuario == item.iCveUsuario);

                if (usuario != null)
                {
                    if (usuario.iCveTecnico != null)
                    {
                        usuario.cPassword = Encrypt.GetSHA256(item.cCURP);
                    }
                    else
                    {
                        usuario.cPassword = Encrypt.GetSHA256(item.cUsuario);
                    }
                }

                var cambio = await _iMIG_Usuarios.Editar(usuario);

                resultado = true;
            }
            catch (Exception e)
            {
            }
            return resultado;
        }


        public async Task<bool> PRONAT_RestaurarUsuarioEstatus(PRONAT_LeerListaUsuariosDTO item)
        {
            
                return  await _mIG_UsuariosRepositorio.PRONAT_RestaurarUsuarioEstatus(item.iCveUsuario);

              
        }
    }
}