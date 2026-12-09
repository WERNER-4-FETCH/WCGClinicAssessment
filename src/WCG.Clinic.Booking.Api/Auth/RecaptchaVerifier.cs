//*************************************************************************************************
//
//  Notes: Verifies Google reCAPTCHA v2 tokens with the siteverify endpoint.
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

using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;

namespace WCG.Clinic.Booking.Api.Auth
{
    public sealed class RecaptchaVerifier : IRecaptchaVerifier
    {
        /********************************************************************************************************
        /* Private properties
        /********************************************************************************************************/
        #region Private properties

        private readonly HttpClient _httpClient;
        private readonly RecaptchaOptions _options;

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
        /// Creates a verifier with its HTTP client and reCAPTCHA settings.
        /// </summary>
        /// <param name="httpClient">The HTTP client used to call the verification endpoint.</param>
        /// <param name="options">The configured reCAPTCHA options.</param>
        public RecaptchaVerifier(HttpClient httpClient, IOptions<RecaptchaOptions> options)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
        }

        #endregion

        /********************************************************************************************************
        /* Public methods
        /********************************************************************************************************/
        #region Public methods

        /// <summary>
        /// Verifies a reCAPTCHA token with Google's site verification endpoint.
        /// </summary>
        /// <param name="recaptchaToken">The reCAPTCHA response token.</param>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        /// <returns><see langword="true"/> when verification succeeds; otherwise, <see langword="false"/>.</returns>
        public async Task<bool> IsHumanAsync(string? recaptchaToken, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(recaptchaToken) || string.IsNullOrWhiteSpace(_options.SecretKey))
            {
                return false;
            }

            using FormUrlEncodedContent content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["secret"] = _options.SecretKey,
                ["response"] = recaptchaToken
            });

            using HttpResponseMessage response = await _httpClient.PostAsync(_options.VerifyUrl, content, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return false;
            }

            RecaptchaVerifyResponse? payload = await response.Content
                .ReadFromJsonAsync<RecaptchaVerifyResponse>(cancellationToken);

            return payload?.Success == true;
        }

        #endregion

        /********************************************************************************************************
        /* Private methods
        /********************************************************************************************************/
        #region Private methods



        #endregion
    }

    internal sealed class RecaptchaVerifyResponse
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

        [JsonPropertyName("success")]
        public bool Success { get; set; }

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
