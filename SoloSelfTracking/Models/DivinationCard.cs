using SoloSelfTracking.Enumerations;

namespace SoloSelfTracking.Models
{
    public class DivinationCard : Item
    {
        public DivinationCard(string name, string iconUrl = "") 
        {
            Name = name;
            Rarity = EItemRarity.DivinationCard;

            if (iconUrl != string.Empty)
                IconUrl = "/img/item/div/" + iconUrl;
        }
    }
}
