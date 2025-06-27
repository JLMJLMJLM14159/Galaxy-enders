namespace Galaxy_enders.Constants
{
    public class Location
    {
        public string WhatsThere { get; set; }
        public Dictionary<int[], Room> Rooms = [];

        public Location(string whatsThere)
        {
            WhatsThere = whatsThere;

            if (WhatsThere == "mystery")
            {
                
            }
            if (WhatsThere == "merchant")
            {

            }
            if (WhatsThere == "civilisation")
            {
                
            }
            if (WhatsThere == "elite")
            {

            }
            if (WhatsThere == "boss")
            {

            }
        }
    }
}