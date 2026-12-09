//*************************************************************************************************
//
//  Notes: Google reCAPTCHA configuration bound from application settings.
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

namespace WCG.Clinic.Booking.Api.Auth
{
    public sealed class RecaptchaOptions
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

        public const string SectionName = "Recaptcha";

        public string SiteKey { get; set; } = string.Empty;

        public string SecretKey { get; set; } = string.Empty;

        public string VerifyUrl { get; set; } = "https://www.google.com/recaptcha/api/siteverify";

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
