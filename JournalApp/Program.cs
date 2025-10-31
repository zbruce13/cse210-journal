// CSE210 W02 – Journal Program
// EXTRAS beyond core (for full credit):
// 1) Optional mood rating (1–5) saved per entry.
// 2) JSON save/load if the filename ends with .json (uses System.Text.Json).
// 3) Safer file I/O with clear error messages.
// 4) Pipe-delimited save with basic escaping for the core format.
//
// How to run:
//   dotnet run
//
// Reminder: Do NOT click "Debug Anyway" on build errors—fix errors first.

using System;

namespace JournalApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var journal = new Journal();
            var prompts = new PromptGenerator();

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("=== Journal Menu ===");
                Console.WriteLine("1. Write a new entry");
                Console.WriteLine("2. Display journal");
                Console.WriteLine("3. Save journal to file");
                Console.WriteLine("4. Load journal from file");
                Console.WriteLine("5. Quit");
                Console.Write("Select an option (1-5): ");

                string input = Console.ReadLine()?.Trim() ?? "";
                Console.WriteLine();

                if (input == "1")
                {
                    string prompt = prompts.GetRandomPrompt();
                    Console.WriteLine(prompt);
                    Console.Write("> ");
                    string response = Console.ReadLine() ?? "";

                    // Optional extra: mood (press Enter to skip)
                    int? mood = null;
                    Console.Write("Mood 1–5 (optional, Enter to skip): ");
                    string moodText = Console.ReadLine()?.Trim() ?? "";
                    if (!string.IsNullOrEmpty(moodText) && int.TryParse(moodText, out int moodVal) && moodVal >= 1 && moodVal <= 5)
                    {
                        mood = moodVal;
                    }

                    string today = DateTime.Now.ToString("yyyy-MM-dd");
                    journal.AddEntry(new Entry(today, prompt, response, mood));

                    Console.WriteLine("Entry added.");
                }
                else if (input == "2")
                {
                    journal.Display();
                }
                else if (input == "3")
                {
                    Console.Write("Filename to save (e.g., myjournal.txt or myjournal.json): ");
                    string filename = Console.ReadLine()?.Trim() ?? "";
                    if (string.IsNullOrEmpty(filename))
                    {
                        Console.WriteLine("No filename provided.");
                        continue;
                    }

                    if (filename.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
                        journal.SaveJson(filename);    // extra
                    else
                        journal.SavePipe(filename);    // core

                    Console.WriteLine($"Saved to {filename}");
                }
                else if (input == "4")
                {
                    Console.Write("Filename to load: ");
                    string filename = Console.ReadLine()?.Trim() ?? "";
                    if (string.IsNullOrEmpty(filename))
                    {
                        Console.WriteLine("No filename provided.");
                        continue;
                    }

                    if (filename.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
                        journal.LoadJson(filename);    // extra
                    else
                        journal.LoadPipe(filename);    // core

                    Console.WriteLine($"Loaded from {filename}");
                }
                else if (input == "5")
                {
                    Console.WriteLine("Goodbye!");
                    break;
                }
                else
                {
                    Console.WriteLine("Please enter a number 1–5.");
                }
            }
        }
    }
}
