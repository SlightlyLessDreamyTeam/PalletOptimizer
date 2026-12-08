namespace PackMan.Models;

public class Settings {

  public int Id { get; set; }
  public int MaxPalletPlaces { get; set; }
  public int RotateMaxKg { get; set; }
  public int EndPlate { get; set; }

  public int TransportOrderId { get; set; }

  //Reference Navigation Property
  public Order? Order { get; set; }
}


