namespace PackMan.Models;

public class Settings {

  public int Id { get; set; }
  public int MaxPalletPlaces { get; set; } = 5;
  public int RotateMaxKg { get; set; } = 100;
  public int EndPlate { get; set; } = 30;

  public int TransportOrderId { get; set; }

  //Reference Navigation Property
  public Order? Order { get; set; }
}


