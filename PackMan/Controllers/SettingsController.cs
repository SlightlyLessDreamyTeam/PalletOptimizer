using Microsoft.AspNetCore.Mvc;
using PackMan.Models;
using PackMan.Repositories;

namespace PackMan.Controllers;

public class SettingsController : Controller {

  public readonly IOrderRepository _orderRepository;

  public SettingsController(IOrderRepository orderRepository) {
    _orderRepository = orderRepository;
  }

  public IActionResult Settings(int id) {
    Order order = _orderRepository.GetOrderById(id);
    return View(order);
  }
}
