namespace EngProject.Models;

public class Word
{
    public int Id { get; set; }
    public required string WordText { get; set; }
    public string Translation { get; set; } = string.Empty;
    public string PartOfSpeech { get; set; }= string.Empty;
    public string Level { get; set; }= string.Empty;
    public ICollection<User> Users { get; set; } = new List<User>();
}
