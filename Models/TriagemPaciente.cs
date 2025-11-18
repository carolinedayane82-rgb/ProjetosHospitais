using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class TriagemPaciente
{
    public int IdTriagem { get; set; }

    public string? Informacoes { get; set; }

    public string? Opcoes { get; set; }

    public int? IdPaciente { get; set; }

    public int? IdHospital { get; set; }

    public virtual Hospital? IdHospitalNavigation { get; set; }

    public virtual Paciente? IdPacienteNavigation { get; set; }
}
