//*************************************************************************************************
//
//  Notes: Owns clinic booking validation, availability, and confirmation rules.
//
//  Created by:     Werner Daniels
//  Created date:   2026-12-09
//
//  Change Information
//  ----------------------------------------------------------------------------------------------
//  Number   Date         Changed By          Change
//  ----------------------------------------------------------------------------------------------
//  0001     2026-12-09   Werner Daniels      Created this class. Added this comments section and standardized class comments.
//  0002     2026-12-09   Werner Daniels      Added admin bookings grouped by clinic area/location.
//  0003     2026-12-09   Werner Daniels      Excluded past same-day slots using machine time.
//*************************************************************************************************

using WCG.Clinic.Booking.Core.Contracts;
using WCG.Clinic.Booking.Core.Entities;
using WCG.Clinic.Booking.Core.Models;
using WCG.Clinic.Booking.Core.Scheduling;

namespace WCG.Clinic.Booking.Core.Services
{
    public sealed class BookingService : IBookingService
    {
        /********************************************************************************************************
        /* Private properties
        /********************************************************************************************************/
        #region Private properties

        private readonly IClinicBookingStore _store;
        private readonly Func<DateTime> _nowProvider;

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
        /// Creates a booking service that uses the current machine date and time for validation.
        /// </summary>
        /// <param name="store">The clinic booking persistence store.</param>
        public BookingService(IClinicBookingStore store)
            : this(store, static () => DateTime.Now)
        {
        }

        /// <summary>
        /// Creates a booking service with an injectable clock for deterministic validation.
        /// </summary>
        /// <param name="store">The clinic booking persistence store.</param>
        /// <param name="nowProvider">The provider that supplies the current machine date and time.</param>
        public BookingService(IClinicBookingStore store, Func<DateTime> nowProvider)
        {
            _store = store ?? throw new ArgumentNullException(nameof(store));
            _nowProvider = nowProvider ?? throw new ArgumentNullException(nameof(nowProvider));
        }

        #endregion

        /********************************************************************************************************
        /* Public methods
        /********************************************************************************************************/
        #region Public methods

        /// <summary>
        /// Returns all clinics ordered by name as client-facing summaries.
        /// </summary>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        /// <returns>The clinics available for appointment booking.</returns>
        public async Task<IReadOnlyList<ClinicSummary>> GetClinicsAsync(CancellationToken cancellationToken = default)
        {
            IReadOnlyList<ClinicSite> clinics = await _store.GetClinicsAsync(cancellationToken);

            return clinics
                .OrderBy(clinic => clinic.Name)
                .Select(clinic => new ClinicSummary
                {
                    Id = clinic.Id,
                    Name = clinic.Name,
                    Location = clinic.Location
                })
                .ToList();
        }

        /// <summary>
        /// Returns the unbooked offered time slots for a clinic and date, excluding past same-day times.
        /// </summary>
        /// <param name="clinicId">The clinic identifier.</param>
        /// <param name="appointmentDate">The appointment date.</param>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        /// <returns>The available appointment start times.</returns>
        public async Task<IReadOnlyList<TimeSlot>> GetAvailableSlotsAsync(
            Guid clinicId,
            DateOnly appointmentDate,
            CancellationToken cancellationToken = default)
        {
            ClinicSite? clinic = await _store.GetClinicAsync(clinicId, cancellationToken);
            if (clinic is null)
            {
                return Array.Empty<TimeSlot>();
            }

            DateTime now = _nowProvider();
            DateOnly today = DateOnly.FromDateTime(now);
            if (appointmentDate < today)
            {
                return Array.Empty<TimeSlot>();
            }

            IReadOnlyList<TimeOnly> bookedTimes = await _store
                .GetBookedStartTimesAsync(clinicId, appointmentDate, cancellationToken);

            HashSet<TimeOnly> bookedLookup = bookedTimes.ToHashSet();

            return ClinicDaySchedule.GetOfferedStartTimes()
                .Where(startTime =>
                    !bookedLookup.Contains(startTime) &&
                    !ClinicDaySchedule.IsStartTimeInThePast(appointmentDate, startTime, now))
                .Select(startTime => new TimeSlot { StartTime = startTime })
                .ToList();
        }

