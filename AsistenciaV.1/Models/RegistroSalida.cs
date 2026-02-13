using System;
using System.Collections.Generic;

namespace AsistenciaV._1.Models;

public partial class RegistroSalida
{
    public int Id { get; set; }

    public string? DniEmpleado { get; set; }

    public DateOnly? Fecha { get; set; }

    public TimeOnly? HoraSalida { get; set; }

    public virtual Empleado? DniEmpleadoNavigation { get; set; }
}
