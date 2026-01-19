using FSI.ScrumManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSI.ScrumManagement.UnitTests.Domain.Entities
{
    public class AuditValueTests
    {
        [Fact]
        public void Should_Create_AuditValue_With_Current_Date()
        {
            // Act
            var audit = AuditValue.Create("admin", "Insert Item");

            // Assert
            audit.User.Should().Be("admin");
            audit.Source.Should().Be("System");
            audit.Action.Should().Be("Insert Item");
            audit.Date.Should().BeCloseTo(DateTime.Now, TimeSpan.FromSeconds(1));
        }
    }
}