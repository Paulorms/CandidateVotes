namespace CandidateVotes;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter file full path: ");
        string path = Console.ReadLine().Trim();

        Dictionary<string, int> candidates = new Dictionary<string, int>();
        try
        {
            using (StreamReader sr = File.OpenText(path))
            {
                while (!sr.EndOfStream)
                {
                    string[] lines = sr.ReadLine().Split(',');
                    string Name = lines[0];
                    int vote = int.Parse(lines[1]);

                    if (candidates.ContainsKey(Name)){
                        candidates[Name] += vote;
                    }
                    else{
                        candidates[Name] = vote;
                    }
                }
                foreach (var p in candidates) {
                    Console.WriteLine($"{p.Key} : {p.Value}");
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine("ocorreu um erro: " + e.Message);
        }
    }
}
