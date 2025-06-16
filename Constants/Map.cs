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

        public static (int, int, string) FindAdjacentSection(int oldHowFarOut, int oldPlacement, string direction)
        {
            int totalSections = ((oldHowFarOut * 2 + 1) * (oldHowFarOut * 2 + 1)) - ((oldHowFarOut * 2 - 1) * (oldHowFarOut * 2 - 1));
            
        }
    }
}