using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatProductoDTO
{
    public int iIdProducto { get; set; }

    public string cDescProducto { get; set; } = null!;

    public bool bActivo { get; set; }
}
