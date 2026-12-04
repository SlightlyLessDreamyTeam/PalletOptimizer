using PackMan.Models;

namespace PackMan.Algorithm {
  public interface IAlgorithm {

    //public List<Element> ManuelHandeling {get; set;}
    //denne kan sørge for at vi ikke skal overføre manuelHåndtering mellem dele af algoritmen, dog hører den kun til i Placelements så IDK??

    //Vi burde omnavngive dette til andet end algoritme??

    public List<Element> SortElements(List<Element> elements);

    public List<(int PalleTypeId, List<Element>)> PlaceElements(List<Element> elements);

    public List<(int PalleTypeId, List<Element>)> ReorderElements(List<(int PalleTypeId, List<Element>)> elements);

    //måke returnere run skal returnere en liste med to lister, altså manuelHandeling og liste med paller samt liste emd elementer
   public List<(int PalleTypeId, List<Element>)> Run (List<Element> elements);

  }
}
