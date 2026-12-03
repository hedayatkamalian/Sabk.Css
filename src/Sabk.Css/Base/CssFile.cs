using System.Text;

namespace Sabk.Css.Base;

public class CssFile
{
    public string FileName { get; private set; }
    public List<Rule> Rules { get; private set; } = new List<Rule>();
    public CssFile(string fileName)
    {
        this.FileName = fileName;
    }

    public CssFile AddRule(Rule rule)
    {
        Rules.Add(rule);
        return this;
    }

    public CssFile AddRules(IEnumerable<Rule> rules)
    {
        Rules.AddRange(rules);
        return this;
    }

    public override string ToString()
    {
        var stringOutput = new StringBuilder();
        foreach (var rule in Rules)
        {
            stringOutput.Append(rule.ToString()).Append(Environment.NewLine);
        }

        return stringOutput.ToString();
    }

    public void Save(string path)
    {
        File.WriteAllText(Path.Combine(path, FileName), ToString());
    }

}
