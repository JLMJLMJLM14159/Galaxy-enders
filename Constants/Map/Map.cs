using MemoryPack;
using static Galaxy_enders.Constants.EnumsAndScripts.DirectionsClass;
using static Galaxy_enders.Constants.EnumsAndScripts.DirectionsClass.Directions;

namespace Galaxy_enders.Constants.Map
{
    [MemoryPackable]
    public partial class Map
    {
        public List<Section> Sections { get; set; }
        public Map() { Sections = [new(0, 0, true)]; }

        public int? FindSection(Character character)
        {
            CharacterCoord characterCoord = character.CharacterCoord;

            foreach (Section section in Sections)
            {
                if (section.HowFarOut == characterCoord.HowFarOut
                && section.Placement == characterCoord.Placement)
                {
                    return Sections.IndexOf(section);
                }
            }
            return null;
        }

        public static (int, int, (int, int)) FindAdjacentSection(int howFarOut, int placement, Directions direction, (int, int) coord)
        {
            List<List<Directions>> potentialSections = [];
            int totalSections;
            int newHowFarOut;
            int newPlacement;

            if (howFarOut > 0)
            {
                totalSections = ((howFarOut * 2 + 1) * (howFarOut * 2 + 1)) - ((howFarOut * 2 - 1) * (howFarOut * 2 - 1));

                for (int i = 0; i < totalSections; i++)
                {
                    potentialSections.Add([]);

                    if (howFarOut >= i)
                    { potentialSections[^1].Add(up); }
                    if (howFarOut * 3 >= i && i >= howFarOut)
                    { potentialSections[^1].Add(right); }
                    if (howFarOut * 5 >= i && i >= howFarOut * 3)
                    { potentialSections[^1].Add(down); }
                    if (howFarOut * 7 >= i && i >= howFarOut * 5)
                    { potentialSections[^1].Add(left); }
                    if (totalSections - 1 >= i && i >= howFarOut * 7)
                    { potentialSections[^1].Add(up); }
                }

                newHowFarOut = howFarOut;
                newPlacement = placement;

                if (!potentialSections[placement].Contains(direction))
                {
                    if (potentialSections[placement].Contains(up))
                    {
                        if (placement < totalSections / 2)
                        {
                            if (direction == right) { newPlacement++; }
                            if (direction == left)
                            {
                                if (placement == 0) { newPlacement = totalSections - 1; }
                                else { newPlacement--; }
                            }
                        }
                        else
                        {
                            if (direction == right)
                            {
                                if (placement == totalSections - 1) { newPlacement = 0; }
                                else { newPlacement++; }
                            }
                            if (direction == left) { newPlacement--; }
                        }
                    }
                    if (potentialSections[placement].Contains(right))
                    {
                        if (direction == down) { newPlacement++; }
                        if (direction == up) { newPlacement--; }
                    }
                    if (potentialSections[placement].Contains(down))
                    {
                        if (direction == left) { newPlacement++; }
                        if (direction == right) { newPlacement--; }
                    }
                    if (potentialSections[placement].Contains(left))
                    {
                        if (direction == up) { newPlacement++; }
                        if (direction == down) { newPlacement--; }
                    }
                }
                else
                {
                    if (direction == up && placement < totalSections / 2)
                    { newHowFarOut++; }
                    if (direction == right)
                    { newPlacement += 2; newHowFarOut++; }
                    if (direction == down)
                    { newPlacement += 4; newHowFarOut++; }
                    if (direction == left)
                    { newPlacement += 6; newHowFarOut++; }
                    if (direction == up && placement > totalSections / 2)
                    { newPlacement += 8; newHowFarOut++; }
                }
            }
            else
            {
                newHowFarOut = 1;
                newPlacement = placement;

                if (direction == up)
                { newPlacement = 0; }
                if (direction == right)
                { newPlacement = 2; }
                if (direction == down)
                { newPlacement = 4; }
                if (direction == left)
                { newPlacement = 6; }
            }

            int x = coord.Item1;
            int y = coord.Item2;
            int newX = x;
            int newY = y;

            if (direction == up)
            { newX = x; newY = 18; }
            if (direction == right)
            { newX = 1; newY = y; }
            if (direction == down)
            { newX = x; newY = 1; }
            if (direction == left)
            { newX = 18; newY = y; }

            return (newHowFarOut, newPlacement, (newX, newY));
        }
    }
}