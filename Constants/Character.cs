using MessagePack;
using static Galaxy_enders.Constants.Location.LocationTypes;

namespace Galaxy_enders.Constants
{
    [MessagePackObject(keyAsPropertyName: true)]
    public class Character
    {
        public int HowFarOut { get; set; }
        public int Placement { get; set; }
        public (int, int) Coord { get; set; }
        public string? CharacterType { get; set; }
        public int Level { get; set; }
        public int Xp { get; set; }
        public int Hp { get; set; }
        public int MaxHp { get; set; }
        public float AttackMultiplier { get; set; }
        public float ArmourMultiplier { get; set; }
        public float SpeedMultiplier { get; set; }
        public float RangeMultiplier { get; set; }
        public int Gold { get; set; }
        public List<string> Potions { get; set; }
        public List<string> Artifacts { get; set; }
        public List<string> Inventory { get; set; }

        public Character()
        {
            Random random = new();
            HowFarOut = 0;
            Placement = 0;
            Coord = (random.Next(0, 2) + 9, random.Next(0, 2) + 9);
            Level = 0;
            Xp = 0;
            Hp = 500;
            MaxHp = 500;
            AttackMultiplier = 1.0f;
            ArmourMultiplier = 1.0f;
            SpeedMultiplier = 1.0f;
            RangeMultiplier = 1.0f;
            Gold = 100;
            Potions = [];
            Artifacts = [];
            Inventory = [];
        }

        public Map GoSomewhere(int howFarOut, int placement, (int, int) coord, Map map)
        {

            try
            {
                map.Sections[map.FindSection(new() { HowFarOut = howFarOut, Placement = placement })!.Value] =
            map.Sections[map.FindSection(new() { HowFarOut = howFarOut, Placement = placement })!.Value];
            }
            catch { map.Sections.Add(new(howFarOut, placement)); }
            if (map.Sections[map.FindSection(new() { HowFarOut = howFarOut, Placement = placement })!.Value].Locations[coord].WhatsThere == not_allowed)
            { return map; }

            if (howFarOut != HowFarOut)
            {
                for (int j = 1; j <= ((howFarOut * 2 + 1) * (howFarOut * 2 + 1)) - ((howFarOut * 2 - 1) * (howFarOut * 2 - 1)) - 1; j++)
                { map.Sections.RemoveAt(map.FindSection(new() { HowFarOut = HowFarOut, Placement = j })!.Value); }
            }

            HowFarOut = howFarOut;
            Placement = placement;
            Coord = coord;

            if (map.FindSection(this) == null)
            { map.Sections.Add(new(HowFarOut, Placement)); }

            int i = map.Sections[map.FindSection(this)!.Value].Placement;
            List<string> outDirections = [];
            List<string> unavailableDirections = [];
            int totalSections = ((howFarOut * 2 + 1) * (howFarOut * 2 + 1)) - ((howFarOut * 2 - 1) * (howFarOut * 2 - 1));

            if (i <= howFarOut)
            { outDirections.Add("up"); }
            if (howFarOut * 3 >= i && i >= howFarOut)
            { outDirections.Add("right"); }
            if (howFarOut * 5 >= i && i >= howFarOut * 3)
            { outDirections.Add("down"); }
            if (howFarOut * 7 >= i && i >= howFarOut * 5)
            { outDirections.Add("left"); }
            if (totalSections - 1 >= i && i >= howFarOut * 7)
            { outDirections.Add("up"); }

            if (outDirections.Count == 1)
            {
                if (outDirections[0] == "up")
                { unavailableDirections.Add("down"); }
                if (outDirections[0] == "right")
                { unavailableDirections.Add("left"); }
                if (outDirections[0] == "down")
                { unavailableDirections.Add("up"); }
                if (outDirections[0] == "left")
                { unavailableDirections.Add("right"); }
            }

            if (unavailableDirections.Contains("up"))
            {
                foreach (KeyValuePair<(int, int), Location> kvp in map.Sections[map.FindSection(this)!.Value].Locations)
                {
                    int x = kvp.Key.Item1;
                    int y = kvp.Key.Item2;

                    if (y == 0)
                    { map.Sections[map.FindSection(this)!.Value].Locations[kvp.Key].WhatsThere = not_allowed; }
                }
            }
            if (unavailableDirections.Contains("right"))
            {
                foreach (KeyValuePair<(int, int), Location> kvp in map.Sections[map.FindSection(this)!.Value].Locations)
                {
                    int x = kvp.Key.Item1;
                    int y = kvp.Key.Item2;

                    if (x == 19)
                    { map.Sections[map.FindSection(this)!.Value].Locations[kvp.Key].WhatsThere = not_allowed; }
                }
            }
            if (unavailableDirections.Contains("down"))
            {
                foreach (KeyValuePair<(int, int), Location> kvp in map.Sections[map.FindSection(this)!.Value].Locations)
                {
                    int x = kvp.Key.Item1;
                    int y = kvp.Key.Item2;

                    if (y == 19)
                    { map.Sections[map.FindSection(this)!.Value].Locations[kvp.Key].WhatsThere = not_allowed; }
                }
            }
            if (unavailableDirections.Contains("left"))
            {
                foreach (KeyValuePair<(int, int), Location> kvp in map.Sections[map.FindSection(this)!.Value].Locations)
                {
                    int x = kvp.Key.Item1;
                    int y = kvp.Key.Item2;

                    if (x == 0)
                    { map.Sections[map.FindSection(this)!.Value].Locations[kvp.Key].WhatsThere = not_allowed; }
                }
            }

            return map;
        }
    }
}