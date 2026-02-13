using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace AsistenciaV._1.Models;

public partial class AsistenciaContext : DbContext
{
    public AsistenciaContext()
    {
    }

    public AsistenciaContext(DbContextOptions<AsistenciaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Empleado> Empleados { get; set; }

    public virtual DbSet<RegistroEntrada> RegistroEntradas { get; set; }

    public virtual DbSet<RegistroSalida> RegistroSalidas { get; set; }

    public virtual DbSet<VistaAsistencium> VistaAsistencia { get; set; }

   /* protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("server=LAPTOP-9CPAQOKH\\SQLEXPRESS01;database=ASISTENCIA;Trusted_Connection=True; TrustServerCertificate=True; Encrypt=false;");
    */

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Empleado>(entity =>
        {
            entity.HasKey(e => e.Dni).HasName("PK__empleado__D87608A60453CF9C");

            entity.ToTable("empleados");

            entity.Property(e => e.Dni)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("dni");
            entity.Property(e => e.Apellido)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("apellido");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombre");
            entity.Property(e => e.OtrosDatos)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("otros_datos");
        });

        modelBuilder.Entity<RegistroEntrada>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__registro__3213E83F8518A350");

            entity.ToTable("registro_entradas");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DniEmpleado)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("dni_empleado");
            entity.Property(e => e.Fecha)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha");
            entity.Property(e => e.HoraEntrada)
                .HasDefaultValueSql("(CONVERT([time],getdate()))")
                .HasColumnName("hora_entrada");

            entity.HasOne(d => d.DniEmpleadoNavigation).WithMany(p => p.RegistroEntrada)
                .HasForeignKey(d => d.DniEmpleado)
                .HasConstraintName("FK__registro___dni_e__4D94879B");
        });

        modelBuilder.Entity<RegistroSalida>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__registro__3213E83FE60A953E");

            entity.ToTable("registro_salidas");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DniEmpleado)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("dni_empleado");
            entity.Property(e => e.Fecha)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha");
            entity.Property(e => e.HoraSalida)
                .HasDefaultValueSql("(CONVERT([time],getdate()))")
                .HasColumnName("hora_salida");

            entity.HasOne(d => d.DniEmpleadoNavigation).WithMany(p => p.RegistroSalida)
                .HasForeignKey(d => d.DniEmpleado)
                .HasConstraintName("FK__registro___dni_e__52593CB8");
        });

        modelBuilder.Entity<VistaAsistencium>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vista_asistencia");

            entity.Property(e => e.Apellido)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DniEmpleado)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("DNI_Empleado");
            entity.Property(e => e.FechaEntrada).HasColumnName("Fecha_Entrada");
            entity.Property(e => e.HoraEntrada).HasColumnName("Hora_Entrada");
            entity.Property(e => e.HoraSalida).HasColumnName("Hora_Salida");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
