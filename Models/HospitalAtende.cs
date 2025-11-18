using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class HospitalAtende
{
    public int? IdHospital { get; set; }

    public string? NivelAtendimento { get; set; }

    public virtual Hospital? IdHospitalNavigation { get; set; }
}
