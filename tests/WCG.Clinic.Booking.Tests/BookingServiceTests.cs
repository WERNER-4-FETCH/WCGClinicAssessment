//*************************************************************************************************
//
//  Notes: Critical unit coverage for clinic booking double-booking prevention.
//
//  Created by:     Werner Daniels
//  Created date:   2026-12-09
//
//  Change Information
//  ----------------------------------------------------------------------------------------------
//  Number   Date         Changed By          Change
//  ----------------------------------------------------------------------------------------------
//  0001     2026-12-09   Werner Daniels      Created this class. Added this comments section and standardized class comments.
//  0002     2026-12-09   Werner Daniels      Added first-success then same-slot retry rejection test.
//  0003     2026-12-09   Werner Daniels      Updated clock provider to DateTime for past-slot rules.
//*************************************************************************************************

using Moq;
using WCG.Clinic.Booking.Core.Contracts;
using WCG.Clinic.Booking.Core.Entities;
using WCG.Clinic.Booking.Core.Models;
using WCG.Clinic.Booking.Core.Services;

namespace WCG.Clinic.Booking.Tests
{
    public sealed class BookingServiceTests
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
        /// Verifies that an occupied clinic slot is rejected without persisting another appointment.
        /// </summary>
        /// <returns>A task representing the asynchronous test operation.</returns>
        [Fact]
        public async Task BookAsync_RejectsDoubleBooking_ForSameClinicDateAndTime()
        {
            Guid clinicId = Guid.NewGuid();
            DateOnly appointmentDate = new DateOnly(2026, 12, 15);
            TimeOnly startTime = new TimeOnly(10, 0);

            Mock<IClinicBookingStore> store = new Mock<IClinicBookingStore>(MockBehavior.Strict);
            store
                .Setup(s => s.GetClinicAsync(clinicId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ClinicSite
                {
                    Id = clinicId,
                    Name = "Cape Town Wellness Clinic",
                    Location = "Cape Town"
                });
            store
                .Setup(s => s.IsSlotBookedAsync(clinicId, appointmentDate, startTime, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            BookingService sut = new BookingService(store.Object, () => new DateTime(2026, 12, 9, 8, 0, 0));

            BookAppointmentResult result = await sut.BookAsync(new BookAppointmentRequest
            {
                ClinicId = clinicId,
                PatientName = "Thabo Molefe",
                AppointmentDate = appointmentDate,
                StartTime = startTime
            });

            Assert.False(result.Succeeded);
            Assert.Equal(BookingFailureReason.DoubleBooking, result.FailureReason);
            store.Verify(
                s => s.AddAppointmentAsync(It.IsAny<Appointment>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }

        /// <summary>
        /// Verifies the first booking for a slot is persisted, then a retry for the same slot is rejected.
        /// </summary>
        /// <returns>A task representing the asynchronous test operation.</returns>
        [Fact]
        public async Task BookAsync_AllowsFirstBooking_ThenRejectsRetryForSameSlot()
        {
            Guid clinicId = Guid.NewGuid();
            DateOnly appointmentDate = new DateOnly(2026, 12, 15);
            TimeOnly startTime = new TimeOnly(10, 0);
            bool slotTaken = false;

            Mock<IClinicBookingStore> store = new Mock<IClinicBookingStore>(MockBehavior.Strict);
            store
                .Setup(s => s.GetClinicAsync(clinicId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ClinicSite
                {
                    Id = clinicId,
                    Name = "Cape Town Wellness Clinic",
                    Location = "Cape Town"
                });
            store
                .Setup(s => s.IsSlotBookedAsync(clinicId, appointmentDate, startTime, It.IsAny<CancellationToken>()))
                .Returns((Guid _, DateOnly _, TimeOnly _, CancellationToken _) => Task.FromResult(slotTaken));
            store
                .Setup(s => s.AddAppointmentAsync(It.IsAny<Appointment>(), It.IsAny<CancellationToken>()))
                .Callback(() => slotTaken = true)
                .Returns(Task.CompletedTask);

            BookingService sut = new BookingService(store.Object, () => new DateTime(2026, 12, 9, 8, 0, 0));

            BookAppointmentRequest request = new BookAppointmentRequest
            {
                ClinicId = clinicId,
                PatientName = "Thabo Molefe",
                AppointmentDate = appointmentDate,
                StartTime = startTime
            };

            BookAppointmentResult firstResult = await sut.BookAsync(request);
            Assert.True(firstResult.Succeeded);
            Assert.False(string.IsNullOrWhiteSpace(firstResult.ConfirmationMessage));

            BookAppointmentResult retryResult = await sut.BookAsync(request);
            Assert.False(retryResult.Succeeded);
            Assert.Equal(BookingFailureReason.DoubleBooking, retryResult.FailureReason);

            store.Verify(
                s => s.AddAppointmentAsync(It.IsAny<Appointment>(), It.IsAny<CancellationToken>()),
                Times.Once);
        }

        #endregion

        /********************************************************************************************************
        /* Private methods
        /********************************************************************************************************/
        #region Private methods



        #endregion
    }
}
