namespace Galaxy_enders.Constants
{
    public class Character
    {
        public int HowFarOut { get; set; }
        public int Placement { get; set; }
        public string Coord { get; set; }
        public int Level { get; set; }
        public int Xp { get; set; }
        public int Hp { get; set; }
        public int MaxHp { get; set; }
        public int Gold { get; set; }
        public List<string> Potions { get; set; }
        public List<string> Artifacts { get; set; }
        public List<string> Inventory { get; set; }

        public Character
        (
            int howFarOut,
            int placement,
            string coord,
            int level,
            int xp,
            int hp,
            int maxHp,
            int gold,
            List<string> potions,
            List<string> artifacts,
            List<string> inventory
        )
        {
            HowFarOut = howFarOut;
            Placement = placement;
            Coord = coord;
            Level = level;
            Xp = xp;
            Hp = hp;
            MaxHp = maxHp;
            Gold = gold;
            Potions = potions;
            Artifacts = artifacts;
            Inventory = inventory;
        }

        public Character()
        {
            Random random = new();
            HowFarOut = 0;
            Placement = 0;
            Coord = $"{random.Next(0, 2) + 9} {random.Next(0, 2) + 9}";
            Level = 0;
            Xp = 0;
            Hp = 500;
            MaxHp = 500;
            Gold = 100;
            Potions = [];
            Artifacts = [];
            Inventory = [];
        }

        public void GoSomewhere(int howFarOut, int placement, string coord)
        {
            HowFarOut = howFarOut;
            Placement = placement;
            Coord = coord;
        }
    }
}