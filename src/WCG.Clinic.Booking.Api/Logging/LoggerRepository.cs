//*************************************************************************************************
//
//  Notes: NLog-backed logger repository for typed API logging.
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

using NLog;

namespace WCG.Clinic.Booking.Api.Logging
{
    public sealed class LoggerRepository<T> : ILoggerRepository<T>
    {
        /********************************************************************************************************
        /* Private properties
        /********************************************************************************************************/
        #region Private properties

        private readonly Logger _logger;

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
        /// Creates a typed NLog logger repository.
        /// </summary>
        public LoggerRepository()
        {
            _logger = LogManager.GetLogger(typeof(T).FullName!);
        }

        #endregion

        /********************************************************************************************************
        /* Public methods
        /********************************************************************************************************/
        #region Public methods

        /// <summary>
        /// Writes a debug-level log message.
        /// </summary>
        /// <param name="message">The message to write.</param>
        public void LogDebug(string message)
        {
            _logger.Debug(message);
        }

        /// <summary>
        /// Writes an information-level log message.
        /// </summary>
        /// <param name="message">The message to write.</param>
        public void LogInfo(string message)
        {
            _logger.Info(message);
        }

        /// <summary>
        /// Writes an error-level log message with an optional exception.
        /// </summary>
        /// <param name="message">The message to write.</param>
        /// <param name="ex">The exception associated with the error, when available.</param>
        public void LogError(string message, Exception? ex = null)
        {
            if (ex != null)
            {
                _logger.Error(ex, message);
            }
            else
            {
                _logger.Error(message);
            }
        }

        #endregion

        /********************************************************************************************************
        /* Private methods
        /********************************************************************************************************/
        #region Private methods



        #endregion
    }
}
