using MemoryPack;
using Vertex;
using static Galaxy_enders.Constants.Map.Location.LocationTypes;
using static Galaxy_enders.Constants.Map.Location;
using VectorInt;

namespace Galaxy_enders.Constants.Map
{
    [MemoryPackable]
    public partial class Section
    {
        public bool Visited { get; set; }
        public Grid<Location?> Locations { get; set; }

        [MemoryPackConstructor]
        public Section(bool visited, Grid<Location?> locations)
        {
            Visited = visited;
            Locations = locations;
        }

        public Section(bool startingSection, VectorInt2 coordInMap, Map map)
        {
            Visited = false;
            Locations = new((new(0, 0), new(20, 20)));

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
                        int cond2 = Convert.ToInt32(j == 19);
                        int cond3 = Convert.ToInt32(i == 19);
                        int cond4 = Convert.ToInt32(j == 0);
                        int sum = cond1 + cond2 + cond3 + cond4;

                        if (sum == 2) { Locations[coord] = new(not_allowed); }
                        else if (sum == 1)
                        {
                            VectorInt2 lookingAtWhatAdjacentSection;

                            if (j == 0)
                            {
                                lookingAtWhatAdjacentSection = VectorInt2.Down;

                                if (!Grid<Section>.FirstVectorInt2IsFutherAwayFromOriginThanSecondVectorInt2(coordInMap, coordInMap + lookingAtWhatAdjacentSection))
                                {
                                    try { if (map.Sections[coordInMap + lookingAtWhatAdjacentSection].Visited == true) { Locations[coord] = new(not_allowed); } else { Locations[coord] = new(boss); } }
                                    catch { Locations[coord] = new(boss); }
                                }
                                else { Locations[coord] = new(not_allowed); }
                            }
                            else if (i == 19)
                            {
                                lookingAtWhatAdjacentSection = VectorInt2.Right;

                                if (!Grid<Section>.FirstVectorInt2IsFutherAwayFromOriginThanSecondVectorInt2(coordInMap, coordInMap + lookingAtWhatAdjacentSection))
                                {
                                    try { if (map.Sections[coordInMap + lookingAtWhatAdjacentSection].Visited == true) { Locations[coord] = new(not_allowed); } else { Locations[coord] = new(boss); } }
                                    catch { Locations[coord] = new(boss); }
                                }
                                else { Locations[coord] = new(not_allowed); }
                            }
                            else if (j == 19)
                            {
                                lookingAtWhatAdjacentSection = VectorInt2.Up;

                                if (!Grid<Section>.FirstVectorInt2IsFutherAwayFromOriginThanSecondVectorInt2(coordInMap, coordInMap + lookingAtWhatAdjacentSection))
                                {
                                    try { if (map.Sections[coordInMap + lookingAtWhatAdjacentSection].Visited == true) { Locations[coord] = new(not_allowed); } else { Locations[coord] = new(boss); } }
                                    catch { Locations[coord] = new(boss); }
                                }
                                else { Locations[coord] = new(not_allowed); }
                            }
                            else
                            {
                                lookingAtWhatAdjacentSection = VectorInt2.Left;

                                if (!Grid<Section>.FirstVectorInt2IsFutherAwayFromOriginThanSecondVectorInt2(coordInMap, coordInMap + lookingAtWhatAdjacentSection))
                                {
                                    try { if (map.Sections[coordInMap + lookingAtWhatAdjacentSection].Visited == true) { Locations[coord] = new(not_allowed); } else { Locations[coord] = new(boss); } }
                                    catch { Locations[coord] = new(boss); }
                                }
                                else { Locations[coord] = new(not_allowed); }
                            }
                        }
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