using PackMan.Models;

namespace PackMan.Algorithm {
  public interface IAlgorithm {

    public List<List<Element>> SortElements(List<Element> elements);

    public List<(int PalleTypeId, List<Element>)> PlaceElements(List<Element> elements);

    public List<(int PalleTypeId, List<Element>)> ReorderElements(List<(int PalleTypeId, List<Element>)> elements);

   public List<(int PalleTypeId, List<Element>)> Run (List<Element> elements);
  }
}
