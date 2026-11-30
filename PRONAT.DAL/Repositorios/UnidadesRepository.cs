using AutoMapper;
using Dapper;
using Microsoft.Data.SqlClient;
using PRONAT.DAL.DBContext;
using PRONAT.DAL.Repositorios.Contrato;
using PRONAT.DTO;
using PRONAT.Model;
using PRONAT.Utility;
using System.Data;

namespace PRONAT.DAL.Repositorios
{
    public class UnidadesRepository : IUnidadesRepository
    {
        private static string _connectionString => ConnectionUtils.GetConnStr();

        private readonly IMapper _mapper;

        public UnidadesRepository(admin_PRONATContext dbContext, IMapper mapper)
        {
            _mapper = mapper;
        }



    }
}