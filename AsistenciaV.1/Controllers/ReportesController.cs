using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AsistenciaV._1.Models;

namespace AsistenciaV._1.Controllers
{
    public class ReportesController : Controller
    {
        private readonly AsistenciaContext _context;

        public ReportesController(AsistenciaContext context)
        {
            _context = context;
        }

        // Método para exportar a Excel con filtros de mes y año
        public async Task<IActionResult> ExportarExcel(int? mes, int? anio)
        {
            int filtroMes = mes ?? DateTime.Now.Month;
            int filtroAnio = anio ?? DateTime.Now.Year;

            // Usamos AsNoTracking para que la base de datos no mantenga objetos pesados en memoria
            var entradas = await _context.RegistroEntradas
                .Include(e => e.DniEmpleadoNavigation)
                .Where(e => e.Fecha.HasValue && e.Fecha.Value.Month == filtroMes && e.Fecha.Value.Year == filtroAnio)
                .AsNoTracking()
                .ToListAsync();

            if (entradas == null || !entradas.Any())
            {
                return Content($"<script>alert('No hay registros para {filtroMes}/{filtroAnio}'); window.location.href='/Empleadoes/Index';</script>", "text/html");
            }

            var salidas = await _context.RegistroSalidas
                .Where(s => s.Fecha.HasValue && s.Fecha.Value.Month == filtroMes && s.Fecha.Value.Year == filtroAnio)
                .AsNoTracking()
                .ToListAsync();

            // Creamos el contenido en una variable temporal
            byte[] fileContents;

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Asistencia");

                // Encabezados
                worksheet.Cell(1, 1).Value = "Empleado";
                worksheet.Cell(1, 2).Value = "DNI";
                worksheet.Cell(1, 3).Value = "Fecha";
                worksheet.Cell(1, 4).Value = "Hora Entrada";
                worksheet.Cell(1, 5).Value = "Hora Salida";

                var headerRange = worksheet.Range("A1:E1");
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.Gold;

                int currentRow = 2;
                foreach (var entrada in entradas)
                {
                    var salida = salidas.FirstOrDefault(s => s.DniEmpleado == entrada.DniEmpleado && s.Fecha == entrada.Fecha);

                    worksheet.Cell(currentRow, 1).Value = $"{entrada.DniEmpleadoNavigation?.Nombre} {entrada.DniEmpleadoNavigation?.Apellido}";
                    worksheet.Cell(currentRow, 2).Value = entrada.DniEmpleado;
                    worksheet.Cell(currentRow, 3).Value = entrada.Fecha?.ToString("dd/MM/yyyy") ?? "N/A";
                    worksheet.Cell(currentRow, 4).Value = entrada.HoraEntrada.ToString();
                    worksheet.Cell(currentRow, 5).Value = salida?.HoraSalida.ToString() ?? "Sin registro";
                    currentRow++;
                }

                worksheet.Columns().AdjustToContents();

                // Guardamos en memoria y cerramos todo antes de enviar el archivo
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    fileContents = stream.ToArray();
                }
            }

            // Al enviar el archivo así, el servidor tiene tiempo de "respirar"
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Reporte_{filtroMes}_{filtroAnio}.xlsx");
        }

    }
}