using MessagePack;

namespace Galaxy_enders.Constants
{
    [MessagePackObject(keyAsPropertyName: true)]
    public class InteractValues(string message, Signal signal)
    {
        public string Message = message;
        public Signal Signal = signal;
    }
}