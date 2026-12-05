namespace SoloSelfTracking.Models
{
    public class ShippingRecord : KillRecord
    {
        public int CrimsonOre { get; set; }
        public int OrichalcumOre { get; set; }
        public int AmberOre { get; set; }
        public int BismuthOre { get; set; }
        public int VerisiumOre { get; set; }
        public int CrimsonBar { get; set; }
        public int OrichalcumBar { get; set; }
        public int AmberBar { get; set; }
        public int BismuthBar { get; set; }
        public int VerisiumBar { get; set; }

        public int  Wheat { get; set; }
        public int Corn { get; set; }
        public int Pumpkin { get; set; }
        public int Orgourd{ get; set; }
        public int Zanthimum  { get; set; }
        public int Dust { get; set;  }
        public bool QuotaOne { get; set; }
        public bool QuotaTwo { get; set; }
        public bool QuotaThree { get; set; }
    }
}
