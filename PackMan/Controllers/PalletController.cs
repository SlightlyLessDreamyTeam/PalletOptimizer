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
      length = model.length,
      width = model.width,
      Weight = model.Weight,
      MaxWeight = model.MaxWeight,
      Overhang = model.Overhang,
      isActive = model.isActive,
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
      length = pallet.length,
      width = pallet.width,
      Weight = pallet.Weight,
      MaxWeight= pallet.MaxWeight,
      Overhang = pallet.Overhang,
      isActive = pallet.isActive,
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
    pallet.length = model.length;
    pallet.width = model.width;
    pallet.Weight = model.Weight;
    pallet.MaxWeight = model.MaxWeight;
    pallet.Overhang = model.Overhang;
    pallet.isActive = model.isActive;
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
