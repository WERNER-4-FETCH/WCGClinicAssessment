//*************************************************************************************************
//
//  Notes: Formats API log messages with a UTC timestamp.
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

namespace WCG.Clinic.Booking.Api.Logging
{
    public static class LogText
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
        /// Prefixes a log message with the current UTC timestamp.
        /// </summary>
        /// <param name="message">The log message to format.</param>
        /// <returns>The log message prefixed with an ISO-8601 UTC timestamp.</returns>
        public static string WithUtc(string message)
        {
            return $"{DateTimeOffset.UtcNow:O} | {message}";
        }

        #endregion

        /********************************************************************************************************
        /* Private methods
        /********************************************************************************************************/
        #region Private methods



        #endregion
    }
}
