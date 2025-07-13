using MessagePack;
using static Galaxy_enders.Constants.Room.RoomTypes;
using static Galaxy_enders.Constants.Square;
using static Galaxy_enders.Constants.Square.SquareTypes;

namespace Galaxy_enders.Constants
{
    [MessagePackObject(keyAsPropertyName: true)]
    public class Room
    {
        public RoomTypes RoomType { get; set; }
        public Dictionary<(int, int), Square> Squares { get; set; } = [];
        public string Direction { get; set; }
        public enum RoomTypes
        {
            [Up, Right, Down, Left]
            control_room,

            [Up]
            spaceship,

            [Up, Down]
            decompression_chamber,

            [Down]
            merchant_room,

            [Up, Right, Down, Left]
            fountain,

            [Down]
            battle_room,

            [Down]
            boss_room,

            [Up, Down]
            corridor,

            [Up, Right]
            turn,

            [Up, Right, Left]
            junction,

            [Up, Right, Down, Left]
            intersection,

            empty
        }

        public static string[] FindRoomDirections(RoomTypes roomType, string direction)
        {
            int rotations = 0;

            if (direction == "up")
            { rotations = 0; }
            else if (direction == "right")
            { rotations = 1; }
            else if (direction == "down")
            { rotations = 2; }
            else if (direction == "left")
            { rotations = 3; }

            List<string> sectionDirections = [];

            foreach (Attribute attr in typeof(RoomTypes).GetMember(roomType.ToString())[0].GetCustomAttributes(false).Cast<Attribute>())
            {
                if (attr is UpAttribute)
                {
                    if (rotations == 0) { sectionDirections.Add("up"); }
                    if (rotations == 1) { sectionDirections.Add("right"); }
                    if (rotations == 2) { sectionDirections.Add("down"); }
                    if (rotations == 3) { sectionDirections.Add("left"); }
                }
                if (attr is RightAttribute)
                {
                    if (rotations == 0) { sectionDirections.Add("right"); }
                    if (rotations == 1) { sectionDirections.Add("down"); }
                    if (rotations == 2) { sectionDirections.Add("left"); }
                    if (rotations == 3) { sectionDirections.Add("up"); }
                }
                if (attr is DownAttribute)
                {
                    if (rotations == 0) { sectionDirections.Add("down"); }
                    if (rotations == 1) { sectionDirections.Add("left"); }
                    if (rotations == 2) { sectionDirections.Add("up"); }
                    if (rotations == 3) { sectionDirections.Add("right"); }
                }
                if (attr is LeftAttribute)
                {
                    if (rotations == 0) { sectionDirections.Add("left"); }
                    if (rotations == 1) { sectionDirections.Add("up"); }
                    if (rotations == 2) { sectionDirections.Add("right"); }
                    if (rotations == 3) { sectionDirections.Add("down"); }
                }
            }

            return [.. sectionDirections];
        }

        public static string? OppositeOfDirection(string direction)
        { return direction == "up" ? "down" : direction == "right" ? "left" : direction == "down" ? "up" : direction == "left" ? "right" : null; }

        public Room(RoomTypes roomType, string direction)
        {
            RoomType = roomType;
            Direction = direction;

            Dictionary<(int, int), SquareTypes> squares = [];

            if (roomType == control_room)
            {

            }
            if (roomType == spaceship)
            {

            }
            if (roomType == decompression_chamber)
            {

            }
            if (roomType == merchant_room)
            {

            }
            if (roomType == fountain)
            {

            }
            if (roomType == battle_room)
            {

            }
            if (roomType == boss_room)
            {

            }
            if (roomType == corridor)
            {

            }
            if (roomType == turn)
            {

            }
            if (roomType == junction)
            {

            }
            if (roomType == intersection)
            {

            }
            if (roomType == empty)
            { return; }

            foreach (KeyValuePair<(int, int), SquareTypes> kvp in squares)
            { Squares.Add(kvp.Key, new(kvp.Value)); }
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