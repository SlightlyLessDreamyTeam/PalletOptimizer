using System;
using System.Collections.Generic;
using System.Text;
using Moq;
using PackMan.Repositories;
using PackMan.Models;

namespace PackMan.Test.InfrastructureTest {

  // En Mock<IBookRepository> fungerer som et rigtige BookRepository:
  //   Id tildeles fra 0 og opefter, GetAll() returnerer kopi, og Add, Update og Delete
  //   ændrer den underliggende liste. Dermed kan tests både læse og skrive.
  public static class MockPalletRepository {

    public static Mock<IPalletRepository> Create(params Pallet[] pallets) {
      List<Pallet> stored = [];
      int nextId = 0;

      foreach (Pallet pallet in pallets) {
        pallet.Id = nextId++;
        stored.Add(pallet);
      }

      Mock<IPalletRepository> mock = new();

      mock.Setup(r => r.GetPalletById(It.IsAny<int>()))
       .Returns((int id) => stored.FirstOrDefault(p => p.Id == id));

      mock.Setup(r => r.GetAllPallets())
        .Returns(() => stored.ToList());

      mock.Setup(r => r.AddPallet(It.IsAny<Pallet>()))
        .Callback<Pallet>(pallet =>
        {
          pallet.Id = nextId++;
          stored.Add(pallet);
                });


      mock.Setup(r => r.UpdatePallet(It.IsAny<Pallet>()))
        .Callback<Pallet>(pallet =>
        {
          Pallet? existing = stored.FirstOrDefault(p => p.Id == pallet.Id);
          if (existing is not null) {
            stored.Remove(existing);
            stored.Add(pallet);
          }
        });

      mock.Setup(r => r.DeletePallet(It.IsAny<int>()))
        .Callback<int>(id =>
        {
          Pallet? pallet = stored.FirstOrDefault(p => p.Id == id);
          if (pallet is not null) {
            stored.Remove(pallet);
          }
        });

      return mock;
    }
  }
}
