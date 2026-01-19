using FSI.ScrumManagement.Domain.Entities;
using FSI.ScrumManagement.Domain.Exceptions;
using FluentAssertions;

namespace FSI.ScrumManagement.UnitTests.Domain.Entities
{
    public class BacklogItemTests
    {
        private BacklogItem CreateValidItem()
        {
            return new BacklogItem(
                new BacklogItemId(1),
                new ProjectId(1),
                new Title("Valid Title"),
                new ItemType(1)
            );
        }

        [Fact]
        public void Should_Throw_Exception_When_Moving_To_Sprint_Of_Different_Project()
        {
            // Arrange
            var item = CreateValidItem(); // ProjectId = 1
            var sprint = new Sprint(
                new SprintId(10),
                new ProjectId(2), // Projeto diferente
                new Title("Sprint Outro Projeto"),
                Dates.Now()
            );

            // Act
            Action act = () => item.MoveToSprint(sprint);

            // Assert
            act.Should().Throw<DomainException>()
               .WithMessage("Projetos incompatíveis.");
        }

        [Fact]
        public void Should_Update_SprintId_When_Moving_To_Valid_Sprint()
        {
            // Arrange
            var item = CreateValidItem();
            var sprint = new Sprint(new SprintId(10), new ProjectId(1), new Title("Sprint 1"), Dates.Now());

            // Act
            item.MoveToSprint(sprint);

            // Assert
            item.SprintId.Should().Be(sprint.Id);
        }

        [Fact]
        public void Should_Update_Dates_When_Effort_Is_Updated()
        {
            // Arrange
            var item = CreateValidItem();
            var initialUpdateDate = item.Dates._updated;
            Thread.Sleep(10); // Pequena pausa para garantir diferença no relógio

            // Act
            item.UpdateEffort(8, 2);

            // Assert
            item.Dates._updated.Should().BeAfter(initialUpdateDate);
            // Se o seu Effort tiver propriedades internal, você pode validar o valor aqui
        }
    }
}