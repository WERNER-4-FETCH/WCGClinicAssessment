//*************************************************************************************************
//
//  Notes: Accepts client-side fault reports and writes them to the local NLog files.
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

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WCG.Clinic.Booking.Api.Logging;
using WCG.Clinic.Booking.Core.Models;

namespace WCG.Clinic.Booking.Api.Controllers
{
    [ApiController]
    [AllowAnonymous]
    [Route("api/client-errors")]
    public sealed class ClientErrorsController : ControllerBase
    {
        /********************************************************************************************************
        /* Private properties
        /********************************************************************************************************/
        #region Private properties

        private readonly ILoggerRepository<ClientErrorsController> _logger;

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
        /// Creates the client-error endpoint with its typed logger.
        /// </summary>
        /// <param name="logger">The typed API logger.</param>
        public ClientErrorsController(ILoggerRepository<ClientErrorsController> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        #endregion

        /********************************************************************************************************
        /* Public methods
        /********************************************************************************************************/
        #region Public methods

        /// <summary>
        /// Validates and records a client-side fault report.
        /// </summary>
        /// <param name="report">The client-side fault report.</param>
        /// <returns>An HTTP result indicating whether the report was accepted.</returns>
        [HttpPost]
        public IActionResult Report([FromBody] ClientErrorReport? report)
        {
            if (report is null || string.IsNullOrWhiteSpace(report.Source) || string.IsNullOrWhiteSpace(report.Message))
            {
                return BadRequest();
            }

            _logger.LogError(LogText.WithUtc(
                $"Client fault. Source='{report.Source}'. " +
                $"OccurredAtUtc='{report.OccurredAtUtc:O}'. " +
                $"Message='{report.Message}'. " +
                $"Detail='{report.Detail}'."));

            return Ok();
        }

        #endregion

        /********************************************************************************************************
        /* Private methods
        /********************************************************************************************************/
        #region Private methods



        #endregion
    }
}
