using System;
using System.Collections.Generic;

namespace AsistenciaV._1.Models;

public partial class VistaAsistencium
{
    public string DniEmpleado { get; set; } = null!;

    public string? Nombre { get; set; }

    public string? Apellido { get; set; }

    public DateOnly? FechaEntrada { get; set; }

    public TimeOnly? HoraEntrada { get; set; }

    public TimeOnly? HoraSalida { get; set; }
}
