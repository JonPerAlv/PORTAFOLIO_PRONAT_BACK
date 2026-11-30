using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class CambioPRONATTecnicoDTO
{
    public PRONAT_TecnicoDTO? tecnicoOrigen { get; set; }

    public PRONAT_TecnicoDTO? tecnicodestino { get; set; }

    public int? iCveProductor { get; set; }
    public int iCveUsuarioRegistro { get; set; }

}
