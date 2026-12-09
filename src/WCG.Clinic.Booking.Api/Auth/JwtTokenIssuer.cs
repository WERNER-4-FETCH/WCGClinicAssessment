//*************************************************************************************************
//
//  Notes: Issues signed JWT access tokens for authenticated patients.
//
//  Created by:     Werner Daniels
//  Created date:   2026-12-09
//
//  Change Information
//  ----------------------------------------------------------------------------------------------
//  Number   Date         Changed By          Change
//  ----------------------------------------------------------------------------------------------
//  0001     2026-12-09   Werner Daniels      Created this class. Added this comments section and standardized class comments.
//  0002     2026-12-09   Werner Daniels      Included application role claim on issued JWTs.
//*************************************************************************************************

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using WCG.Clinic.Booking.Core.Auth;

namespace WCG.Clinic.Booking.Api.Auth
{
    public sealed class JwtTokenIssuer
    {
        /********************************************************************************************************
        /* Private properties
        /********************************************************************************************************/
        #region Private properties

        private readonly JwtOptions _options;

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
        /// Creates a token issuer from the configured JWT settings.
        /// </summary>
        /// <param name="options">The configured JWT options.</param>
        public JwtTokenIssuer(IOptions<JwtOptions> options) => _options = options?.Value ?? throw new ArgumentNullException(nameof(options));

        #endregion

        /********************************************************************************************************
        /* Public methods
        /********************************************************************************************************/
        #region Public methods

        /// <summary>
        /// Issues a signed JWT for the given demo account role.
        /// </summary>
        /// <param name="email">The authenticated account email address.</param>
        /// <param name="displayName">The display name included in the token.</param>
        /// <param name="role">The application role included in the token.</param>
        /// <returns>The issued access token and session details.</returns>
        public LoginResponse IssueToken(string email, string displayName, string role)
        {
            if (string.IsNullOrWhiteSpace(role) ||
                (role != AppRoles.Patient && role != AppRoles.Admin))
            {
                throw new ArgumentOutOfRangeException(nameof(role), "Role must be Patient or Admin.");
            }

            DateTimeOffset expiresAtUtc = DateTimeOffset.UtcNow.AddMinutes(_options.ExpiryMinutes);
            SymmetricSecurityKey signingKey = new(Encoding.UTF8.GetBytes(_options.SigningKey));
            SigningCredentials credentials = new(signingKey, SecurityAlgorithms.HmacSha256);

            Claim[] claims =
            [
                new Claim(JwtRegisteredClaimNames.Sub, email),
                new Claim(JwtRegisteredClaimNames.Email, email),
                new Claim(ClaimTypes.Name, displayName),
                new Claim(ClaimTypes.Role, role),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N"))
            ];

            JwtSecurityToken token = new(
                issuer: _options.Issuer,
                audience: _options.Audience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: expiresAtUtc.UtcDateTime,
                signingCredentials: credentials);

            return new LoginResponse
            {
                AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
                DisplayName = displayName,
                Role = role,
                ExpiresAtUtc = expiresAtUtc
            };
        }

        #endregion

        /********************************************************************************************************
        /* Private methods
        /********************************************************************************************************/
        #region Private methods



        #endregion
    }
}
