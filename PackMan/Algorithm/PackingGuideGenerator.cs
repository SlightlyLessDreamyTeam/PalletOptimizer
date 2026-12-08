using Microsoft.Identity.Client;
using PackMan.Models;
using PackMan.Repositories;

namespace PackMan.Algorithm {
  public class PackingGuideGenerator : IAlgorithm {
    private readonly IPalletRepository _palletRepository;
    private Settings settings;

    public PackingGuideGenerator(IPalletRepository palletRepository) {
      _palletRepository = palletRepository;
    }

    public List<Element> ManuelHandling { get; set; } = [];

    public List<Element> SortElements(List<Element> elements) {
      List<List<Element>> result = new List<List<Element>>();

      // Først roteres elemeneter som skal roteres - forcedRotation og elementer står på korteste side
      foreach (var element in elements) {
        if (element.Rotate == Element.RotateableEnum.forcedRotation) {
          (element.Width, element.Height) = (element.Height, element.Width);
        }
        else if (element.Height > element.Width) {
          (element.Width, element.Height) = (element.Height, element.Width);
        }
      }

      // Derefter hierarkisk sortering
      return elements
        .OrderBy(e => e.palletType)
        .ThenBy(e => e.Height)
        .ThenBy(e => e.Width)
        .ToList();
    }

    public List<(int PalleTypeId, List<Element>)> PlaceElements(List<Element> elements) {
      //hent list af palletyper

      List<Pallet> palletypes =
        _palletRepository.GetAllPallets()
        .Where(p => p.IsActive)
        .OrderBy(p => p.Length * p.Width)
        .ToList();

      var result = new List<(int palleTypeId, List<Element>)>();
      Pallet? currentPallet = null;
      List<Element> currentElements = new();


      foreach (var element in elements) {

      //backup palle hvis vi ikke kan tilføje til nuværende palle
        Pallet? newPallet = palletypes.FirstOrDefault(p => CanAdd(p, new List<Element>(), element));

        //Hvis der ikke er instansieret en palle - instansier en palle
        if (currentPallet == null) {
          currentPallet = newPallet;
        }

        //Hvis der er en palle, og du kan tilføje det nuværende element
        if (currentPallet != null && CanAdd(currentPallet, currentElements, element)) {
          currentElements.Add(element);
          continue; //continue, fordi så tjekker den den næste, om den kan lukkes med det samme.
        } else {
            ManuelHandling.Add(element);
            Console.WriteLine($"Element {element.ElementId} could not be placed on any pallet and has been added to manual handling.");
          }




        //Lukket pallen hvis pallen er fuld
        if (currentPallet != null) {

        result.Add((currentPallet.Id, currentElements));
        currentElements = new List<Element>();
        currentPallet = newPallet;

      }
        Console.WriteLine(ManuelHandling.Count);
    }

      if (currentPallet != null && currentElements.Count > 0) {
        result.Add((currentPallet.Id, currentElements));
      }

      return result;
    }
    private Boolean CanAdd(Pallet pallet, List<Element> current, Element candidate) {
      int _elementsPrPallet = 5;

      //Passer palletype til elementerne
      if (pallet.palletType.ToString() != candidate.palletType.ToString())
        return false;

      //er der mere end 5?
      if (current.Count >= _elementsPrPallet) return false;

      //Maxvægt inkl palle overstiges,
      int totalWeight = pallet.Weight + current.Sum(e => e.Weight) + candidate.Weight;
      if (totalWeight > pallet.MaxWeight) return false;

      //Max højde

      //For lang
      if (candidate.Length > pallet.Length + pallet.Overhang) return false;

      //For bred inkl luft
      int totalWidth = current.Sum(e => e.Width) + candidate.Width + (pallet.AirBetweenElements * current.Count);
      if (totalWidth > pallet.Width) return false;

      return true;
    }

    public List<(int PalleTypeId, List<Element>)> ReorderElements(
     List<(int PalleTypeId, List<Element>)> pallets) {

      var reorderedPallets = new List<(int PalleTypeId, List<Element>)>();

      foreach (var pallet in pallets) {

        List<Element> reorderedElements;

        switch (pallet.Item2.Count) {

          case 5:
            reorderedElements = [
              pallet.Item2[0], // P1
              pallet.Item2[4], // P2
              pallet.Item2[1], // P3
              pallet.Item2[3], // P4
              pallet.Item2[2]  // P5
            ];
            break;

          case 4:
            reorderedElements = [
              pallet.Item2[0],
              pallet.Item2[4],
              pallet.Item2[1],
              pallet.Item2[3]
            ];
            break;

          case 3:
            reorderedElements = [
              pallet.Item2[0],
              pallet.Item2[2],
              pallet.Item2[1]
            ];
            break;

          case 2:
            reorderedElements = [
              pallet.Item2[0],
              pallet.Item2[1]
            ];
            break;

          case 1:
            reorderedElements = [
              pallet.Item2[0]
           ];
            break;

          default:
            reorderedElements = pallet.Item2;
            break;
        }
        reorderedPallets.Add((pallet.Item1, reorderedElements));
      }
      return reorderedPallets;
    }

    public List<(int PalleTypeId, List<Element>)> Run(Order order) {
      settings = order.Settings;
      var sortedElements = SortElements(order.Elements.ToList());

      var pallets = PlaceElements(sortedElements);

      var reorderedPallets = ReorderElements(pallets);

      return reorderedPallets;
      //return PlaceElements(SortElements(elements));
    }
  }
}
