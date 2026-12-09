//*************************************************************************************************
//
//  Notes: Contract for persisting the client auth session.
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
    public interface IAuthSessionStore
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
        /// Returns the currently stored authentication session.
        /// </summary>
        /// <returns>The stored session, or <see langword="null"/> when no session exists.</returns>
        Task<AuthSession?> GetAsync();

        /// <summary>
        /// Persists the supplied authentication session.
        /// </summary>
        /// <param name="session">The authentication session to persist.</param>
        /// <returns>A task representing the asynchronous save operation.</returns>
        Task SaveAsync(AuthSession session);

        /// <summary>
        /// Removes the currently stored authentication session.
        /// </summary>
        /// <returns>A task representing the asynchronous clear operation.</returns>
        Task ClearAsync();

        #endregion

        /********************************************************************************************************
        /* Private methods
        /********************************************************************************************************/
        #region Private methods



        #endregion
    }
}
