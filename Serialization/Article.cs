namespace MagazineApp
{
    public class Article
    {
        public string? Title { get; set; }
        public int CharacterCount { get; set; }
        public string? Preview { get; set; }

        public override string ToString()
        {
            return @$"Title: {Title}
CharacterCount: {CharacterCount}
Preview: {Preview}";
        }

    }
}
