using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PackMan.Data;
using PackMan.Models;
using PackMan.Repositories;
using System.ComponentModel.DataAnnotations;
using static PackMan.Models.Pallet;
namespace PackMan.Controllers;

public class PalletController : Controller {
  private readonly IPalletRepository _palletRepo;

  public PalletController(IPalletRepository palletRepo) {

    _palletRepo = palletRepo;
  }

  public IActionResult Pallet() {
    IEnumerable<Pallet> pallets = _palletRepo.GetAllPallets();
    return View(pallets);
  }

  [HttpGet]
  public IActionResult Create() {
    return View(new PalletFormViewModel());
  }

  [HttpPost]
  public IActionResult Create(PalletFormViewModel model) {
    if (!ModelState.IsValid)
      return View(model);

    Pallet pallet = new Pallet {
      palletType = model.palletType,
      Length = model.Length,
      Width = model.Width,
      Weight = model.Weight,
      Height = model.Height,
      MaxWeight = model.MaxWeight,
      MaxHeight = model.MaxWeight,
      Overhang = model.Overhang,
      IsActive = model.IsActive,
      Description = model.Description
    };
    _palletRepo.AddPallet(pallet);

    return RedirectToAction(nameof(Pallet));
  }
  
  [HttpGet]
  public IActionResult Edit(int id) {
    Pallet pallet = _palletRepo.GetPalletById(id);

    if (pallet is null) {
      return NotFound();
    }
    //mapping kan måske undgåes flere steder ved at implementere samme "Copy" metode som Flemse?
    PalletFormViewModel model = new PalletFormViewModel {
      Id = pallet.Id,
      palletType = pallet.palletType,
      Length = pallet.Length,
      Width = pallet.Width,
      Height = pallet.Height,
      Weight = pallet.Weight,
      MaxWeight = pallet.MaxWeight,
      MaxHeight = pallet.MaxHeight,
      Overhang = pallet.Overhang,
      IsActive = pallet.IsActive,
      Description = pallet.Description
    };
      return View(model);
  }

  [HttpPost]
  public IActionResult Edit(PalletFormViewModel model) {
    if (!ModelState.IsValid)
      return View(model);

    Pallet pallet = _palletRepo.GetPalletById(model.Id);

    if (model is null) {
      return NotFound();
    }
    //Igen måske Flemses Copy metode?
    pallet.palletType = model.palletType;
    pallet.Length = model.Length;
    pallet.Width = model.Width;
    pallet.Height = model.Height;
    pallet.Weight = model.Weight;
    pallet.MaxWeight = model.MaxWeight;
    pallet.MaxHeight = model.MaxHeight;
    pallet.Overhang = model.Overhang;
    pallet.IsActive = model.IsActive;
    pallet.Description = model.Description;

      _palletRepo.UpdatePallet(pallet);

    return RedirectToAction(nameof(Pallet));
  }

  [HttpGet]
  public IActionResult Delete(int id) {
    _palletRepo.DeletePallet(id);

    return RedirectToAction(nameof(Pallet));
  }
  
}
