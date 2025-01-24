using NUnit.Framework;
using UniversiteDomain.DataAdapters;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.UeExceptions;
using UniversiteDomain.UseCases.UeUseCases.Create;
using Moq;


namespace UniversiteDomainUnitTests;

public class UeUnitTest
{
   
  [Test]
    public async Task CreateUe_ShouldCreateUe_WhenDataIsValid()
    {
        // Arrange
        var mockUeRepository = new Mock<IUeRepository>();
        mockUeRepository.Setup(repo => repo.CreateAsync(It.IsAny<Ue>()))
                        .ReturnsAsync((Ue ue) => ue);

        var createUeUseCase = new CreateUeUseCase(mockUeRepository.Object);
        string validNumUe = "UE123";
        string validIntitule = "Programmation";

        // Act
        var result = await createUeUseCase.ExecuteAsync(validNumUe, validIntitule);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.NumeroUe, Is.EqualTo(validNumUe));
        Assert.That(result.Intitule, Is.EqualTo(validIntitule));

        mockUeRepository.Verify(repo => repo.CreateAsync(It.IsAny<Ue>()), Times.Once);
    }


    [Test]
    public void CreateUe_ShouldThrowDuplicateNumUeException_WhenUeWithSameNumUeExists()
    {
      //Arrange
        var mockUeRepository = new Mock<IUeRepository>();
        string existingNumUe = "UE123";
        mockUeRepository.Setup(repo => repo.FindByConditionAsync(e=>e.NumeroUe.Equals(existingNumUe)))
            .ReturnsAsync(new List<Ue> { new Ue() });
        var createUeUseCase = new CreateUeUseCase(mockUeRepository.Object);


        //Act & Assert
        Assert.ThrowsAsync<DuplicateNumUeException>(async () => await createUeUseCase.ExecuteAsync(existingNumUe, "Programmation"));

    }


    [Test]
    public void CreateUe_ShouldThrowInvalidIntituleUeException_WhenIntituleIsShort()
    {
      //Arrange
        var mockUeRepository = new Mock<IUeRepository>();
        var createUeUseCase = new CreateUeUseCase(mockUeRepository.Object);

        //Act & Assert
        Assert.ThrowsAsync<InvalidIntituleUeException>(async () => await createUeUseCase.ExecuteAsync("UE123", "PO"));
    }
}