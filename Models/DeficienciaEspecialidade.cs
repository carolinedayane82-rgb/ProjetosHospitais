using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class DeficienciaEspecialidade
{
    public int IdDeficienciaEspecialidade { get; set; }

    public int? IdDeficiencia { get; set; }

    public int? IdEspecialidade { get; set; }

    public virtual Deficiencium? IdDeficienciaNavigation { get; set; }
}
