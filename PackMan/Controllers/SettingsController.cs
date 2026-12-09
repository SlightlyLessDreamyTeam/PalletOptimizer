using Microsoft.AspNetCore.Mvc;
using PackMan.Models;
using PackMan.Repositories;
using PackMan.ViewModels;

namespace PackMan.Controllers;

public class SettingsController : Controller {

  public readonly IOrderRepository _orderRepository;
  public readonly ISettingsRepository _settingsRepository;

  public SettingsController(IOrderRepository orderRepository, ISettingsRepository settingsRepository) {
    _orderRepository = orderRepository;
    _settingsRepository = settingsRepository;
  }

  public IActionResult Settings(int id) {
    Order order = _orderRepository.GetOrderById(id);
    if (order is null) {
      return NotFound();
    }

    Settings settings = _settingsRepository.GetSettingsById(order.SettingsId);

    if (settings is null) {
      Console.WriteLine("Settings blev ikke fundet");
      return NotFound();
    }

    SettingsViewModel model = new SettingsViewModel {
      Id = settings.Id,
      MaxPalletPlaces = settings.MaxPalletPlaces,
      RotateMaxKg = settings.RotateMaxKg,
      EndPlate = settings.EndPlate
    };
    return View(model);
  }

  [HttpPost]
  public IActionResult Settings(SettingsViewModel model) {

    if (!ModelState.IsValid) {
      return View(model);
    }

    Settings settings = _settingsRepository.GetSettingsById(model.Id);
    if (settings is null) {
      return NotFound();
    }

    settings.MaxPalletPlaces = model.MaxPalletPlaces;
    settings.RotateMaxKg = model.RotateMaxKg;
    settings.EndPlate = model.EndPlate;

    _settingsRepository.UpdateSettings(settings);

    TempData["Message"] = $"Settings til order: {model.Id} er blevet opdateret";

    return RedirectToAction("Orders",  "Orders");
  }

}
