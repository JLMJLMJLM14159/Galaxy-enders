namespace Galaxy_enders.Constants
{
    public struct Location(string whatsThere, bool beenThere = false)
    {
        public string WhatsThere { get; set; } = whatsThere;
        public bool BeenThere { get; set; } = beenThere;
    }
}