namespace Galaxy_enders.Constants
{
    public class Room
    {
        public string RoomType { get; set; }

        public Dictionary<int[], string> StuffInTheRoom { get; set; } = [];

        public Room(string roomType)
        {
            RoomType = roomType;

            if (false)
            {
                
            }
        }
    }
}