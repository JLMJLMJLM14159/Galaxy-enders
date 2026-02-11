using MemoryPack;
using Vertex;

namespace Galaxy_enders.Constants.Map
{
    [MemoryPackable]
    public partial class Map
    {
        public Grid<Section> Sections { get; set; }
        public Map() { Sections = new(null); Sections[new(0, 0)] = new(true, (0, 0), this); }
    }
}