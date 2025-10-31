using System;
using System.Collections.Generic;

public class PromptGenerator
{
    private readonly List<string> _prompts = new List<string>
    {
        "Who was the most interesting person I interacted with today?",
        "What was the best part of my day?",
        "How did I see the hand of the Lord in my life today?",
        "What was the strongest emotion I felt today?",
        "If I had one thing I could do over today, what would it be?",
        // Add your own for variety:
        "What is one small win I had today?",
        "What surprised me today?",
        "What is something I’m grateful for right now?",
        "What did I do today that aligns with my goals?",
        "What would I like to remember about today?"
    };

    private readonly Random _random = new Random();

    public string GetRandomPrompt()
    {
        int i = _random.Next(_prompts.Count);
        return _prompts[i];
    }
}
