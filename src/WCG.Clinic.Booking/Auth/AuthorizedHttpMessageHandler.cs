//*************************************************************************************************
//
//  Notes: Attaches the bearer token from the stored auth session to outbound API calls.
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

using System.Net.Http.Headers;

namespace WCG.Clinic.Booking.Auth
{
    public sealed class AuthorizedHttpMessageHandler : DelegatingHandler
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
        /// Creates an HTTP handler that reads bearer tokens from the session store.
        /// </summary>
        /// <param name="sessionStore">The authentication session store.</param>
        public AuthorizedHttpMessageHandler(IAuthSessionStore sessionStore) => _sessionStore = sessionStore ?? throw new ArgumentNullException(nameof(sessionStore));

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

        /// <summary>
        /// Adds the active bearer token before forwarding an outbound request.
        /// </summary>
        /// <param name="request">The outbound HTTP request.</param>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        /// <returns>The response returned by the next message handler.</returns>
        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            AuthSession? session = await _sessionStore.GetAsync();
            if (session is not null &&
                !session.IsExpired &&
                !string.IsNullOrWhiteSpace(session.AccessToken))
            {
                request.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", session.AccessToken);
            }

            return await base.SendAsync(request, cancellationToken);
        }

        #endregion
    }
}
