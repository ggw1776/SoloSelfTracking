using SoloSelfTracking.Enumerations;
using SoloSelfTracking.Utilities;
using System.Security.AccessControl;
using System.Xml.Linq;

namespace SoloSelfTracking.Models
{
    public class Unique : Item
    {
        public List<string> UniqueAffixes = [];

        private const string IconLocation = "/img/item/unique/";

        public Unique(string name, EItemType baseType, string iconUrl = "")
        {
            Name = name;
            BaseType = baseType;
            Rarity = EItemRarity.Unique;

            if (iconUrl != string.Empty)
            {
                IconUrl = IconLocation + iconUrl;
            }
            else
            {
                var icon = ArtLocator.GetUniqueImage(name);
                if (icon != null)
                    IconUrl = IconLocation + icon;
            }

        }
    }
}
