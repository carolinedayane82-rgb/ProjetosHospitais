using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using hospital.Models;

namespace hospital.Contexts;

public partial class HospitaisContext : DbContext
{
    public HospitaisContext()
    {
    }

    public HospitaisContext(DbContextOptions<HospitaisContext> options)
        : base(options)
    {
    }

    public virtual DbSet<DeficienciaEspecialidade> DeficienciaEspecialidades { get; set; }

    public virtual DbSet<Deficiencium> Deficiencia { get; set; }

    public virtual DbSet<EspecialidadesHospital> EspecialidadesHospitals { get; set; }

    public virtual DbSet<Hospital> Hospitals { get; set; }

    public virtual DbSet<HospitalAtende> HospitalAtendes { get; set; }

    public virtual DbSet<Paciente> Pacientes { get; set; }

    public virtual DbSet<TipoDeficiencium> TipoDeficiencia { get; set; }

    public virtual DbSet<TriagemPaciente> TriagemPacientes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=hospitais;Integrated Security=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DeficienciaEspecialidade>(entity =>
        {
            entity.HasKey(e => e.IdDeficienciaEspecialidade).HasName("PK__Deficien__D3634A205A1F8056");

            entity.ToTable("DeficienciaEspecialidade");

            entity.Property(e => e.IdDeficienciaEspecialidade)
                .ValueGeneratedNever()
                .HasColumnName("idDeficienciaEspecialidade");
            entity.Property(e => e.IdDeficiencia).HasColumnName("idDeficiencia");
            entity.Property(e => e.IdEspecialidade).HasColumnName("idEspecialidade");

            entity.HasOne(d => d.IdDeficienciaNavigation).WithMany(p => p.DeficienciaEspecialidades)
                .HasForeignKey(d => d.IdDeficiencia)
                .HasConstraintName("FK__Deficienc__idDef__47DBAE45");
        });

        modelBuilder.Entity<Deficiencium>(entity =>
        {
            entity.HasKey(e => e.IdDeficiencia).HasName("PK__Deficien__A5FE572FC4578655");

            entity.Property(e => e.IdDeficiencia)
                .ValueGeneratedNever()
                .HasColumnName("idDeficiencia");
            entity.Property(e => e.Codigos)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.IdTipoDeficiencia).HasColumnName("idTipoDeficiencia");
            entity.Property(e => e.Nome)
                .HasMaxLength(40)
                .IsUnicode(false);

            entity.HasOne(d => d.IdTipoDeficienciaNavigation).WithMany(p => p.Deficiencia)
                .HasForeignKey(d => d.IdTipoDeficiencia)
                .HasConstraintName("FK__Deficienc__idTip__398D8EEE");
        });

        modelBuilder.Entity<EspecialidadesHospital>(entity =>
        {
            entity.HasKey(e => e.IdEspecialidadeHospital).HasName("PK__Especial__2761391EB24C32CF");

            entity.ToTable("EspecialidadesHospital");

            entity.Property(e => e.IdEspecialidadeHospital)
                .ValueGeneratedNever()
                .HasColumnName("idEspecialidadeHospital");
            entity.Property(e => e.IdDeficiencia).HasColumnName("idDeficiencia");
            entity.Property(e => e.IdHospital).HasColumnName("idHospital");

            entity.HasOne(d => d.IdDeficienciaNavigation).WithMany(p => p.EspecialidadesHospitals)
                .HasForeignKey(d => d.IdDeficiencia)
                .HasConstraintName("FK__Especiali__idDef__44FF419A");

            entity.HasOne(d => d.IdHospitalNavigation).WithMany(p => p.EspecialidadesHospitals)
                .HasForeignKey(d => d.IdHospital)
                .HasConstraintName("FK__Especiali__idHos__440B1D61");
        });

        modelBuilder.Entity<Hospital>(entity =>
        {
            entity.HasKey(e => e.IdHospital).HasName("PK__Hospital__AF70C2B21DA7503A");

            entity.ToTable("Hospital");

            entity.Property(e => e.IdHospital)
                .ValueGeneratedNever()
                .HasColumnName("idHospital");
            entity.Property(e => e.Cidade)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.Endereco)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.Estado)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(40)
                .IsUnicode(false);
        });

        modelBuilder.Entity<HospitalAtende>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("HospitalAtende");

            entity.Property(e => e.IdHospital).HasColumnName("idHospital");
            entity.Property(e => e.NivelAtendimento)
                .HasMaxLength(40)
                .IsUnicode(false);

            entity.HasOne(d => d.IdHospitalNavigation).WithMany()
                .HasForeignKey(d => d.IdHospital)
                .HasConstraintName("FK__HospitalA__idHos__49C3F6B7");
        });

        modelBuilder.Entity<Paciente>(entity =>
        {
            entity.HasKey(e => e.IdPaciente).HasName("PK__Paciente__F48A08F20923F7CA");

            entity.ToTable("Paciente");

            entity.Property(e => e.IdPaciente)
                .ValueGeneratedNever()
                .HasColumnName("idPaciente");
            entity.Property(e => e.Cidade)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.Cpf)
                .HasMaxLength(11)
                .IsUnicode(false)
                .HasColumnName("CPF");
            entity.Property(e => e.Endereco)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.Estado)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.Fone1)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Fone2)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(40)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TipoDeficiencium>(entity =>
        {
            entity.HasKey(e => e.IdTipoDeficiencia).HasName("PK__TipoDefi__33628412A8EEEB6E");

            entity.Property(e => e.IdTipoDeficiencia)
                .ValueGeneratedNever()
                .HasColumnName("idTipoDeficiencia");
            entity.Property(e => e.Tipo)
                .HasMaxLength(40)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TriagemPaciente>(entity =>
        {
            entity.HasKey(e => e.IdTriagem).HasName("PK__TriagemP__0033196597F959F9");

            entity.ToTable("TriagemPaciente");

            entity.Property(e => e.IdTriagem)
                .ValueGeneratedNever()
                .HasColumnName("idTriagem");
            entity.Property(e => e.IdHospital).HasColumnName("idHospital");
            entity.Property(e => e.IdPaciente).HasColumnName("idPaciente");
            entity.Property(e => e.Informacoes)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Opcoes)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.IdHospitalNavigation).WithMany(p => p.TriagemPacientes)
                .HasForeignKey(d => d.IdHospital)
                .HasConstraintName("FK__TriagemPa__idHos__412EB0B6");

            entity.HasOne(d => d.IdPacienteNavigation).WithMany(p => p.TriagemPacientes)
                .HasForeignKey(d => d.IdPaciente)
                .HasConstraintName("FK__TriagemPa__idPac__403A8C7D");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
