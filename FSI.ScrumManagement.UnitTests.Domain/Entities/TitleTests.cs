using FSI.ScrumManagement.Domain.Entities;
using FSI.ScrumManagement.Domain.Exceptions;
using FluentAssertions;

namespace FSI.ScrumManagement.UnitTests.Domain.Entities
{
    public class TitleTests
    {
        [Fact]
        public void Should_Throw_Exception_When_Title_Is_Empty()
        {
            Action act = () => new Title("");

            act.Should().Throw<DomainException>()
               .WithMessage("Título obrigatório");
        }

        [Fact]
        public void Should_Throw_Exception_When_Title_Exceeds_200_Characters()
        {
            // Arrange
            var longTitle = new string('a', 201);

            // Act
            Action act = () => new Title(longTitle);

            // Assert
            act.Should().Throw<DomainException>()
               .WithMessage("Título muito longo");
        }

        [Fact]
        public void Should_Be_Equal_When_Values_Are_Identical()
        {
            // Arrange & Act
            var title1 = new Title("Mesmo Texto");
            var title2 = new Title("Mesmo Texto");

            // Assert
            title1.Should().Be(title2);
        }
    }
}