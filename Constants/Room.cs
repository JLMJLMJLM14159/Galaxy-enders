using static Galaxy_enders.Constants.Room.RoomTypes;

namespace Galaxy_enders.Constants
{
    public class Room
    {
        public RoomTypes RoomType { get; set; }
        public Dictionary<int[], Square> SquaresInTheRoom { get; set; } = [];
        public string Direction { get; set; }
        public enum RoomTypes
        {
            [Up]
            control_room,
            spaceship,
            decompression_chamber,
            merchant_room,
            fountain,
            boss_room,
            empty
        }

        public static string[] FindSectionDirections(RoomTypes roomType, string direction)
        {
            if (roomType == control_room)
            { return ["up", "right", "down", "left"]; }
            if (roomType == spaceship)
            { return []; }
            if (roomType == decompression_chamber)
            { return [direction]; }
            if (roomType == merchant_room)
            { return [OppositeOfDirection(direction)!]; }
            if (roomType == fountain)
            { return ["up", "right", "down", "left"]; }
            if (roomType == boss_room)
            { return [OppositeOfDirection(direction)!]; }
            if (roomType == empty)
            { return []; }

            return [];
        }

        public static string? OppositeOfDirection(string direction)
        { return direction == "up" ? "down" : direction == "right" ? "left" : direction == "down" ? "up" : direction == "left" ? "right" : null; }

        public Room(RoomTypes roomType, string direction)
        {
            RoomType = roomType;
            Direction = direction;

            if (false)
            {

            }
        }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public class UpAttribute : Attribute
    { }

    [AttributeUsage(AttributeTargets.Field)]
    public class RightAttribute : Attribute
    { }

    [AttributeUsage(AttributeTargets.Field)]
    public class DownAttribute : Attribute
    { }

    [AttributeUsage(AttributeTargets.Field)]
    public class LeftAttribute : Attribute
    { }
}