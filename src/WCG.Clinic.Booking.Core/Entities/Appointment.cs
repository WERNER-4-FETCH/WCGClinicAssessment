//*************************************************************************************************
//
//  Notes: Booked appointment for a clinic site on a specific date and start time.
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


namespace WCG.Clinic.Booking.Core.Entities
{
    public sealed class Appointment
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

        public Guid Id { get; set; }

        public Guid ClinicId { get; set; }

        public ClinicSite? Clinic { get; set; }

        public string PatientName { get; set; } = string.Empty;

        public DateOnly AppointmentDate { get; set; }

        public TimeOnly StartTime { get; set; }

        public DateTimeOffset BookedAtUtc { get; set; }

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
