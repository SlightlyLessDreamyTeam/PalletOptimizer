using Microsoft.AspNetCore.Mvc;
using Moq;
using PackMan.Controllers;
using PackMan.Models;
using PackMan.Repositories;
using PackMan.Test.InfrastructureTest;
using System;
using System.Collections.Generic;
using System.Text;

namespace PackMan.Test.ControllersTest {
  public class PalletControllerTest {

    [Fact]
    public void PalletControllerReturnsAListOfPallets() {
      //Arrange
      Mock<IPalletRepository> mockRepo = MockPalletRepository.Create(
        new Pallet { Length = 10, Width = 5, IsActive = true },
        new Pallet { Length = 15, Width = 7, IsActive = false }
      );

      PalletController palletController = TestController.WithContext(
        new PalletController(mockRepo.Object));

      //Act
      IActionResult result = palletController.Pallet();

      //Assert
      ViewResult view = Assert.IsType<ViewResult>(result);
      List<Pallet> pallets = Assert.IsAssignableFrom<IEnumerable<Pallet>>(view.Model).ToList();

      Assert.Equal(2, pallets.Count);
      Assert.Equal(10, pallets[0].Length);
      Assert.Equal(15, pallets[1].Length);
    }

    [Fact]
    public void CreatePallet() {
      //Arrange
      Mock<IPalletRepository> mockRepo = MockPalletRepository.Create(
      );

      PalletController palletController = TestController.WithContext(
        new PalletController(mockRepo.Object));

      PalletFormViewModel model = new PalletFormViewModel {
        palletType = Pallet.PalletType.alu,
        Length = 120,
        Width = 80,
        Weight = 25,
        MaxWeight = 1000,
        Overhang = 0,
        IsActive = true,
        Description = "Standard Pallet"
      };

      //Act
      IActionResult result = palletController.Create(model);

      //Assert
      RedirectToActionResult redirect = Assert.IsType<RedirectToActionResult>(result);
      Assert.Equal(nameof(PalletController.Pallet), redirect.ActionName);

      mockRepo.Verify(
        r => r.AddPallet(It.Is<Pallet>(p =>
          p.palletType == model.palletType &&
          p.Length == model.Length &&
          p.Width == model.Width &&
          p.Weight == model.Weight &&
          p.MaxWeight == model.MaxWeight &&
          p.Overhang == model.Overhang &&
          p.IsActive == model.IsActive &&
          p.Description == model.Description
        )),
        Times.Once
        );
    }

    [Fact]
    public void EditPallet() {
      //Arrange

      Pallet pallet = new Pallet {
        palletType = Pallet.PalletType.wood,
        Length = 120,
        Width = 80,
        Weight = 25,
        MaxWeight = 1000,
        Overhang = 0,
        IsActive = true,
        Description = "Standard Pallet"
      };

      Mock<IPalletRepository> mockRepo = MockPalletRepository.Create(pallet
      );

      PalletController palletController = TestController.WithContext(
        new PalletController(mockRepo.Object));

      PalletFormViewModel model = new PalletFormViewModel {
        palletType = Pallet.PalletType.alu,
        Length = 120,
        Width = 67,
        Weight = 25,
        MaxWeight = 1000,
        Overhang = 0,
        IsActive = true,
        Description = "Standard Pallet"
      };

      //Act
      IActionResult result = palletController.Edit(model);

      //Assert
      RedirectToActionResult redirect = Assert.IsType<RedirectToActionResult>(result);
      Assert.Equal(nameof(PalletController.Pallet), redirect.ActionName);

      mockRepo.Verify(r => r.UpdatePallet(It.Is<Pallet>(p =>
          p.palletType == Pallet.PalletType.alu &&
          p.Width == 67

        )),
        Times.Once
        );
      Assert.Equal(Pallet.PalletType.alu, pallet.palletType);
      Assert.Equal(67, pallet.Width);
    }


    [Fact]
    public void DeletePallet() {
      //Arrange
      Pallet pallet = new Pallet {
        palletType = Pallet.PalletType.wood,
        Length = 120,
        Width = 80,
        Weight = 25,
        MaxWeight = 1000,
        Overhang = 0,
        IsActive = true,
        Description = "Standard Pallet"
      };
      Mock<IPalletRepository> mockRepo = MockPalletRepository.Create(pallet
      );
      PalletController palletController = TestController.WithContext(
        new PalletController(mockRepo.Object));

      //Act
      IActionResult result = palletController.Delete(pallet.Id);

      //Assert
      RedirectToActionResult redirect = Assert.IsType<RedirectToActionResult>(result);
      Assert.Equal(nameof(PalletController.Pallet), redirect.ActionName);
      mockRepo.Verify(r => r.DeletePallet(pallet.Id), Times.Once);
    }

  }
}
