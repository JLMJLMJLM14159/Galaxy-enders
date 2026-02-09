using MemoryPack;
using Vertex;
using static Galaxy_enders.Constants.EnumsAndScripts.DirectionsClass;
using static Galaxy_enders.Constants.EnumsAndScripts.DirectionsClass.Directions;

namespace Galaxy_enders.Constants.Map
{
    [MemoryPackable]
    public partial class Map
    {
        public Grid<Section> Sections { get; set; }
        public Map() { Sections = new(null); }
    }
}