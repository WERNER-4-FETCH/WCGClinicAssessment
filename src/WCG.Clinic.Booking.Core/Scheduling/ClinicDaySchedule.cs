//*************************************************************************************************
//
//  Notes: Builds the clinic operating-hours start times for a booking day.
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


namespace WCG.Clinic.Booking.Core.Scheduling
{
    public static class ClinicDaySchedule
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

        public static readonly TimeOnly OpeningTime = new TimeOnly(9, 0);

        public static readonly TimeOnly LastStartTime = new TimeOnly(16, 30);

        public static readonly TimeSpan SlotLength = TimeSpan.FromMinutes(30);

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
        /// Builds every offered appointment start time for a clinic day.
        /// </summary>
        /// <returns>The offered appointment start times.</returns>
        public static IReadOnlyList<TimeOnly> GetOfferedStartTimes()
        {
            List<TimeOnly> slots = new List<TimeOnly>();
            TimeOnly cursor = OpeningTime;

            while (cursor <= LastStartTime)
            {
                slots.Add(cursor);
                cursor = cursor.Add(SlotLength);
            }

            return slots;
        }

        /// <summary>
        /// Determines whether a start time belongs to the offered clinic schedule.
        /// </summary>
        /// <param name="startTime">The appointment start time to evaluate.</param>
        /// <returns><see langword="true"/> when the start time is offered; otherwise, <see langword="false"/>.</returns>
        public static bool IsOfferedStartTime(TimeOnly startTime)
        {
            return GetOfferedStartTimes().Contains(startTime);
        }

        #endregion

        /********************************************************************************************************
        /* Private methods
        /********************************************************************************************************/
        #region Private methods



        #endregion
    }
}
