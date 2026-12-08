using System.Xml;
using Microsoft.AspNetCore.Mvc;
using PackMan.Models;
using PackMan.Repositories;

namespace PackMan.Controllers;

public class ImportController : Controller {
  private readonly IOrderRepository _repository;

  public ImportController(IOrderRepository repository) {
    _repository = repository;
  }

  public IActionResult Import() {
    return View();
  }

  [HttpPost]
  public IActionResult Import(IFormFile file) {
    if (file is null || file.Length == 0) {
      ViewData["ErrorMessage"] = "Vælg en XML-fil, for at importere indholdet";
      return View();
    }

    try {
      XmlReaderSettings settings = new XmlReaderSettings();
      settings.IgnoreComments = true;
      settings.IgnoreWhitespace = true;

      using XmlReader reader = XmlReader.Create(file.OpenReadStream(), settings);
      if (!SaveOrders(reader)){
        ViewData["ErrorMessage"] = "En eller flere ordrer blev ikke tilføjet, da de allerede eksisterer eller der var en fejl i filens format";
        return View();
      }

    }
    catch (XmlException) {
      ViewData["ErrorMessage"] = "Kunne ikke læse fil - tjek at filen er filnavn.xml med korrekt formateret indhold af Ordrer";
      return View();
    }
    catch (IOException) {
      ViewData["ErrorMessage"] = "Kunne ikke læse fil";
      return View();
    }

    TempData["Message"] = $"Ordrer fra filen '{file.FileName}' er blevet tilføjet.";
    return RedirectToAction("Orders", "Orders");
  }


  public bool SaveOrders(XmlReader reader) {
    Order? currentOrder = null;
    Element? currentElement = null;

    reader.MoveToContent();

    while (!reader.EOF) {
      if (reader.NodeType == XmlNodeType.Element) {
        switch (reader.Name) {
          case "Order":
            currentOrder = new Order {
              RefOrderId = int.Parse(
                reader.GetAttribute("RefOrderId")!)
            };
            break;

          case "Element":
            currentElement = new Element();
            break;

          case "ElementId":
            currentElement!.ElementId =
              reader.ReadElementContentAsInt();
            continue;

          case "Rotate":
            currentElement!.Rotate =
              Enum.Parse<Element.RotateableEnum>(
                reader.ReadElementContentAsString(),
                ignoreCase: true);
            continue;

          case "palletType":
            currentElement!.palletType =
              Enum.Parse<Element.PalletType>(
                reader.ReadElementContentAsString());
            continue;

          case "Length":
            currentElement!.Length =
              reader.ReadElementContentAsInt();
            continue;

          case "Width":
            currentElement!.Width =
              reader.ReadElementContentAsInt();
            continue;

          case "Height":
            currentElement!.Height =
              reader.ReadElementContentAsInt();
            continue;

          case "Weight":
            currentElement!.Weight =
              reader.ReadElementContentAsInt();
            continue;

          case "Series":
            currentElement!.Series =
              reader.ReadElementContentAsString();
            continue;

          case "Brand":
            currentElement!.Brand =
              reader.ReadElementContentAsString();
            continue;
        }
      }
      else if (reader.NodeType == XmlNodeType.EndElement) {
        if (reader.Name == "Element" &&
            currentElement != null) {
          currentOrder!.Elements.Add(currentElement);

          currentElement = null;
        }

        if (reader.Name == "Order" &&currentOrder != null) {
          Settings settings = new Settings();
          currentOrder.Settings = settings;

          if (!_repository.AddOrder(currentOrder)) {
            return false;
          }

          currentOrder = null;
        }
      }

      reader.Read();
    }

    return true;
  }
}
