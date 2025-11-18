using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Hospital
{
    public int IdHospital { get; set; }

    public string? Nome { get; set; }

    public string? Endereco { get; set; }

    public string? Cidade { get; set; }

    public string? Estado { get; set; }

    public virtual ICollection<EspecialidadesHospital> EspecialidadesHospitals { get; set; } = new List<EspecialidadesHospital>();

    public virtual ICollection<TriagemPaciente> TriagemPacientes { get; set; } = new List<TriagemPaciente>();
}
