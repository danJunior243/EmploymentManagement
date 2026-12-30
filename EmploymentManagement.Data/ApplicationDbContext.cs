using EmploymentManagement.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace EmploymentManagement.Data
{
    public  class ApplicationDbContext: IdentityDbContext<ApplicationUser>
    {
        // Le contructeur qui recoit la configuration de la base de données via program.cs, et le transmet à la classe de base.
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }


        // Ici nous allons creer les DBSet qui representent nos tables
        public DbSet<Employe> Employes { get; set; }
        public DbSet<Departement> Departements { get; set; }
        public DbSet<Conges> Conges { get; set; }
        public DbSet<Absences> Absences { get; set; }
        public DbSet<Paie> Paies { get; set; }
        public DbSet<Pointage> Pointages { get; set; }
        public DbSet<Formation> Formations { get; set; }
        public DbSet<InscriptionFormation> InscriptionsFormations { get; set; }
        public DbSet<JournalAudit> JournalAudits { get; set; }







        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Employe>().Property(e => e.Salaire).HasPrecision(10, 2);
            modelBuilder.Entity<Paie>().Property(p => p.SalaireBrut).HasPrecision(10, 2);
            modelBuilder.Entity<Paie>().Property(p => p.Deductions).HasPrecision(10, 2);
            modelBuilder.Entity<Paie>().Property(p => p.NetAPayer).HasPrecision(10, 2);
            modelBuilder.Entity<Absences>().Property(a => a.Duree).HasPrecision(10, 2);


            // Un employé ne peut avoir qu'une seule paie par mois
            modelBuilder.Entity<Paie>()
                .HasIndex(p => new { p.EmployeId, p.Mois })
                .IsUnique();

            // Interdit de supprimer un département qui contient encore des employés
            modelBuilder.Entity<Employe>()
                .HasOne(e => e.Departement)
                .WithMany(d => d.ListeEmployes)
                .HasForeignKey(e => e.DepartementId)
                .OnDelete(DeleteBehavior.Restrict);

            // Un employé ne peut avoir qu'un seul pointage par jour
            modelBuilder.Entity<Pointage>()
                .HasIndex(p => new { p.EmployeId, p.Date })
                .IsUnique();

            modelBuilder.Entity<Employe>()
                .HasOne(e => e.Superviseur)
                .WithMany(e => e.Subordonnes)
                .HasForeignKey(e => e.SuperviseurId)
                .OnDelete(DeleteBehavior.Restrict);
            // 1. Règle 2: pas de double inscription (garantie par la base)

            modelBuilder.Entity<InscriptionFormation>()
               .HasIndex(i => new { i.EmployeId, i.FormationId })
               .IsUnique();



            // 2. On ne supprime pas une formation qui a des inscriptions
            modelBuilder.Entity<InscriptionFormation>()
                .HasOne(i => i.Formation)
                .WithMany(f => f.Inscriptions)
                .HasForeignKey(i => i.FormationId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<JournalAudit>(entity =>
            {
                entity.HasIndex(j => j.DateUtc);
                entity.Property(j => j.Action).HasMaxLength(100);
                entity.Property(j => j.Entite).HasMaxLength(100);
                entity.Property(j => j.UtilisateurNom).HasMaxLength(256);
            });


        }
    }
}
