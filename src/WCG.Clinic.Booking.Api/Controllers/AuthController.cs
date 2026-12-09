//*************************************************************************************************
//
//  Notes: Issues JWT tokens for the clinic booking client.
//
//  Created by:     Werner Daniels
//  Created date:   2026-12-09
//
//  Change Information
//  ----------------------------------------------------------------------------------------------
//  Number   Date         Changed By          Change
//  ----------------------------------------------------------------------------------------------
//  0001     2026-12-09   Werner Daniels      Created this class. Added this comments section and standardized class comments.
//  0002     2026-12-09   Werner Daniels      Added NLog via ILoggerRepository.
//  0003     2026-12-09   Werner Daniels      Added Google reCAPTCHA verification on login.
//  0004     2026-12-09   Werner Daniels      Added demo admin login with Admin role JWT.
//  0005     2026-12-09   Werner Daniels      Rebranded demo accounts to WCG domain.
//*************************************************************************************************

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using WCG.Clinic.Booking.Api.Auth;
using WCG.Clinic.Booking.Api.Logging;
using WCG.Clinic.Booking.Core.Auth;

namespace WCG.Clinic.Booking.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public sealed class AuthController : ControllerBase
    {
        /********************************************************************************************************
        /* Private properties
        /********************************************************************************************************/
        #region Private properties

        private const string PatientEmail = "patient@wcg.demo";
        private const string PatientPassword = "Booking123!";
        private const string PatientDisplayName = "Demo Patient";

        private const string AdminEmail = "admin@wcg.demo";
        private const string AdminPassword = "Admin123!";
        private const string AdminDisplayName = "WCG Clinic Admin";

        private readonly JwtTokenIssuer _tokenIssuer;
        private readonly IRecaptchaVerifier _recaptchaVerifier;
        private readonly RecaptchaOptions _recaptchaOptions;
        private readonly ILoggerRepository<AuthController> _logger;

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
        /// Creates the authentication endpoints with token, reCAPTCHA, and logging dependencies.
        /// </summary>
        /// <param name="tokenIssuer">The JWT token issuer.</param>
        /// <param name="recaptchaVerifier">The server-side reCAPTCHA verifier.</param>
        /// <param name="recaptchaOptions">The configured reCAPTCHA options.</param>
        /// <param name="logger">The typed API logger.</param>
        public AuthController(
            JwtTokenIssuer tokenIssuer,
            IRecaptchaVerifier recaptchaVerifier,
            IOptions<RecaptchaOptions> recaptchaOptions,
            ILoggerRepository<AuthController> logger)
        {
            _tokenIssuer = tokenIssuer ?? throw new ArgumentNullException(nameof(tokenIssuer));
            _recaptchaVerifier = recaptchaVerifier ?? throw new ArgumentNullException(nameof(recaptchaVerifier));
            _recaptchaOptions = recaptchaOptions?.Value ?? throw new ArgumentNullException(nameof(recaptchaOptions));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        #endregion

        /********************************************************************************************************
        /* Public methods
        /********************************************************************************************************/
        #region Public methods

        /// <summary>
        /// Returns the public reCAPTCHA site key required by the login page.
        /// </summary>
        /// <returns>An HTTP result containing the public reCAPTCHA site key.</returns>
        [AllowAnonymous]
        [HttpGet("recaptcha-site-key")]
        public ActionResult<RecaptchaSiteKeyResponse> GetRecaptchaSiteKey()
        {
            return Ok(new RecaptchaSiteKeyResponse
            {
                SiteKey = _recaptchaOptions.SiteKey
            });
        }

        /// <summary>
        /// Validates reCAPTCHA and demo credentials before issuing a JWT.
        /// </summary>
        /// <param name="request">The login credentials and reCAPTCHA token.</param>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        /// <returns>An HTTP result containing the authenticated session details.</returns>
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login(
            [FromBody] LoginRequest request,
            CancellationToken cancellationToken)
        {
            string attemptedEmail = request?.Email?.Trim() ?? string.Empty;

            bool captchaPassed = await _recaptchaVerifier.IsHumanAsync(request?.RecaptchaToken, cancellationToken);
            if (!captchaPassed)
            {
                _logger.LogError(LogText.WithUtc(
                    $"Login failed. Reason=RecaptchaFailed. Email='{attemptedEmail}'."));
                return BadRequest(new { message = "Please complete the security check and try again." });
            }

            if (request is null ||
                !TryResolveDemoAccount(attemptedEmail, request.Password, out string displayName, out string role))
            {
                _logger.LogError(LogText.WithUtc(
                    $"Login failed. Reason=InvalidCredentials. Email='{attemptedEmail}'."));
                return Unauthorized(new { message = "Invalid email or password." });
            }

            LoginResponse response = _tokenIssuer.IssueToken(attemptedEmail, displayName, role);
            _logger.LogInfo(LogText.WithUtc(
                $"Login succeeded. Email='{attemptedEmail}'. Role='{role}'. ExpiresAtUtc='{response.ExpiresAtUtc:O}'."));
            return Ok(response);
        }

        #endregion

        /********************************************************************************************************
        /* Private methods
        /********************************************************************************************************/
        #region Private methods

        /// <summary>
        /// Resolves valid demo credentials to their display name and application role. 
        /// In production this would be tied to ASP.Net authorization or another auth provider and a database.
        /// For this assessment we are hardcoding the credentials and roles.
        /// </summary>
        /// <param name="email">The supplied account email address.</param>
        /// <param name="password">The supplied account password.</param>
        /// <param name="displayName">The resolved account display name.</param>
        /// <param name="role">The resolved application role.</param>
        /// <returns><see langword="true"/> when the credentials match a demo account; otherwise, <see langword="false"/>.</returns>
        private static bool TryResolveDemoAccount(
            string email,
            string password,
            out string displayName,
            out string role)
        {
            displayName = string.Empty;
            role = string.Empty;

            if (string.Equals(email, PatientEmail, StringComparison.OrdinalIgnoreCase) &&
                password == PatientPassword)
            {
                displayName = PatientDisplayName;
                role = AppRoles.Patient;
                return true;
            }

            if (string.Equals(email, AdminEmail, StringComparison.OrdinalIgnoreCase) &&
                password == AdminPassword)
            {
                displayName = AdminDisplayName;
                role = AppRoles.Admin;
                return true;
            }

            return false;
        }

        #endregion
    }
}
