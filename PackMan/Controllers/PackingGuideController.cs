using Microsoft.AspNetCore.Mvc;
using PackMan.Algorithm;
using PackMan.Models;
using PackMan.Repositories;

namespace PackMan.Controllers;

public class PackingGuideController : Controller {

  public readonly IOrderRepository _orderRepository;

  public PackingGuideController(IOrderRepository orderRepository) {
    _orderRepository = orderRepository;
  }

  public IActionResult PackingGuide(int id) {
    Order order = _orderRepository.GetOrderByIdWithElements(id);

    ViewData["OrderNumber"] = order.TransportOrderId;

    Console.WriteLine("elementer i order er " + order.Elements.Count);

    IAlgorithm palletPackingPlanGenerator = new Sorting();

    ViewData["ManuelHandelingList"] = palletPackingPlanGenerator.ManuelHandeling;

    return View(palletPackingPlanGenerator.Run(order.Elements.ToList()));
  }
}
