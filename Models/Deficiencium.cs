using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Deficiencium
{
    public int IdDeficiencia { get; set; }

    public int? Grau { get; set; }

    public string? Nome { get; set; }

    public string? Codigos { get; set; }

    public int? IdTipoDeficiencia { get; set; }

    public virtual ICollection<DeficienciaEspecialidade> DeficienciaEspecialidades { get; set; } = new List<DeficienciaEspecialidade>();

    public virtual ICollection<EspecialidadesHospital> EspecialidadesHospitals { get; set; } = new List<EspecialidadesHospital>();

    public virtual TipoDeficiencium? IdTipoDeficienciaNavigation { get; set; }
}
