using Microsoft.Identity.Client;
using PackMan.Models;
using PackMan.Repositories;

namespace PackMan.Algorithm {
  public class Placement : IAlgorithm {
    int _elementsPrPallet = 5;
    IPalletRepository _palletRepository;
    public List<Element> ManuelHandling { get; set; } = [];

    public List<Element> SortElements(List<Element> elements) {
      return elements;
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
        }

        if (newPallet == null) {
          ManuelHandling.Add(element);
        }

        //Lukket pallen hvis pallen er fuld
        if (currentPallet != null) {
          
          result.Add((currentPallet.Id, currentElements));
          currentElements = new List<Element>();
          currentPallet = newPallet;
      }

    }

      return result;
    }
    public Boolean CanAdd(Pallet pallet, List<Element> current, Element candidate) {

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


    public List<(int PalleTypeId, List<Element>)> ReorderElements(List<(int PalleTypeId, List<Element>)> elements) {
      throw new NotImplementedException();
    }

    public List<(int PalleTypeId, List<Element>)> Run(List<Element> elements) {
      throw new NotImplementedException();
    }


  }
}
