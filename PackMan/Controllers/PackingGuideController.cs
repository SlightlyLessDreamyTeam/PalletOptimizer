using Microsoft.AspNetCore.Mvc;
using PackMan.Algorithm;
using PackMan.Models;
using PackMan.Repositories;

namespace PackMan.Controllers;

public class PackingGuideController : Controller {

  public readonly IOrderRepository _orderRepository;
  private readonly IPalletRepository _palletRepository;


  public PackingGuideController(IOrderRepository orderRepository, IPalletRepository palletRepository) {
    _orderRepository = orderRepository;
    _palletRepository = palletRepository;

  }

  public IActionResult PackingGuide(int id) {
    Order order = _orderRepository.GetOrderByIdWithElements(id);

    ViewData["OrderNumber"] = order.TransportOrderId;

    Console.WriteLine("elementer i order er " + order.Elements.Count);

    IAlgorithm palletPackingPlanGenerator = new PackingGuideGenerator(_palletRepository);

    List<(int, List<Element>)> result = palletPackingPlanGenerator.Run(order.Elements.ToList());

    ViewData["ManuelHandlingList"] = palletPackingPlanGenerator.ManuelHandling;

    return View(result);
  }
}
