namespace Galaxy_enders.Constants
{
    public class Location(string whatsThere, bool beenThere = false)
    {
        public string WhatsThere { get; set; } = whatsThere;
        public bool BeenThere { get; set; } = beenThere;

        public void ChangeBeenThere(bool beenThere) { BeenThere = beenThere; }
    }
}