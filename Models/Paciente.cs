using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Paciente
{
    public int IdPaciente { get; set; }

    public string? Cpf { get; set; }

    public string? Nome { get; set; }

    public string? Fone1 { get; set; }

    public string? Fone2 { get; set; }

    public string? Endereco { get; set; }

    public string? Cidade { get; set; }

    public string? Estado { get; set; }

    public virtual ICollection<TriagemPaciente> TriagemPacientes { get; set; } = new List<TriagemPaciente>();
}
