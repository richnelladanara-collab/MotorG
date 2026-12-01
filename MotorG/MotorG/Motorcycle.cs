using System.Collections.Generic;

namespace MotorG
{
    public class Motorcycle
    {
        public string Model { get; set; }
        public decimal DailyRate { get; set; }
        public string Status { get; set; }
        public string Renter { get; set; }
        public string Days { get; set; }
        public string ImagePath { get; set; }
    }

    public static class MotorcycleStore
    {
        public static readonly List<Motorcycle> Motorcycles = new List<Motorcycle>
        {
            new Motorcycle { Model = "Yamaha Aerox", DailyRate = 600m, Status = "Available", Renter = "—", Days = "—" },
            new Motorcycle { Model = "Honda Click", DailyRate = 450m, Status = "Available", Renter = "—", Days = "—", ImagePath = "click.png" },
            new Motorcycle { Model = "Yamaha NMAX", DailyRate = 650m, Status = "Available", Renter = "—", Days = "—", ImagePath = "nmax.png" },
            new Motorcycle { Model = "Honda ADV", DailyRate = 800m, Status = "Available", Renter = "—", Days = "—", ImagePath = "adv.png" },
            new Motorcycle { Model = "Yamaha Sniper", DailyRate = 500m, Status = "Available", Renter = "—", Days = "—" }
        };
    }
}
