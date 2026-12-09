//*************************************************************************************************
//
//  Notes: Logging contract used by API controllers and services.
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
    public interface ILoggerRepository<T>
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
        /// Writes a debug-level log message.
        /// </summary>
        /// <param name="message">The message to write.</param>
        void LogDebug(string message);

        /// <summary>
        /// Writes an information-level log message.
        /// </summary>
        /// <param name="message">The message to write.</param>
        void LogInfo(string message);

        /// <summary>
        /// Writes an error-level log message with an optional exception.
        /// </summary>
        /// <param name="message">The message to write.</param>
        /// <param name="ex">The exception associated with the error, when available.</param>
        void LogError(string message, Exception? ex = null);

        #endregion

        /********************************************************************************************************
        /* Private methods
        /********************************************************************************************************/
        #region Private methods



        #endregion
    }
}
