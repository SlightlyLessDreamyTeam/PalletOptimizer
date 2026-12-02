using System.ComponentModel.DataAnnotations;


namespace PackMan.Models;
  public class PalletFormViewModel {

    public int Id { get; set; }

    [Required(ErrorMessage = "Er påkrævet.")]
    public Pallet.PalletType palletType {  get; set; }

    [Required(ErrorMessage = "Er påkrævet.")]
    public int Length { get; set; }

    [Required(ErrorMessage = "Er påkrævet.")]
    public int Width { get; set; }

    [Required(ErrorMessage = "Er påkrævet.")]
    public int Height { get; set; }

    [Required(ErrorMessage = "Er påkrævet.")]
    public int Weight { get; set; }

    [Required(ErrorMessage = "Er påkrævet.")]
    public int MaxWeight { get; set; }

    [Required(ErrorMessage = "Er påkrævet.")]
    public int MaxHeight { get; set; }

    [Required(ErrorMessage = "Er påkrævet")]
    public int Overhang {  get; set; }

    [Required(ErrorMessage = "Er påkrævet.")]
    public bool IsActive { get; set; }

    [StringLength(300, ErrorMessage = "Beskrivelse må max. indholde 300 tegn")]
    public string Description { get; set; } = string.Empty;

  }

