//*************************************************************************************************
//
//  Notes: Result returned after attempting to book a clinic appointment.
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

namespace WCG.Clinic.Booking.Core.Models
{
    public sealed class BookAppointmentResult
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

        public bool Succeeded { get; init; }

        public string? ConfirmationMessage { get; init; }

        public BookingFailureReason? FailureReason { get; init; }

        public string? ErrorMessage { get; init; }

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
        /// Creates a successful booking result with its confirmation message.
        /// </summary>
        /// <param name="confirmationMessage">The user-facing booking confirmation.</param>
        /// <returns>A successful booking result.</returns>
        public static BookAppointmentResult Success(string confirmationMessage)
        {
            return new BookAppointmentResult
            {
                Succeeded = true,
                ConfirmationMessage = confirmationMessage
            };
        }

        /// <summary>
        /// Creates a failed booking result with its reason and user-facing message.
        /// </summary>
        /// <param name="reason">The reason the booking failed.</param>
        /// <param name="errorMessage">The user-facing failure message.</param>
        /// <returns>A failed booking result.</returns>
        public static BookAppointmentResult Failure(BookingFailureReason reason, string errorMessage)
        {
            return new BookAppointmentResult
            {
                Succeeded = false,
                FailureReason = reason,
                ErrorMessage = errorMessage
            };
        }

        #endregion

        /********************************************************************************************************
        /* Private methods
        /********************************************************************************************************/
        #region Private methods



        #endregion
    }
}
