//*************************************************************************************************
//
//  Notes: Holds the auth session in memory for the running Blazor WASM session.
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

namespace WCG.Clinic.Booking.Auth
{
    public sealed class InMemoryAuthSessionStore : IAuthSessionStore
    {
        /********************************************************************************************************
        /* Private properties
        /********************************************************************************************************/
        #region Private properties

        private AuthSession? _session;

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
        /// Returns the currently stored authentication session.
        /// </summary>
        /// <returns>The stored session, or <see langword="null"/> when no session exists.</returns>
        public Task<AuthSession?> GetAsync()
        {
            return Task.FromResult(_session);
        }

        /// <summary>
        /// Stores the supplied authentication session in memory.
        /// </summary>
        /// <param name="session">The authentication session to store.</param>
        /// <returns>A completed task.</returns>
        public Task SaveAsync(AuthSession session)
        {
            ArgumentNullException.ThrowIfNull(session);
            _session = session;
            return Task.CompletedTask;
        }

        /// <summary>
        /// Removes the current authentication session from memory.
        /// </summary>
        /// <returns>A completed task.</returns>
        public Task ClearAsync()
        {
            _session = null;
            return Task.CompletedTask;
        }

        #endregion

        /********************************************************************************************************
        /* Private methods
        /********************************************************************************************************/
        #region Private methods



        #endregion
    }
}
