using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PRONAT.BLL.Servicios;
using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DAL.DBContext;
using PRONAT.DAL.Repositorios;
using PRONAT.DAL.Repositorios.Contrato;
using PRONAT.Utility;

namespace PRONAT.IOC
{
    public static class Dependencia
    {
        public static void InyectarDependencias(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<admin_PRONATContext>(options =>
            {
                //options.UseSqlServer(configuration.GetConnectionString("cadenaSQL"));
                options.UseSqlServer(ConnectionUtils.GetConnStr());

            });

            services.AddTransient(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddAutoMapper(typeof(AutoMapperProfile));

            services.AddScoped<IUsuariosRepository, UsuariosRepository>();
            services.AddScoped<IUnidadesRepository, UnidadesRepository>();
            services.AddScoped<IMIG_Repository, MIG_Repository>();
            services.AddScoped<IPRONAT_Repository, PRONAT_Repository>();
            services.AddScoped<IDASH_Repository, DASH_Repository>();
            services.AddScoped<IInstrumentoRepository, InstrumentoRepository>();
            services.AddScoped<IProductores_Repository, Productores_Repository>();
            services.AddScoped<IECAS_Repository, ECAS_Repository>();
            services.AddScoped<IReportesRepository, Reportes_Repository>();
            services.AddScoped<IMigracionesRepository, MigracionesRepository>();



            services.AddScoped<IArchivosService, ArchivosService>();
            services.AddScoped<IUsuarioService, UsuarioService>();
            services.AddScoped<ICatalogosService, CatalogosService>();
            services.AddScoped<IUnidadesService, UnidadesService>();
            services.AddScoped<IPRONATService, PRONATService>();
            
            // Servicios especializados de PRONAT
            services.AddScoped<ITecnicosService, TecnicosService>();
            services.AddScoped<IProductoresService, ProductoresService>();
            services.AddScoped<IPrediosService, PrediosService>();
            services.AddScoped<IProgramasService, ProgramasService>();
            services.AddScoped<IReportesService, ReportesService>();
            
            services.AddScoped<IMIGService, MIGService>();
            services.AddScoped<IDASHService, DASHService>();
            services.AddScoped<IInstrumentoService, InstrumentoService>();
            services.AddScoped<IECASService, ECASService>();
            services.AddScoped<IAdminService, AdminService>();
            
            // Repositorio y servicio de diagnóstico
            services.AddScoped<IDiagnosticoRepository, DiagnosticoRepository>();
            services.AddScoped<IDiagnosticoService, DiagnosticoServiceOptimizado>();

            // Repositorio y servicio de migraciones
            services.AddScoped<IMigracionesService, MigracionesService>();

            services.AddMvcCore(options =>
            {
                options.Filters.Add<ExceptionFilter>(); // Agrega el filtro de excepciones personalizado
            })
                .SetCompatibilityVersion(CompatibilityVersion.Version_2_0);
        }
    }
}