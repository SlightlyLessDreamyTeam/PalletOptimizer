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

    //Vi burde gøre generering af pallepakningsplan til en funktion tilhørende order eller er det mere objektorienteret end MVC?
    IAlgorithm PalletPackingPlanGenerator = new Sorting();

    return View(PalletPackingPlanGenerator.Run(order.Elements.ToList()));
  }
}
