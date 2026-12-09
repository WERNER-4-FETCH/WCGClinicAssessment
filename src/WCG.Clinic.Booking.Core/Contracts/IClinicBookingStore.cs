//*************************************************************************************************
//
//  Notes: Persistence contract for clinic booking reads and writes.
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

using WCG.Clinic.Booking.Core.Entities;

namespace WCG.Clinic.Booking.Core.Contracts
{
    public interface IClinicBookingStore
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



        #endregion

        /********************************************************************************************************
        /* Class constructors
        /********************************************************************************************************/
        #region Class constructors



        #endregion

        /********************************************************************************************************
        /* Public methods
        /********************************************************************************************************/
        #region Public methods

        /// <summary>
        /// Returns all persisted clinic sites.
        /// </summary>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        /// <returns>The persisted clinic sites.</returns>
        Task<IReadOnlyList<ClinicSite>> GetClinicsAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns the clinic matching the supplied identifier when it exists.
        /// </summary>
        /// <param name="clinicId">The clinic identifier.</param>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        /// <returns>The matching clinic, or <see langword="null"/> when it does not exist.</returns>
        Task<ClinicSite?> GetClinicAsync(Guid clinicId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns booked start times for a clinic on a specific date.
        /// </summary>
        /// <param name="clinicId">The clinic identifier.</param>
        /// <param name="appointmentDate">The appointment date.</param>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        /// <returns>The booked appointment start times.</returns>
        Task<IReadOnlyList<TimeOnly>> GetBookedStartTimesAsync(
            Guid clinicId,
            DateOnly appointmentDate,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Determines whether a specific clinic appointment slot is already booked.
        /// </summary>
        /// <param name="clinicId">The clinic identifier.</param>
        /// <param name="appointmentDate">The appointment date.</param>
        /// <param name="startTime">The appointment start time.</param>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        /// <returns><see langword="true"/> when the slot is booked; otherwise, <see langword="false"/>.</returns>
        Task<bool> IsSlotBookedAsync(
            Guid clinicId,
            DateOnly appointmentDate,
            TimeOnly startTime,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Persists a new appointment.
        /// </summary>
        /// <param name="appointment">The appointment to persist.</param>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        Task AddAppointmentAsync(Appointment appointment, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns all appointments together with their clinic details.
        /// </summary>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        /// <returns>The appointments with their clinic details.</returns>
        Task<IReadOnlyList<Appointment>> GetAppointmentsWithClinicAsync(CancellationToken cancellationToken = default);

        #endregion

        /********************************************************************************************************
        /* Private methods
        /********************************************************************************************************/
        #region Private methods



        #endregion
    }
}
