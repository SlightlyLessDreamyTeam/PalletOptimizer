using System.ComponentModel.DataAnnotations;

namespace PackMan.ViewModels {
  public class SettingsViewModel {
    [Range(1,5)]
    public int MaxPalletPlaces { get; set; } = 5;

    [Range (0,100)]
    public int RotateMaxKg { get; set; } = 100;

    [Range(0,50)]
    public int EndPlate { get; set; } = 30;

    public int Id { get; set; }
    public int TransportOrderId { get; set; }
  }
}
