//*************************************************************************************************
//
//  Notes: EF Core implementation of the clinic booking persistence contract.
//
//  Created by:     Werner Daniels
//  Created date:   2026-12-09
//
//  Change Information
//  ----------------------------------------------------------------------------------------------
//  Number   Date         Changed By          Change
//  ----------------------------------------------------------------------------------------------
//  0001     2026-12-09   Werner Daniels      Created this class. Added this comments section and standardized class comments.
//  0002     2026-12-09   Werner Daniels      Added admin appointment listing with clinic include.
//*************************************************************************************************

using Microsoft.EntityFrameworkCore;
using WCG.Clinic.Booking.Core.Contracts;
using WCG.Clinic.Booking.Core.Entities;

namespace WCG.Clinic.Booking.Api.Data
{
    public sealed class ClinicBookingStore : IClinicBookingStore
    {
        /********************************************************************************************************
        /* Private properties
        /********************************************************************************************************/
        #region Private properties

        private readonly ClinicBookingDbContext _dbContext;

        #endregion

        /********************************************************************************************************
        /* Public properties
        /********************************************************************************************************/
        #region Public properties



        #endregion

        /********************************************************************************************************
        /* Class constructors
        /********************************************************************************************************/
        #region Class constructors

        /// <summary>
        /// Creates a clinic booking store over the supplied database context.
        /// </summary>
        /// <param name="dbContext">The clinic booking database context.</param>
        public ClinicBookingStore(ClinicBookingDbContext dbContext) => _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));

        #endregion

        /********************************************************************************************************
        /* Public methods
        /********************************************************************************************************/
        #region Public methods

        /// <summary>
        /// Loads all clinic sites ordered by name without tracking.
        /// </summary>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        /// <returns>The persisted clinic sites.</returns>
        public async Task<IReadOnlyList<ClinicSite>> GetClinicsAsync(CancellationToken cancellationToken = default)
        {
            return await _dbContext.Clinics
                .AsNoTracking()
                .OrderBy(clinic => clinic.Name)
                .ToListAsync(cancellationToken);
        }

        /// <summary>
        /// Loads a clinic by identifier without tracking.
        /// </summary>
        /// <param name="clinicId">The clinic identifier.</param>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        /// <returns>The matching clinic, or <see langword="null"/> when it does not exist.</returns>
        public Task<ClinicSite?> GetClinicAsync(Guid clinicId, CancellationToken cancellationToken = default)
        {
            return _dbContext.Clinics
                .AsNoTracking()
                .FirstOrDefaultAsync(clinic => clinic.Id == clinicId, cancellationToken);
        }

        /// <summary>
        /// Loads booked start times for a clinic on a specific date.
        /// </summary>
        /// <param name="clinicId">The clinic identifier.</param>
        /// <param name="appointmentDate">The appointment date.</param>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        /// <returns>The booked appointment start times.</returns>
        public async Task<IReadOnlyList<TimeOnly>> GetBookedStartTimesAsync(
            Guid clinicId,
            DateOnly appointmentDate,
            CancellationToken cancellationToken = default)
        {
            return await _dbContext.Appointments
                .AsNoTracking()
                .Where(appointment =>
                    appointment.ClinicId == clinicId &&
                    appointment.AppointmentDate == appointmentDate)
                .Select(appointment => appointment.StartTime)
                .ToListAsync(cancellationToken);
        }

        /// <summary>
        /// Determines whether the requested clinic appointment slot already exists.
        /// </summary>
        /// <param name="clinicId">The clinic identifier.</param>
        /// <param name="appointmentDate">The appointment date.</param>
        /// <param name="startTime">The appointment start time.</param>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        /// <returns><see langword="true"/> when the slot exists; otherwise, <see langword="false"/>.</returns>
        public Task<bool> IsSlotBookedAsync(
            Guid clinicId,
            DateOnly appointmentDate,
            TimeOnly startTime,
            CancellationToken cancellationToken = default)
        {
            return _dbContext.Appointments.AnyAsync(
                appointment =>
                    appointment.ClinicId == clinicId &&
                    appointment.AppointmentDate == appointmentDate &&
                    appointment.StartTime == startTime,
                cancellationToken);
        }

        /// <summary>
        /// Adds an appointment and converts persistence collisions into a domain exception.
        /// </summary>
        /// <param name="appointment">The appointment to persist.</param>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        public async Task AddAppointmentAsync(Appointment appointment, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(appointment);

            // Production: encrypt PatientName (and any other PII) here before Add/SaveChanges;
            // decrypt when reading appointments for display. Assessment stores plaintext for LocalDB review.
            _dbContext.Appointments.Add(appointment);

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                throw new DuplicateAppointmentException();
            }
        }

        /// <summary>
        /// Loads all appointments with their clinic details for administration.
        /// </summary>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        /// <returns>The appointments with their clinic details.</returns>
        public async Task<IReadOnlyList<Appointment>> GetAppointmentsWithClinicAsync(
            CancellationToken cancellationToken = default)
        {
            // Production: decrypt PatientName after materializing rows and before returning to callers.
            return await _dbContext.Appointments
                .AsNoTracking()
                .Include(appointment => appointment.Clinic)
                .OrderBy(appointment => appointment.Clinic!.Location)
                .ThenBy(appointment => appointment.AppointmentDate)
                .ThenBy(appointment => appointment.StartTime)
                .ToListAsync(cancellationToken);
        }

        #endregion

        /********************************************************************************************************
        /* Private methods
        /********************************************************************************************************/
        #region Private methods



        #endregion
    }
}
