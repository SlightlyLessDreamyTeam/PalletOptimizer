using PackMan.Models;

namespace PackMan.Algorithm {
  public class RearrangeElements {
    public List<(int PalleTypeId, List<Element>)> ReorderElements(
     List<(int PalleTypeId, List<Element>)> pallets) {

      var reorderedPallets = new List<(int PalleTypeId, List<Element>)>();

      foreach (var pallet in pallets) {

        List<Element> reorderedElements;

        switch (pallet.Item2.Count) {

          case 5:
            reorderedElements = [
              pallet.Item2[0], // P1
              pallet.Item2[4], // P5
              pallet.Item2[1], // P2
              pallet.Item2[3], // P4
              pallet.Item2[2]  // P3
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
              pallet.Item2[4],
              pallet.Item2[2]
            ];
            break;

          case 2:
            reorderedElements = [
              pallet.Item2[1],
              pallet.Item2[3]
            ];
            break;

          case 1:
            reorderedElements = [
              pallet.Item2[2]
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
  }
}
