using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class TipoDeficiencium
{
    public int IdTipoDeficiencia { get; set; }

    public string Tipo { get; set; } = null!;

    public virtual ICollection<Deficiencium> Deficiencia { get; set; } = new List<Deficiencium>();
}
