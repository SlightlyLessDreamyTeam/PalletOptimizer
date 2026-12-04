using PackMan.Models;

namespace PackMan.Algorithm {
  public interface IAlgorithm {

    //public List<Element> ManuelHandeling {get; set;}
    //denne kan sørge for at vi ikke skal overføre manuelHåndtering mellem dele af algoritmen, dog hører den kun til i Placelements så IDK??

    //Vi burde omnavngive dette til andet end algoritme??

    public List<Element> SortElements(List<Element> elements);

    public List<(int PalleTypeId, List<Element>)> PlaceElements(List<Element> elements);

    public List<(int PalleTypeId, List<Element>)> ReorderElements(List<(int PalleTypeId, List<Element>)> elements);

    //Burde tage en order som parameter for seperation of concerns
    //hvis vi reelt skal lave et int3erface som abstraherer funktionaliteten væk, burde vi kun have run som en påkrævet metode
    //måke returnere run skal returnere en liste med to lister, altså manuelHandeling og liste med paller samt liste emd elementer
   public List<(int PalleTypeId, List<Element>)> Run (List<Element> elements);

  }
}
