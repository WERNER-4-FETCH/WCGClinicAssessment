//*************************************************************************************************
//
//  Notes: Clinic booking API endpoints for clinics, slots, and appointment booking.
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
//  0003     2026-12-09   Werner Daniels      Added admin bookings-by-area endpoint.
//*************************************************************************************************

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WCG.Clinic.Booking.Api.Logging;
using WCG.Clinic.Booking.Core.Auth;
using WCG.Clinic.Booking.Core.Models;
using WCG.Clinic.Booking.Core.Services;

namespace WCG.Clinic.Booking.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/bookings")]
    public sealed class BookingsController : ControllerBase
    {
        /********************************************************************************************************
        /* Private properties
        /********************************************************************************************************/
        #region Private properties

        private readonly IBookingService _bookingService;
        private readonly ILoggerRepository<BookingsController> _logger;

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
        /// Creates the booking endpoints with their service and logger dependencies.
        /// </summary>
        /// <param name="bookingService">The clinic booking application service.</param>
        /// <param name="logger">The typed API logger.</param>
        public BookingsController(IBookingService bookingService, ILoggerRepository<BookingsController> logger)
        {
            _bookingService = bookingService ?? throw new ArgumentNullException(nameof(bookingService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        #endregion

        /********************************************************************************************************
        /* Public methods
        /********************************************************************************************************/
        #region Public methods

        /// <summary>
        /// Returns the clinics available for appointment booking.
        /// </summary>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        /// <returns>An HTTP result containing the available clinics.</returns>
        [Authorize(Roles = AppRoles.Patient)]
        [HttpGet("clinics")]
        public async Task<ActionResult<IReadOnlyList<ClinicSummary>>> GetClinics(CancellationToken cancellationToken)
        {
            try
            {
                IReadOnlyList<ClinicSummary> clinics = await _bookingService.GetClinicsAsync(cancellationToken);
                _logger.LogInfo(LogText.WithUtc($"Clinics loaded. Count={clinics.Count}."));
                return Ok(clinics);
            }
            catch (Exception ex)
            {
                _logger.LogError(LogText.WithUtc("Failed to load clinics."), ex);
                throw;
            }
        }

        /// <summary>
        /// Returns available appointment slots for the requested clinic and date.
        /// </summary>
        /// <param name="clinicId">The clinic identifier.</param>
        /// <param name="date">The appointment date.</param>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        /// <returns>An HTTP result containing the available appointment slots.</returns>
        [Authorize(Roles = AppRoles.Patient)]
        [HttpGet("slots")]
        public async Task<ActionResult<IReadOnlyList<TimeSlot>>> GetAvailableSlots(
            [FromQuery] Guid clinicId,
            [FromQuery] DateOnly date,
            CancellationToken cancellationToken)
        {
            if (clinicId == Guid.Empty)
            {
                _logger.LogError(LogText.WithUtc(
                    "GetAvailableSlots failed. Reason=InvalidRequest. clinicId is required."));
                return BadRequest(new { message = "clinicId is required." });
            }

            try
            {
                IReadOnlyList<TimeSlot> slots = await _bookingService
                    .GetAvailableSlotsAsync(clinicId, date, cancellationToken);

                _logger.LogInfo(LogText.WithUtc(
                    $"Available slots loaded. ClinicId={clinicId}. Date={date:yyyy-MM-dd}. Count={slots.Count}."));
                return Ok(slots);
            }
            catch (Exception ex)
            {
                _logger.LogError(LogText.WithUtc(
                    $"Failed to load available slots. ClinicId={clinicId}. Date={date:yyyy-MM-dd}."), ex);
                throw;
            }
        }

        /// <summary>
        /// Validates and submits an appointment booking request.
        /// </summary>
        /// <param name="request">The appointment booking request.</param>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        /// <returns>An HTTP result containing the booking outcome.</returns>
        [Authorize(Roles = AppRoles.Patient)]
        [HttpPost]
        public async Task<ActionResult<BookAppointmentResult>> Book(
            [FromBody] BookAppointmentRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                BookAppointmentResult result = await _bookingService.BookAsync(request, cancellationToken);

                if (!result.Succeeded)
                {
                    _logger.LogError(LogText.WithUtc(
                        $"Booking failed. Reason={result.FailureReason}. " +
                        $"ClinicId={request?.ClinicId}. Date={request?.AppointmentDate:yyyy-MM-dd}. " +
                        $"StartTime={request?.StartTime:HH:mm}. Detail='{result.ErrorMessage}'."));

                    return result.FailureReason switch
                    {
                        BookingFailureReason.InvalidRequest => BadRequest(result),
                        BookingFailureReason.ClinicNotFound => NotFound(result),
                        BookingFailureReason.DoubleBooking => Conflict(result),
                        BookingFailureReason.SlotNotOffered => BadRequest(result),
                        BookingFailureReason.AppointmentInPast => BadRequest(result),
                        _ => BadRequest(result)
                    };
                }

                _logger.LogInfo(LogText.WithUtc(
                    $"Booking succeeded. ClinicId={request.ClinicId}. Date={request.AppointmentDate:yyyy-MM-dd}. " +
                    $"StartTime={request.StartTime:HH:mm}. Confirmation='{result.ConfirmationMessage}'."));
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(LogText.WithUtc(
                    $"Booking threw an unexpected fault. ClinicId={request?.ClinicId}. " +
                    $"Date={request?.AppointmentDate:yyyy-MM-dd}. StartTime={request?.StartTime:HH:mm}."), ex);
                throw;
            }
        }

        /// <summary>
        /// Returns appointments grouped by clinic area for authorized administrators.
        /// </summary>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        /// <returns>An HTTP result containing appointments grouped by clinic area.</returns>
        [Authorize(Roles = AppRoles.Admin)]
        [HttpGet("admin/by-area")]
        public async Task<ActionResult<IReadOnlyList<AdminBookingsByArea>>> GetBookingsByArea(
            CancellationToken cancellationToken)
        {
            try
            {
                IReadOnlyList<AdminBookingsByArea> areas = await _bookingService
                    .GetBookingsByAreaAsync(cancellationToken);

                int bookingCount = areas.Sum(area => area.Bookings.Count);
                _logger.LogInfo(LogText.WithUtc(
                    $"Admin bookings by area loaded. AreaCount={areas.Count}. BookingCount={bookingCount}."));
                return Ok(areas);
            }
            catch (Exception ex)
            {
                _logger.LogError(LogText.WithUtc("Failed to load admin bookings by area."), ex);
                throw;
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
