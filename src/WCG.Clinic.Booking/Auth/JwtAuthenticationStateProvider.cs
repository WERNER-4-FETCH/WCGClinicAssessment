//*************************************************************************************************
//
//  Notes: Builds Blazor authentication state from the stored JWT session.
//
//  Created by:     Werner Daniels
//  Created date:   2026-12-09
//
//  Change Information
//  ----------------------------------------------------------------------------------------------
//  Number   Date         Changed By          Change
//  ----------------------------------------------------------------------------------------------
//  0001     2026-12-09   Werner Daniels      Created this class. Added this comments section and standardized class comments.
//  0002     2026-12-09   Werner Daniels      Propagated role claim into authentication state.
//*************************************************************************************************

using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace WCG.Clinic.Booking.Auth
{
    public sealed class JwtAuthenticationStateProvider : AuthenticationStateProvider
    {
        /********************************************************************************************************
        /* Private properties
        /********************************************************************************************************/
        #region Private properties

        private readonly IAuthSessionStore _sessionStore;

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
        /// Creates an authentication-state provider over the session store.
        /// </summary>
        /// <param name="sessionStore">The authentication session store.</param>
        public JwtAuthenticationStateProvider(IAuthSessionStore sessionStore) => _sessionStore = sessionStore ?? throw new ArgumentNullException(nameof(sessionStore));

        #endregion

        /********************************************************************************************************
        /* Public methods
        /********************************************************************************************************/
        #region Public methods

        /// <summary>
        /// Builds the current authentication state from the stored JWT session.
        /// </summary>
        /// <returns>The current authentication state.</returns>
        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            AuthSession? session = await _sessionStore.GetAsync();
            if (session is null || session.IsExpired || string.IsNullOrWhiteSpace(session.AccessToken))
            {
                if (session is not null && session.IsExpired)
                {
                    await _sessionStore.ClearAsync();
                }

                return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
            }

            List<Claim> claims =
            [
                new Claim(ClaimTypes.Name, session.DisplayName),
                new Claim("access_token", session.AccessToken)
            ];

            if (!string.IsNullOrWhiteSpace(session.Role))
            {
                claims.Add(new Claim(ClaimTypes.Role, session.Role));
            }

            ClaimsIdentity identity = new(claims, authenticationType: "jwt");

            return new AuthenticationState(new ClaimsPrincipal(identity));
        }

        /// <summary>
        /// Stores a signed-in session and notifies authentication-state subscribers.
        /// </summary>
        /// <param name="session">The authenticated client session.</param>
        /// <returns>A task representing the asynchronous sign-in operation.</returns>
        public async Task SignInAsync(AuthSession session)
        {
            await _sessionStore.SaveAsync(session);
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }

        /// <summary>
        /// Clears the session and notifies authentication-state subscribers.
        /// </summary>
        /// <returns>A task representing the asynchronous sign-out operation.</returns>
        public async Task SignOutAsync()
        {
            await _sessionStore.ClearAsync();
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }

        #endregion

        /********************************************************************************************************
        /* Private methods
        /********************************************************************************************************/
        #region Private methods



        #endregion
    }
}
