//*************************************************************************************************
//
//  Notes: Raised when login is rejected because reCAPTCHA validation failed.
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
    public sealed class RecaptchaFailedException : Exception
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

        /// <summary>
        /// Creates an exception describing a failed reCAPTCHA validation.
        /// </summary>
        public RecaptchaFailedException() : base("Please complete the security check and try again.")
        {
        }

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
