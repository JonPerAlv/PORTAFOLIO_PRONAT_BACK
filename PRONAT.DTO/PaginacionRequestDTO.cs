namespace PRONAT.DTO
{
    /// <summary>
    /// DTO para paginación server-side
    /// </summary>
    public class PaginacionRequestDTO
    {
        /// <summary>
        /// Número de página (basado en 1)
        /// </summary>
        public int PageNumber { get; set; } = 1;

        /// <summary>
        /// Tamaño de página
        /// </summary>
        public int PageSize { get; set; } = 50;

        /// <summary>
        /// Campo para ordenar
        /// </summary>
        public string? SortBy { get; set; }

        /// <summary>
        /// Dirección del ordenamiento (ASC/DESC)
        /// </summary>
        public string? SortDirection { get; set; } = "ASC";

        /// <summary>
        /// Filtro de búsqueda
        /// </summary>
        public string? SearchTerm { get; set; }

        /// <summary>
        /// Filtro de problemas (separado por comas): SinECA,SinTecnico,SinPredio,MultiplesECAs,MultiplesTecnicos,ECANoCoincide
        /// </summary>
        public string? FiltroProblemas { get; set; }
    }
}
