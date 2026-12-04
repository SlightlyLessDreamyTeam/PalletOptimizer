using PackMan.Models;

namespace PackMan.Algorithm;

public class Sorting : IAlgorithm {
  public List<Element> SortElements(List<Element> elements) {
    List<List<Element>> result = new List<List<Element>>();

    // Først roteres relevante elementer som skal roteres
    //TODO: uden at vide hvilken palle kan jeg ikke vurdere om den skal roteres fordi den er for lang - skla håndteres i placering
    //TODO: skal jeg rotere alle elementer så de står på den korteste side for at spare pallemeter? - så skal oversize håndteres af placeres på paller og interface skal ændres, så den har maluelhåndteringsliste
    //TODO: uden at kende palle kan jeg ikke vurdere om et element vil passe, så dette skal ske i palletPlacement. - det betyder at manuelhandeling, ikke skal ligge i denne del af programmet
    foreach (var element in elements) {
      if (element.Rotate == Element.RotateableEnum.forcedRotation) {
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
      return new List<(int PalleTypeId, List<Element>)>();
    }

  public List<(int PalleTypeId, List<Element>)> ReorderElements(List<(int PalleTypeId, List<Element>)> elements) {
      return elements;
    }

  public List<(int PalleTypeId, List<Element>)> Run(List<Element> elements) {
    //proff of concept - fakes a result from order
    List<(int PalleTypeId, List<Element>)> result = new List<(int PalleTypeId, List<Element>)>();
    int palletTypeId = 7;
    int elementIndex = 0;
    List<Element> currentElements = new List<Element>();

    foreach  (Element element in elements) {
      if (elementIndex == 3) {
        elementIndex = 0;
        result.Add((palletTypeId, currentElements));
      }
      currentElements.Add(element);
      elementIndex++;
    }

    if (currentElements.Count != 0) {
      result.Add((palletTypeId, currentElements));
    }

    return result;
  }
}