        /// <summary>
        /// Validates and persists an appointment booking request.
        /// </summary>
        /// <param name="request">The appointment booking request.</param>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        /// <returns>The outcome of the booking attempt.</returns>
        public async Task<BookAppointmentResult> BookAsync(
            BookAppointmentRequest request,
            CancellationToken cancellationToken = default)
        {
            if (request is null)
            {
                return BookAppointmentResult.Failure(
                    BookingFailureReason.InvalidRequest,
                    "A booking request is required.");
            }

            string patientName = request.PatientName?.Trim() ?? string.Empty;
            if (request.ClinicId == Guid.Empty || string.IsNullOrWhiteSpace(patientName))
            {
                return BookAppointmentResult.Failure(
                    BookingFailureReason.InvalidRequest,
                    "Clinic and patient name are required.");
            }

            DateTime now = _nowProvider();
            DateOnly today = DateOnly.FromDateTime(now);

            if (request.AppointmentDate < today ||
                ClinicDaySchedule.IsStartTimeInThePast(request.AppointmentDate, request.StartTime, now))
            {
                return BookAppointmentResult.Failure(
                    BookingFailureReason.AppointmentInPast,
                    "Appointments cannot be booked in the past.");
            }

            if (!ClinicDaySchedule.IsOfferedStartTime(request.StartTime))
            {
                return BookAppointmentResult.Failure(
                    BookingFailureReason.SlotNotOffered,
                    "The selected time is outside clinic operating hours.");
            }

            ClinicSite? clinic = await _store.GetClinicAsync(request.ClinicId, cancellationToken);
            if (clinic is null)
            {
                return BookAppointmentResult.Failure(
                    BookingFailureReason.ClinicNotFound,
                    "The selected clinic was not found.");
            }

            bool alreadyBooked = await _store
                .IsSlotBookedAsync(request.ClinicId, request.AppointmentDate, request.StartTime, cancellationToken);

            if (alreadyBooked)
            {
                return BookAppointmentResult.Failure(
                    BookingFailureReason.DoubleBooking,
                    "That time slot is already booked.");
            }

            Appointment appointment = new Appointment
            {
                Id = Guid.NewGuid(),
                ClinicId = clinic.Id,
                PatientName = patientName,
                AppointmentDate = request.AppointmentDate,
                StartTime = request.StartTime,
                BookedAtUtc = DateTimeOffset.UtcNow
            };

            try
            {
                await _store.AddAppointmentAsync(appointment, cancellationToken);
            }
            catch (DuplicateAppointmentException)
            {
                return BookAppointmentResult.Failure(
                    BookingFailureReason.DoubleBooking,
                    "That time slot is already booked.");
            }

            // Here we can send a confirmation message for the successful booking to a signed up email address or other communication channel, of the patient.
            // For purposes of assessment this is left out and a visual confirmation is returned to the user in the API response.

            string confirmation =
                $"Booking confirmed for {patientName} at {clinic.Name} " +
                $"on {request.AppointmentDate:yyyy-MM-dd} at {request.StartTime:HH:mm}.";

            return BookAppointmentResult.Success(confirmation);
        }

        /// <summary>
        /// Returns appointments grouped by clinic area for the admin view.
        /// </summary>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        /// <returns>The appointments grouped by clinic area.</returns>
        public async Task<IReadOnlyList<AdminBookingsByArea>> GetBookingsByAreaAsync(
            CancellationToken cancellationToken = default)
        {
            IReadOnlyList<Appointment> appointments = await _store
                .GetAppointmentsWithClinicAsync(cancellationToken);

            return appointments
                .GroupBy(appointment => appointment.Clinic?.Location ?? "Unknown")
                .OrderBy(group => group.Key)
                .Select(group => new AdminBookingsByArea
                {
                    Location = group.Key,
                    Bookings = group
                        .Select(appointment => new AdminBookingItem
                        {
                            AppointmentId = appointment.Id,
                            PatientName = appointment.PatientName,
                            ClinicName = appointment.Clinic?.Name ?? string.Empty,
                            Location = group.Key,
                            AppointmentDate = appointment.AppointmentDate,
                            StartTime = appointment.StartTime,
                            BookedAtUtc = appointment.BookedAtUtc
                        })
                        .ToList()
                })
                .ToList();
        }

        #endregion

        /********************************************************************************************************
        /* Private methods
        /********************************************************************************************************/
        #region Private methods



        #endregion
    }
}
