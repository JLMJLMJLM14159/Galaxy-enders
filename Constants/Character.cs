namespace Galaxy_enders.Constants
{
    public class Character
    {
        public int HowFarOut { get; set; }
        public int Placement { get; set; }
        public string Coord { get; set; }
        public int Hp { get; set; }
        public int MaxHp { get; set; }
        public int Gold { get; set; }
        public List<string> Potions { get; set; }
        public List<string> Artifacts { get; set; }
        public List<string> Inventory { get; set; }

        public Character(int howFarOut, int placement, string coord, int hp, int maxHp, int gold, 
                   List<string> potions, List<string> artifacts, List<string> inventory)
        {
            HowFarOut = howFarOut;
            Placement = placement;
            Coord = coord;
            Hp = hp;
            MaxHp = maxHp;
            Gold = gold;
            Potions = potions;
            Artifacts = artifacts;
            Inventory = inventory;
        }

        public void Tp(int howFarOut, int placement)
        {
            // define tp-ing
        }
    }
}