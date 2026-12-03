using System.Collections;

namespace PackMan.Models;

public class Pallet {
  public int Id { get; set; }
  public string Description { get; set; } = string.Empty;
  public int Length { get; set; }
  public int Width { get; set; }
  public int Height { get; set; }
  public enum PalletType { wood, euro, alu }
  public PalletType palletType { get; set; }
  public int Weight { get; set; }
  public int MaxWeight { get; set; }
  public int MaxHeight { get; set; }

  public int Overhang { get; set; }
  public int AirBetweenElements { get; set; }
  public bool IsActive { get; set; }
}
