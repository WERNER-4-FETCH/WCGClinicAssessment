//*************************************************************************************************
//
//  Notes: HTTP client for clinic booking API operations.
//
//  Created by:     Werner Daniels
//  Created date:   2026-12-09
//
//  Change Information
//  ----------------------------------------------------------------------------------------------
//  Number   Date         Changed By          Change
//  ----------------------------------------------------------------------------------------------
//  0001     2026-12-09   Werner Daniels      Created this class. Added this comments section and standardized class comments.
//  0002     2026-12-09   Werner Daniels      Separated invalid credentials from unexpected faults; added client error reporting.
//  0003     2026-12-09   Werner Daniels      Login sends reCAPTCHA token; added site-key fetch.
//  0004     2026-12-09   Werner Daniels      Login maps role; added admin bookings-by-area client call.
//*************************************************************************************************

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using WCG.Clinic.Booking.Auth;
using WCG.Clinic.Booking.Core.Models;

namespace WCG.Clinic.Booking.Services
{
    public sealed class ClinicBookingApiClient
    {
        /********************************************************************************************************
        /* Private properties
        /********************************************************************************************************/
        #region Private properties

        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        private readonly HttpClient _httpClient;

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
        /// Creates a clinic booking API client over the supplied HTTP client.
        /// </summary>
        /// <param name="httpClient">The configured HTTP client.</param>
        public ClinicBookingApiClient(HttpClient httpClient) => _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));

        #endregion

        /********************************************************************************************************
        /* Public methods
        /********************************************************************************************************/
        #region Public methods

        /// <summary>
        /// Retrieves the public reCAPTCHA site key from the API.
        /// </summary>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        /// <returns>The public reCAPTCHA site key.</returns>
        public async Task<string> GetRecaptchaSiteKeyAsync(CancellationToken cancellationToken = default)
        {
            RecaptchaSiteKeyApiResponse? payload = await _httpClient
                .GetFromJsonAsync<RecaptchaSiteKeyApiResponse>("api/auth/recaptcha-site-key", JsonOptions, cancellationToken);

            if (payload is null || string.IsNullOrWhiteSpace(payload.SiteKey))
            {
                throw new InvalidOperationException("reCAPTCHA site key response was empty.");
            }

            return payload.SiteKey;
        }

        /// <summary>
        /// Authenticates a user and returns the resulting client session.
        /// </summary>
        /// <param name="email">The account email address.</param>
        /// <param name="password">The account password.</param>
        /// <param name="recaptchaToken">The reCAPTCHA response token.</param>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        /// <returns>The authenticated client session.</returns>
        public async Task<AuthSession> LoginAsync(
            string email,
            string password,
            string recaptchaToken,
            CancellationToken cancellationToken = default)
        {
            HttpResponseMessage response = await _httpClient
                .PostAsJsonAsync(
                    "api/auth/login",
                    new { email, password, recaptchaToken },
                    cancellationToken);

            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                throw new RecaptchaFailedException();
            }

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                throw new InvalidCredentialsException();
            }

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    $"Login request failed with status {(int)response.StatusCode} ({response.StatusCode}).");
            }

            LoginApiResponse? payload = await response.Content
                .ReadFromJsonAsync<LoginApiResponse>(JsonOptions, cancellationToken);

            if (payload is null)
            {
                throw new InvalidOperationException("Login response was empty.");
            }

            return new AuthSession
            {
                AccessToken = payload.AccessToken,
                DisplayName = payload.DisplayName,
                Role = payload.Role,
                ExpiresAtUtc = payload.ExpiresAtUtc
            };
        }

        /// <summary>
        /// Retrieves all clinics available for appointment booking.
        /// </summary>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        /// <returns>The clinics available for appointment booking.</returns>
        public async Task<IReadOnlyList<ClinicSummary>> GetClinicsAsync(CancellationToken cancellationToken = default)
        {
            List<ClinicSummary>? clinics = await _httpClient
                .GetFromJsonAsync<List<ClinicSummary>>("api/bookings/clinics", JsonOptions, cancellationToken);

            return clinics ?? new List<ClinicSummary>();
        }

        /// <summary>
        /// Retrieves available appointment slots for a clinic and date.
        /// </summary>
        /// <param name="clinicId">The clinic identifier.</param>
        /// <param name="date">The appointment date.</param>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        /// <returns>The available appointment slots.</returns>
        public async Task<IReadOnlyList<TimeSlot>> GetAvailableSlotsAsync(
            Guid clinicId,
            DateOnly date,
            CancellationToken cancellationToken = default)
        {
            string url = $"api/bookings/slots?clinicId={clinicId:D}&date={date:yyyy-MM-dd}";
            List<TimeSlot>? slots = await _httpClient
                .GetFromJsonAsync<List<TimeSlot>>(url, JsonOptions, cancellationToken);

            return slots ?? new List<TimeSlot>();
        }

        /// <summary>
        /// Submits an appointment booking request to the API.
        /// </summary>
        /// <param name="request">The appointment booking request.</param>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        /// <returns>The booking outcome returned by the API.</returns>
        public async Task<BookAppointmentResult> BookAsync(
            BookAppointmentRequest request,
            CancellationToken cancellationToken = default)
        {
            HttpResponseMessage response = await _httpClient
                .PostAsJsonAsync("api/bookings", request, cancellationToken);

            BookAppointmentResult? result = await response.Content
                .ReadFromJsonAsync<BookAppointmentResult>(JsonOptions, cancellationToken);

            if (result is null)
            {
                throw new InvalidOperationException(
                    $"Booking response was empty. Status={(int)response.StatusCode} ({response.StatusCode}).");
            }

            return result;
        }

        /// <summary>
        /// Sends a client-side fault report to the API.
        /// </summary>
        /// <param name="report">The client-side fault report.</param>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        /// <returns>A task representing the asynchronous reporting operation.</returns>
        public async Task ReportClientErrorAsync(ClientErrorReport report, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(report);

            HttpResponseMessage response = await _httpClient
                .PostAsJsonAsync("api/client-errors", report, cancellationToken);

            response.EnsureSuccessStatusCode();
        }

        /// <summary>
        /// Retrieves appointments grouped by clinic area for administrators.
        /// </summary>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        /// <returns>The appointments grouped by clinic area.</returns>
        public async Task<IReadOnlyList<AdminBookingsByArea>> GetBookingsByAreaAsync(
            CancellationToken cancellationToken = default)
        {
            List<AdminBookingsByArea>? areas = await _httpClient
                .GetFromJsonAsync<List<AdminBookingsByArea>>(
                    "api/bookings/admin/by-area",
                    JsonOptions,
                    cancellationToken);

            return areas ?? new List<AdminBookingsByArea>();
        }

        #endregion

        /********************************************************************************************************
        /* Private methods
        /********************************************************************************************************/
        #region Private methods



        #endregion
    }
}
