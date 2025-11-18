using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class EspecialidadesHospital
{
    public int IdEspecialidadeHospital { get; set; }

    public int? IdHospital { get; set; }

    public int? IdDeficiencia { get; set; }

    public virtual Deficiencium? IdDeficienciaNavigation { get; set; }

    public virtual Hospital? IdHospitalNavigation { get; set; }
}
