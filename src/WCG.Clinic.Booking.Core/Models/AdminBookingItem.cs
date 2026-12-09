//*************************************************************************************************
//
//  Notes: Single appointment row for the admin bookings-by-area portal.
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
    public sealed class AdminBookingItem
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

        public Guid AppointmentId { get; init; }

        public string PatientName { get; init; } = string.Empty;

        public string ClinicName { get; init; } = string.Empty;

        public string Location { get; init; } = string.Empty;

        public DateOnly AppointmentDate { get; init; }

        public TimeOnly StartTime { get; init; }

        public DateTimeOffset BookedAtUtc { get; init; }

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



        #endregion

        /********************************************************************************************************
        /* Private methods
        /********************************************************************************************************/
        #region Private methods



        #endregion
    }
}
