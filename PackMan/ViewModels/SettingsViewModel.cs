using System.ComponentModel.DataAnnotations;

namespace PackMan.ViewModels {
  public class SettingsViewModel {
    [Range(1,10, ErrorMessage = "Der skal være min. 1 Plads")]
    public int MaxPalletPlaces { get; set; } = 5;

    [Range (0,150, ErrorMessage ="Kan ikke være negativ eller over x")]
    public int RotateMaxKg { get; set; } = 100;

    [Range(0,50, ErrorMessage = "Skal være over 0 og under 50 mm")]
    public int EndPlate { get; set; } = 30;

    public int Id { get; set; }
  }
}
