//*************************************************************************************************
//
//  Notes: Sends unexpected UI faults to the API for server-side log persistence.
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

using WCG.Clinic.Booking.Core.Models;

namespace WCG.Clinic.Booking.Services
{
    public sealed class ClientErrorReporter
    {
        /********************************************************************************************************
        /* Private properties
        /********************************************************************************************************/
        #region Private properties

        private readonly ClinicBookingApiClient _apiClient;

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
        /// Creates a client fault reporter over the booking API client.
        /// </summary>
        /// <param name="apiClient">The clinic booking API client.</param>
        public ClientErrorReporter(ClinicBookingApiClient apiClient) => _apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));

        #endregion

        /********************************************************************************************************
        /* Public methods
        /********************************************************************************************************/
        #region Public methods

        /// <summary>
        /// Reports an unexpected client exception without disrupting the user-facing path.
        /// </summary>
        /// <param name="source">The client operation where the exception occurred.</param>
        /// <param name="exception">The exception to report.</param>
        /// <returns>A task representing the asynchronous reporting operation.</returns>
        public async Task ReportAsync(string source, Exception exception)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(source);
            ArgumentNullException.ThrowIfNull(exception);

            try
            {
                ClientErrorReport report = new ClientErrorReport
                {
                    Source = source,
                    Message = exception.Message,
                    Detail = exception.ToString(),
                    OccurredAtUtc = DateTimeOffset.UtcNow
                };

                await _apiClient.ReportClientErrorAsync(report);
            }
            catch
            {
                // Logging must never replace or break the user-facing failure path.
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
