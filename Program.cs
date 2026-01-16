using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Serialization;

namespace FindWord
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sisest otsitav sõna");
            Console.WriteLine("kasuta formaati s--a. Kus - tähistab tundmatut tähte");

            string choice = Console.ReadLine();

            WordFinder(choice);
        }
        private static void WordFinder(string choiće)
        {
            Regex regilarExp = new Regex(@"\b" + choiće.Replace("-", "\\w"),
                RegexOptions.Compiled | RegexOptions.IgnoreCase);

            try
            {
                using (StreamReader sr = new StreamReader("C:/Users/opilane/Desktop/lemmad.txt", Encoding.Default))
                {
                    int lineNumber = 0;

                    while (sr.EndOfStream == false)
                    {
                        string line = sr.ReadLine();

                        if (line.Length == choiće.Length)
                        {
                            MatchCollection MatchCollection = regilarExp.Matches(line);

                                if (MatchCollection.Count >0)
                            {
                                lineNumber++;
                                Console.WriteLine(lineNumber + " " + line);
                            }
                        }
                    }
                    sr.Close();
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("ei ile olemas sellise pikkisega söna");
                Console.WriteLine(ex.Message);
                throw;
            }
        }
    }
}
