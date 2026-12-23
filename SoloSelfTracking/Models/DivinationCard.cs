using SoloSelfTracking.Enumerations;
using SoloSelfTracking.Utilities;

namespace SoloSelfTracking.Models
{
    public class DivinationCard : Item
    {
        private string? description;
        private int? weight;
        public int StackSize { get; set; } = 0;
        public int CardWeight { get; set; } = 0;

        public DivinationCard(string name, string iconUrl = "") 
        {
            Name = name;
            Rarity = EItemRarity.DivinationCard;

            var cardFromJson = ArtLocator.GetDivinationCard(name);
            if (cardFromJson is not null)
            {
                StackSize = cardFromJson.StackSize;
                ImplicitModifiers = cardFromJson.ImplicitModifiers;
                CardWeight = cardFromJson.CardWeight;
                IconUrl = cardFromJson.IconUrl;
            }
            else
            {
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


        public DivinationCard(string name, string iconUrl, int stackSize, string reward, int weight)
        {
            Name = name;
            Rarity = EItemRarity.DivinationCard;
            StackSize = stackSize;
            ImplicitModifiers.Add(reward);
            CardWeight = weight;
            IconUrl = "/img/item/div/" + iconUrl;
        }

        private static List<string> TinkCandidates = [
            "Apocalypse",
            "Brother's Gift",
            "Choking Guilt",
            "Damnation",
            "Desecrated Virtue",
            "Divine Beauty",
            "Divine Justice",
            "Energy Sword",
            "Father's Love",
            "Fire of Unknown Origin",
            "History",
            "Home",
            "House of Mirrors", //tradie card
            "I See Brothers",
            "Lonely Warrior",
            "Love Through Ice",
            "Lucky Bastion",
            "Luminous Trove",
            "Monochrome",
            "One Last Score",
            "Outfoxed",
            "Peaceful Moments",
            "Pearls Before Swine",
            "Reflection of the Heart",
            "Seven Years Bad Luck", //tradie card
            "Succor of the Sinless",
            "The Apothecary",
            "The Chosen",
            "The Demon",
            "The Doctor",
            "The Nurse",
            "The Patient",
            "The Dragon's Heart",
            "The Endless Darkness",
            "The Eye of Terror",
            "The Fiend",
            "The Gulf",
            "The Immortal",
            "The Insane Cat",
            "The Journey",
            "The Mayor",
            "The Miracle",
            "The Price of Devotion",
            "The Price of Loyalty",
            "The Progeny of Lunaris",
            "The Samurai's Eye",
            "The Sephirot",
            "The Slumbering Beast",
            "The Soul",
            "Unrequited Love",
            "Wealth and Power",
            "Winter's Embrace",
            "The Academic",
            "The One That Got Away",
            "Tranquillity",
            "Anarchy's Price",
            "The Formless Sea",
            "The Shieldbearer",
            "Assassin's Gift",
            "The Last Supper"
        ];
        // Just some cards that should probably tink.
        internal static bool IsTink(DivinationCard foundCard)
        {
            return TinkCandidates.Contains(foundCard.Name);
        }
    }
}
