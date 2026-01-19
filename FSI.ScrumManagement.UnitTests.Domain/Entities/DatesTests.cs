using FSI.ScrumManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSI.ScrumManagement.UnitTests.Domain.Entities
{
    public class DatesTests
    {
        [Fact]
        public void Should_Mark_Finished_With_Current_Time_And_ActualEnd()
        {
            // Arrange
            var dates = Dates.Now();

            // Act
            var finishedDates = dates.MarkFinished();

            // Assert
            finishedDates._actualEnd.Should().NotBeNull();
            finishedDates._updated.Should().BeCloseTo(DateTime.Now, TimeSpan.FromSeconds(1));
        }

        [Fact]
        public void Touch_Should_Only_Update_UpdatedDate()
        {
            // Arrange
            var initialDate = new DateTime(2025, 1, 1);
            var dates = new Dates(initialDate, initialDate, null, null);

            // Act
            var touchedDates = dates.Touch();

            // Assert
            touchedDates._created.Should().Be(initialDate);
            touchedDates._updated.Should().BeAfter(initialDate);
        }
    }
}