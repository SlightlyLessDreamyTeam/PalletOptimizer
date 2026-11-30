using Microsoft.AspNetCore.Mvc;
using PackMan.Models;
using PackMan.Repositories;

namespace PackMan.Controllers;

public class OrdersController : Controller {

  public readonly IOrderRepository _orderRepository;

  public OrdersController(IOrderRepository orderRepository) {
    _orderRepository = orderRepository;
  }

  public IActionResult Orders() {

    return View(_orderRepository.GetAllOrders());
  }

}

