namespace Galaxy_enders.Constants
{
    public class Location
    {
        public string WhatsThere { get; set; }
        public Dictionary<int[], Room> Rooms = [];

        public Location(string whatsThere)
        {
            WhatsThere = whatsThere;

            if (WhatsThere == "")
        }
    }
}