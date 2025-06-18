namespace Galaxy_enders.Constants
{
    public class Character
    {
        public int HowFarOut { get; set; }
        public int Placement { get; set; }
        public string Coord { get; set; }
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
            Coord = $"{random.Next(0, 2) + 9} {random.Next(0, 2) + 9}";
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

        public void GoSomewhere(int howFarOut, int placement, string coord, Game.Game game)
        {
            HowFarOut = howFarOut;
            Placement = placement;
            Coord = coord;

            if (game.Map.FindSection(this) == null)
            { game.Map.AddSection(new(HowFarOut, Placement)); }
        }
    }
}