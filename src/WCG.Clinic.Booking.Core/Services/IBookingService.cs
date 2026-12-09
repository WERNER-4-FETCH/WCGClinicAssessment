//*************************************************************************************************
//
//  Notes: Application contract for clinic booking operations.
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

using WCG.Clinic.Booking.Core.Models;

namespace WCG.Clinic.Booking.Core.Services
{
    public interface IBookingService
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
        /// Returns all clinics available for appointment booking.
        /// </summary>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        /// <returns>The clinics available for appointment booking.</returns>
        Task<IReadOnlyList<ClinicSummary>> GetClinicsAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns the available time slots for a clinic and date.
        /// </summary>
        /// <param name="clinicId">The clinic identifier.</param>
        /// <param name="appointmentDate">The appointment date.</param>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        /// <returns>The available appointment time slots.</returns>
        Task<IReadOnlyList<TimeSlot>> GetAvailableSlotsAsync(
            Guid clinicId,
            DateOnly appointmentDate,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Attempts to validate and create an appointment booking.
        /// </summary>
        /// <param name="request">The appointment booking request.</param>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        /// <returns>The outcome of the booking attempt.</returns>
        Task<BookAppointmentResult> BookAsync(
            BookAppointmentRequest request,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns appointments grouped by clinic area for administrators.
        /// </summary>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        /// <returns>The appointments grouped by clinic area.</returns>
        Task<IReadOnlyList<AdminBookingsByArea>> GetBookingsByAreaAsync(
            CancellationToken cancellationToken = default);

        #endregion

        /********************************************************************************************************
        /* Private methods
        /********************************************************************************************************/
        #region Private methods



        #endregion
    }
}
