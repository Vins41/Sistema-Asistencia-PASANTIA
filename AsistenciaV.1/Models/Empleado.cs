using System;
using System.Collections.Generic;

namespace AsistenciaV._1.Models;

public partial class Empleado
{
    public string Dni { get; set; } = null!;

    public string? Nombre { get; set; }

    public string? Apellido { get; set; }

    public string? OtrosDatos { get; set; }

    public virtual ICollection<RegistroEntrada> RegistroEntrada { get; set; } = new List<RegistroEntrada>();

    public virtual ICollection<RegistroSalida> RegistroSalida { get; set; } = new List<RegistroSalida>();
}
