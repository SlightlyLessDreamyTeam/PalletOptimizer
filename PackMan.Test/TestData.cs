using PackMan.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PackMan.Test {
  public class TestData {
    public static Order CreateOrder() {
      return new Order { 
        RefOrderId = 543
      };
    }

    public static Pallet CreatePallet() {
      return new Pallet {
        Description = "Standard Pallet",
        Length = 120,
        Width = 80,
        
        Weight = 25,
        MaxWeight = 1000,
        Overhang = 0,
        AirBetweenElements = 10,
        IsActive = true
      };
    }

    public static Element CreateElement(Order order) {
      return new Element {
        Rotate = Element.RotateableEnum.yes,
        //RequireSpecialPallet = false,
        Length = 10,
        Width = 20,
        Height = 30,
        Weight = 40,
        Series = "Serie A",
        Brand = "Velux",
        Order = order
      };
    }
  }
}
