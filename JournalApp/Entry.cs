using System;

namespace JournalApp
{
    public class Entry
    {
        public string Date { get; set; }
        public string Prompt { get; set; }
        public string Response { get; set; }
        public int? Mood { get; set; } // extra (optional)

        public Entry() { }

        public Entry(string date, string prompt, string response, int? mood = null)
        {
            Date = date;
            Prompt = prompt;
            Response = response;
            Mood = mood;
        }

        public void Display()
        {
            Console.WriteLine($"[{Date}]");
            Console.WriteLine($"Prompt  : {Prompt}");
            Console.WriteLine($"Response: {Response}");
            if (Mood.HasValue) Console.WriteLine($"Mood    : {Mood}/5");
            Console.WriteLine(new string('-', 40));
        }
    }
}
