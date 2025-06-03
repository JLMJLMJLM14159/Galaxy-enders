namespace Galaxy_enders.Constants
{
    public class Map(List<Section> sections)
    {
        public List<Section> Sections = sections;

        public void AddSection(Section section)
        {
            Sections.Add(section);
        }
    }
}