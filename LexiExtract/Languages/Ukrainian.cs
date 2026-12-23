namespace LexiExtract.Languages
{
    public class Ukrainian : Language
    {

        public override string[] GetAllWords()
        {
            return Helpers.ExtractArray(Helpers.GetMainUrl("Ukrainian"));
        }
        public override Task<string[]> GetAllWordsAsync()
        {
            return Helpers.ExtractArrayAsync(Helpers.GetMainUrl("Ukrainian"));
        }
    }

}
