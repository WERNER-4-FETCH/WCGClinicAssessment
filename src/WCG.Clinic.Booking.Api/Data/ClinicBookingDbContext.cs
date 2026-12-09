//*************************************************************************************************
//
//  Notes: EF Core database context for clinic booking persistence.
//
//  Created by:     Werner Daniels
//  Created date:   2026-12-09
//
//  Change Information
//  ----------------------------------------------------------------------------------------------
//  Number   Date         Changed By          Change
//  ----------------------------------------------------------------------------------------------
//  0001     2026-12-09   Werner Daniels      Created this class. Added this comments section and standardized class comments.
//*************************************************************************************************

using Microsoft.EntityFrameworkCore;
using WCG.Clinic.Booking.Core.Entities;

namespace WCG.Clinic.Booking.Api.Data
{
    public sealed class ClinicBookingDbContext : DbContext
    {
        /********************************************************************************************************
        /* Private properties
        /********************************************************************************************************/
        #region Private properties



        #endregion

        /********************************************************************************************************
        /* Public properties
        /********************************************************************************************************/
        #region Public properties

        public DbSet<ClinicSite> Clinics
        {
            get
            {
                return Set<ClinicSite>();
            }
        }

        public DbSet<Appointment> Appointments
        {
            get
            {
                return Set<Appointment>();
            }
        }

        #endregion

        /********************************************************************************************************
        /* Class constructors
        /********************************************************************************************************/
        #region Class constructors

        /// <summary>
        /// Creates the clinic booking database context with configured options.
        /// </summary>
        /// <param name="options">The configured database context options.</param>
        public ClinicBookingDbContext(DbContextOptions<ClinicBookingDbContext> options) : base(options)
        {
        }

        #endregion

        /********************************************************************************************************
        /* Public methods
        /********************************************************************************************************/
        #region Public methods



        #endregion

        /********************************************************************************************************
        /* Private methods
        /********************************************************************************************************/
        #region Private methods

        /// <summary>
        /// Configures clinic and appointment entities, relationships, and indexes.
        /// </summary>
        /// <param name="modelBuilder">The builder used to configure the entity model.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ClinicSite>(entity =>
            {
                entity.ToTable("Clinics");
                entity.HasKey(clinic => clinic.Id);
                entity.Property(clinic => clinic.Name).HasMaxLength(200).IsRequired();
                entity.Property(clinic => clinic.Location).HasMaxLength(200).IsRequired();
            });

            modelBuilder.Entity<Appointment>(entity =>
            {
                entity.ToTable("Appointments");
                entity.HasKey(appointment => appointment.Id);
                // Production: encrypt personal fields (e.g. PatientName) before INSERT and decrypt on SELECT.
                // Assessment keeps plaintext so LocalDB review stays simple; column width would need to fit ciphertext.
                entity.Property(appointment => appointment.PatientName).HasMaxLength(200).IsRequired();
                entity.Property(appointment => appointment.AppointmentDate).IsRequired();
                entity.Property(appointment => appointment.StartTime).IsRequired();
                entity.Property(appointment => appointment.BookedAtUtc).IsRequired();

                entity.HasIndex(appointment => new
                {
                    appointment.ClinicId,
                    appointment.AppointmentDate,
                    appointment.StartTime
                })
                    .IsUnique()
                    .HasDatabaseName("UX_Appointments_Clinic_Date_StartTime");

                entity.HasOne(appointment => appointment.Clinic)
                    .WithMany(clinic => clinic.Appointments)
                    .HasForeignKey(appointment => appointment.ClinicId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }

        #endregion
    }
}
