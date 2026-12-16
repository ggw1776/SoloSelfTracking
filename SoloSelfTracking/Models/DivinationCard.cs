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
            {
                IconUrl = "/img/item/div/" + iconUrl;
            }
            else
            {
                IconUrl = "/img/item/div/TwinProphecyKeystone_(AtlasTrees)_passive_skill_icon.png";
            }
        }
    }
}
