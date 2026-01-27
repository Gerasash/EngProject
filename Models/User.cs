namespace EngProject.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int WordsLearned { get; set; }
    public ICollection<Word> Words {get;set;} = new List<Word>();
}
