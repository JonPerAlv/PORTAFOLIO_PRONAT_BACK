namespace PRONAT.DTO
{
    /// <summary>
    /// DTO para respuesta paginada
    /// </summary>
    /// <typeparam name="T">Tipo de datos</typeparam>
    public class PaginacionResponseDTO<T>
    {
        /// <summary>
        /// Lista de datos de la página actual
        /// </summary>
        public List<T> Data { get; set; } = new List<T>();

        /// <summary>
        /// Número de página actual
        /// </summary>
        public int PageNumber { get; set; }

        /// <summary>
        /// Tamaño de página
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// Total de registros
        /// </summary>
        public int TotalRecords { get; set; }

        /// <summary>
        /// Total de páginas
        /// </summary>
        public int TotalPages { get; set; }

        /// <summary>
        /// ¿Tiene página anterior?
        /// </summary>
        public bool HasPreviousPage { get; set; }

        /// <summary>
        /// ¿Tiene página siguiente?
        /// </summary>
        public bool HasNextPage { get; set; }
    }
}
