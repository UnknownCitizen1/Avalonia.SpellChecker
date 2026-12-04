namespace Avalonia.SpellChecker
{
    public class SpellCheckEntry
    {
        public int Start { get; set; }
        public int Length { get; set; }
        public required string Word{ get; set; }
    }
}
