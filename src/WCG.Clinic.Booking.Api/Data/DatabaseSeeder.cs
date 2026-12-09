//*************************************************************************************************
//
//  Notes: Creates the LocalDB schema and seeds baseline clinic sites when empty.
//
//  Created by:     Werner Daniels
//  Created date:   2026-12-09
//
//  Change Information
//  ----------------------------------------------------------------------------------------------
//  Number   Date         Changed By          Change
//  ----------------------------------------------------------------------------------------------
//  0001     2026-12-09   Werner Daniels      Created this class. Added this comments section and standardized class comments.
//  0002     2026-12-09   Werner Daniels      Seeded Western Cape clinics only.
//*************************************************************************************************

using Microsoft.EntityFrameworkCore;
using WCG.Clinic.Booking.Core.Entities;

namespace WCG.Clinic.Booking.Api.Data
{
    public static class DatabaseSeeder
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
        /// Ensures the database exists and seeds baseline clinics when none are stored.
        /// </summary>
        /// <param name="dbContext">The clinic booking database context.</param>
        /// <param name="cancellationToken">The token used to cancel the operation.</param>
        public static async Task SeedAsync(ClinicBookingDbContext dbContext, CancellationToken cancellationToken = default)
        {
            await dbContext.Database.EnsureCreatedAsync(cancellationToken);

            if (await dbContext.Clinics.AnyAsync(cancellationToken))
            {
                return;
            }

            dbContext.Clinics.AddRange(
                new ClinicSite
                {
                    Id = Guid.NewGuid(),
                    Name = "Cape Town Wellness Clinic",
                    Location = "Cape Town"
                },
                new ClinicSite
                {
                    Id = Guid.NewGuid(),
                    Name = "Stellenbosch Community Clinic",
                    Location = "Stellenbosch"
                },
                new ClinicSite
                {
                    Id = Guid.NewGuid(),
                    Name = "Paarl Care Centre",
                    Location = "Paarl"
                },
                new ClinicSite
                {
                    Id = Guid.NewGuid(),
                    Name = "George District Clinic",
                    Location = "George"
                });

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        #endregion

        /********************************************************************************************************
        /* Private methods
        /********************************************************************************************************/
        #region Private methods



        #endregion
    }
}
