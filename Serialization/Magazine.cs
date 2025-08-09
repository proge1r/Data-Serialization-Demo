using MagazineApp;

public class Magazine
{
    public string? Title { get; set; }
    public string? Publisher { get; set; }
    public DateTime ReleaseDate { get; set; }
    public int PageCount { get; set; }
    public List<Article> Articles { get; set; } = new List<Article>(); //3

    public override string ToString()
    {
        string articles_str = Articles.Count == 0
            ? "No articles."
            : string.Join("\n\n", Articles);

        return @$"Title: {Title}
Publisher: {Publisher}
Release Date: {ReleaseDate:yyyy-MM-dd}
Pages: {PageCount}

Articles:
{articles_str}";
    }
}
