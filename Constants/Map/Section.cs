using MemoryPack;
using static Galaxy_enders.Constants.Map.Location.LocationTypes;
using static Galaxy_enders.Constants.Map.Location;

namespace Galaxy_enders.Constants.Map
{
    [MemoryPackable]
    public partial class Section
    {
        public int HowFarOut { get; set; }
        public int Placement { get; set; }
        public bool StartingSection { get; set; }
        public Dictionary<(int, int), Location?> Locations { get; set; }

        public Section(int howFarOut, int placement, bool startingSection)
        {
            HowFarOut = howFarOut;
            Placement = placement;
            Locations = [];

            for (int i = 0; i < 20; i++) { for (int j = 0; j < 20; j++) { Locations[(i, j)] = null; } }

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
                    { Locations[coord] = new(mystery); }
                    else
                    {
                        int cond1 = Convert.ToInt32(i == 0);
                        int cond2 = Convert.ToInt32(i == 19);
                        int cond3 = Convert.ToInt32(j == 0);
                        int cond4 = Convert.ToInt32(j == 19);
                        int sum = cond1 + cond2 + cond3 + cond4;

                        if (sum == 2) { Locations[coord] = new(not_allowed); }
                        else if (sum == 1) { Locations[coord] = new(boss); }
                        else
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

                            if (selected != null) { Locations[coord] = new(selected.Value); }
                        }
                    }
                }
            }
        }
    }
}