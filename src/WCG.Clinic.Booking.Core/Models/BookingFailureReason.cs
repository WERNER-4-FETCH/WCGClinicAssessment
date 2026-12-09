//*************************************************************************************************
//
//  Notes: Failure reasons returned when a booking cannot be completed.
//
//  Created by:     Werner Daniels
//  Created date:   2026-12-09
//
//  Change Information
//  ----------------------------------------------------------------------------------------------
//  Number   Date         Changed By          Change
//  ----------------------------------------------------------------------------------------------
//  0001     2026-12-09   Werner Daniels      Created enum.
//*************************************************************************************************

namespace WCG.Clinic.Booking.Core.Models
{
    /********************************************************************************************************
    /* Public properties
    /********************************************************************************************************/
    #region Public Enums

    public enum BookingFailureReason
    {
        InvalidRequest = 1,
        ClinicNotFound = 2,
        SlotNotOffered = 3,
        AppointmentInPast = 4,
        DoubleBooking = 5
    }

    #endregion
}
