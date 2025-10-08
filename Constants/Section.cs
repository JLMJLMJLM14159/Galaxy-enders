using MessagePack;
using static Galaxy_enders.Constants.Location.LocationTypes;
using static Galaxy_enders.Constants.Location;

namespace Galaxy_enders.Constants
{
    [MessagePackObject(keyAsPropertyName: true)]
    public class Section
    {
        public int HowFarOut { get; set; }
        public int Placement { get; set; }
        public Dictionary<(int, int), Location?> Locations { get; set; }

        public Section(int howFarOut, int placement, bool startingSection)
        {
            HowFarOut = howFarOut;
            Placement = placement;
            Locations = [];

            Random random = new();
            LocationTypes?[] options = [null, mystery, merchant, civilisation, elite];
            double[] weights = [0.5, 0.2, 0.08, 0.08, 0.04];

            for (int i = 0; i < 20; i++)
            {
                for (int j = 0; j < 20; j++)
                {
                    (int, int) coord = (i, j);

                    if (
                        ((i == 9 && i == j) ||
                        (i == 10 && j == 9) ||
                        (i == 9 && j == 10) ||
                        (i == 10 && i == j)) &&
                        startingSection
                    )
                    { Locations[coord] = new Location(mystery); }

                    if ((
                            (i == 0 && j == 0) ||
                            (i == 0 && j == 19) ||
                            (i == 19 && j == 0) ||
                            (i == 19 && j == 19)
                        ) &&
                        !Locations.ContainsKey(coord))
                    { Locations[coord] = new Location(not_allowed); }
                    else if ((i == 0 || i == 19 || j == 0 || j == 19) && !Locations.ContainsKey(coord))
                    { Locations[coord] = new Location(boss); }
                    else if (!(i == 0 || i == 19 || j == 0 || j == 19))
                    {
                        double rand = random.NextDouble();
                        double cumulative = 0.0;
                        LocationTypes? selected = null;

                        for (int k = 0; k < options.Length; k++)
                        {
                            cumulative += weights[k];
                            if (rand < cumulative)
                            {
                                selected = options[k];
                                break;
                            }
                        }

                        if (selected != null)
                        { Locations[coord] = new Location(selected.Value); }
                    }
                }
            }
        }
        
        public Section(int howFarOut, int placement)
        {
            HowFarOut = howFarOut;
            Placement = placement;
            Locations = [];

            Random random = new();
            LocationTypes?[] options = [null, mystery, merchant, civilisation, elite];
            double[] weights = [0.5, 0.2, 0.08, 0.08, 0.04];

            for (int i = 0; i < 20; i++)
            {
                for (int j = 0; j < 20; j++)
                {
                    (int, int) coord = (i, j);
                    
                    if ((
                            (i == 0 && j == 0) ||
                            (i == 0 && j == 19) ||
                            (i == 19 && j == 0) ||
                            (i == 19 && j == 19)
                        ) &&
                        !Locations.ContainsKey(coord))
                    { Locations[coord] = new Location(not_allowed); }
                    else if ((i == 0 || i == 19 || j == 0 || j == 19) && !Locations.ContainsKey(coord))
                    { Locations[coord] = new Location(boss); }
                    else if (!(i == 0 || i == 19 || j == 0 || j == 19))
                    {
                        double rand = random.NextDouble();
                        double cumulative = 0.0;
                        LocationTypes? selected = null;

                        for (int k = 0; k < options.Length; k++)
                        {
                            cumulative += weights[k];
                            if (rand < cumulative)
                            {
                                selected = options[k];
                                break;
                            }
                        }

                        if (selected != null)
                        { Locations[coord] = new Location(selected.Value); }
                    }
                }
            }
        }
    }
}