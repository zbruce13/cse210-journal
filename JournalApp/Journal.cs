using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace JournalApp
{
    public class Journal
    {
        private readonly List<Entry> _entries = new List<Entry>();

        public void AddEntry(Entry entry) => _entries.Add(entry);

        public void Display()
        {
            if (_entries.Count == 0)
            {
                Console.WriteLine("No entries yet.");
                return;
            }

            Console.WriteLine($"Total entries: {_entries.Count}");
            Console.WriteLine(new string('=', 40));
            foreach (var e in _entries)
            {
                e.Display();
            }
        }

        // --- Core: pipe-delimited save/load with basic escaping ---
        public void SavePipe(string filename)
        {
            try
            {
                using var sw = new StreamWriter(filename);
                foreach (var e in _entries)
                    sw.WriteLine(ToPipeLine(e));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving file: {ex.Message}");
            }
        }

        public void LoadPipe(string filename)
        {
            try
            {
                if (!File.Exists(filename))
                {
                    Console.WriteLine("File not found.");
                    return;
                }

                _entries.Clear();
                foreach (var line in File.ReadAllLines(filename))
                {
                    if (TryFromPipeLine(line, out var e))
                        _entries.Add(e);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading file: {ex.Message}");
            }
        }

        // --- Extra: JSON save/load if user chooses .json ---
        public void SaveJson(string filename)
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(_entries, options);
                File.WriteAllText(filename, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving JSON: {ex.Message}");
            }
        }

        public void LoadJson(string filename)
        {
            try
            {
                if (!File.Exists(filename))
                {
                    Console.WriteLine("File not found.");
                    return;
                }
                string json = File.ReadAllText(filename);
                var list = JsonSerializer.Deserialize<List<Entry>>(json) ?? new List<Entry>();
                _entries.Clear();
                _entries.AddRange(list);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading JSON: {ex.Message}");
            }
        }

        // ---------- Helpers for pipe format (kept in Journal for clean abstraction) ----------
        private static string Escape(string s) =>
            (s ?? "").Replace("\\", "\\\\").Replace("|", "\\|");

        private static string Unescape(string s) =>
            (s ?? "").Replace("\\|", "|").Replace("\\\\", "\\");

        private static string ToPipeLine(Entry e)
        {
            string moodStr = e.Mood.HasValue ? e.Mood.Value.ToString() : "";
            return $"{Escape(e.Date)}|{Escape(e.Prompt)}|{Escape(e.Response)}|{Escape(moodStr)}";
        }

        private static bool TryFromPipeLine(string line, out Entry entry)
        {
            entry = null!;
            if (line == null) return false;

            var parts = SplitPipe(line);
            if (parts.Count < 3) return false;

            string date = Unescape(parts[0]);
            string prompt = Unescape(parts[1]);
            string response = Unescape(parts[2]);

            int? mood = null;
            if (parts.Count >= 4 && int.TryParse(Unescape(parts[3]), out int m)) mood = m;

            entry = new Entry(date, prompt, response, mood);
            return true;
        }

        private static List<string> SplitPipe(string line)
        {
            var list = new List<string>();
            var current = new System.Text.StringBuilder();
            bool escaping = false;

            foreach (char c in line)
            {
                if (escaping)
                {
                    current.Append(c);
                    escaping = false;
                }
                else if (c == '\\') escaping = true;
                else if (c == '|')
                {
                    list.Add(current.ToString());
                    current.Clear();
                }
                else current.Append(c);
            }

            list.Add(current.ToString());
            return list;
        }
    }
}
