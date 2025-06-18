namespace Galaxy_enders.Constants
{
    public class Map
    {
        public List<Section> Sections;

        public Map(List<Section> sections)
        {
            Sections = sections;
        }

        public Map()
        {
            Sections = [new(0, 0)];
        }

        public void AddSection(Section section)
        {
            Sections.Add(section);
        }

        public int? FindSection(Character character)
        {
            foreach (Section section in Sections)
            {
                if (section.HowFarOut == character.HowFarOut
                && section.Placement == character.Placement)
                {
                    return Sections.IndexOf(section);
                }
            }
            return null;
        }

        public static (int, int, string) FindAdjacentSection(int howFarOut, int placement, string direction, string coord)
        {
            List<List<string>> potentialSections = [];
            int totalSections;
            int newHowFarOut;
            int newPlacement;

            if (howFarOut > 0)
            {
                totalSections = ((howFarOut * 2 + 1) * (howFarOut * 2 + 1)) - ((howFarOut * 2 - 1) * (howFarOut * 2 - 1));

                for (int i = 0; i < totalSections; i++)
                {
                    potentialSections.Add([]);

                    if (i <= howFarOut)
                    { potentialSections[^1].Add("up"); }
                    if (howFarOut * 3 >= i && i >= howFarOut)
                    { potentialSections[^1].Add("right"); }
                    if (howFarOut * 5 >= i && i >= howFarOut * 3)
                    { potentialSections[^1].Add("down"); }
                    if (howFarOut * 7 >= i && i >= howFarOut * 5)
                    { potentialSections[^1].Add("left"); }
                    if (totalSections - 1 >= i && i >= howFarOut * 7)
                    { potentialSections[^1].Add("up"); }
                }

                newHowFarOut = howFarOut;
                newPlacement = placement;

                if (!potentialSections[placement].Contains(direction))
                {
                    if (potentialSections[placement].Contains("up"))
                    {
                        if (placement < totalSections / 2)
                        {
                            if (direction == "right") { newPlacement++; }
                            if (direction == "left")
                            {
                                if (!(placement == 0)) { newPlacement = totalSections - 1; }
                                else { newPlacement--; }
                            }
                        }
                        else
                        {
                            if (direction == "right")
                            {
                                if (!(placement == totalSections - 1)) { newPlacement = 0; }
                                else { newPlacement++; }
                            }
                            if (direction == "left") { newPlacement--; }
                        }
                    }
                    if (potentialSections[placement].Contains("right"))
                    {
                        if (direction == "down") { newPlacement++; }
                        if (direction == "up") { newPlacement--; }
                    }
                    if (potentialSections[placement].Contains("down"))
                    {
                        if (direction == "left") { newPlacement++; }
                        if (direction == "right") { newPlacement--; }
                    }
                    if (potentialSections[placement].Contains("left"))
                    {
                        if (direction == "up") { newPlacement++; }
                        if (direction == "down") { newPlacement--; }
                    }
                }
                else
                {
                    if (direction == "up" && placement < totalSections / 2)
                    { newHowFarOut++; }
                    if (direction == "right")
                    { newPlacement += 2; newHowFarOut++; }
                    if (direction == "down")
                    { newPlacement += 4; newHowFarOut++; }
                    if (direction == "left")
                    { newPlacement += 6; newHowFarOut++; }
                    if (direction == "up" && placement > totalSections / 2)
                    { newPlacement += 8; newHowFarOut++; }
                }
            }
            else
            {
                newHowFarOut = 1;
                newPlacement = placement;

                if (direction == "up")
                { newPlacement = 0; }
                if (direction == "right")
                { newPlacement = 2; }
                if (direction == "down")
                { newPlacement = 4; }
                if (direction == "left")
                { newPlacement = 6; }
            }

            (int x, int y) = DecodeCoord.Execute(coord);
            int newX = x;
            int newY = y;

            if (direction == "up")
            { newX = x; newY = 19; }
            if (direction == "right")
            { newX = 0; newY = y; }
            if (direction == "down")
            { newX = x; newY = 0; }
            if (direction == "left")
            { newX = 19; newY = y; }

            return (newHowFarOut, newPlacement, $"{newX} {newY}");
        }
    }
}