using Microsoft.AspNetCore.Mvc;
using PackMan.Models;
using PackMan.Repositories;

namespace PackMan.Controllers;

public class PackingGuideController : Controller {

  public readonly IOrderRepository _orderRepository;

  public PackingGuideController(IOrderRepository orderRepository) {
    _orderRepository = orderRepository;
  }

  public IActionResult PackingGuide(int id) {
    Order order = _orderRepository.GetOrderById(id);  
    return View(order);
  }
}
