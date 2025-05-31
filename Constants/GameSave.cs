namespace Galaxy_enders.Constants
{
    [Serializable]
    public class GameSave
    {
        public List<Section>? Map { get; set; }
        public Character? Player { get; set; }
    }
}