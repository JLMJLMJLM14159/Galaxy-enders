using System;
using System.Collections.Generic;

namespace Galaxy_enders.Constants
{
    public class Section
    {
        public string SaveSlot { get; set; }
        public int HowFarOut { get; set; }
        public int Placement { get; set; }
        public bool BeenThere { get; set; }
        public Dictionary<string, Location> Locations { get; set; }

        public Section(string saveSlot, int howFarOut, int placement, bool beenThere)
        {
            SaveSlot = saveSlot;
            HowFarOut = howFarOut;
            Placement = placement;
            BeenThere = beenThere;
            Locations = new Dictionary<string, Location>();

            var random = new Random();
            string[] options = [ "empty", "mystery", "merchant", "civilisation", "elite" ];
            double[] weights = [ 0.75, 0.1, 0.04, 0.04, 0.07 ];

            for (int i = 0; i < 20; i++)
            {
                for (int j = 0; j < 20; j++)
                {
                    string coord = $"{i} {j}";
                    if ((i == 0 || i == 19 || j == 0 || j == 19) && !Locations.ContainsKey(coord))
                    {
                        Locations[coord] = new Location("boss");
                    }
                    else if (!(i == 0 || i == 19 || j == 0 || j == 19))
                    {
                        double rand = random.NextDouble();
                        double cumulative = 0.0;
                        string selected = "empty";
                        
                        for (int k = 0; k < options.Length; k++)
                        {
                            cumulative += weights[k];
                            if (rand < cumulative)
                            {
                                selected = options[k];
                                break;
                            }
                        }
                        
                        Locations[coord] = new Location(selected);
                    }
                }
            }
        }
    }
}