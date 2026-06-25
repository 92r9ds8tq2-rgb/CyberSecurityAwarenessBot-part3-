using System;
using System.Collections.Generic;
using System.Linq;

namespace FinalCyberSecurityBot
{
    public enum ChatIntent
    {
        Unknown,
        AddTask,
        SetReminder,
        StartQuiz,
        ShowActivityLog
    }

    public class ChatbotEngine
    {
        private readonly Random _randomGenerator = new Random();

        // Kept the original Part 2 responses and added broader Part 3 keyword coverage.
        private readonly Dictionary<string, List<string>> _responses = new Dictionary<string, List<string>>
        {
            { "strong password", new List<string> {
                "Mix uppercase letters, lowercase letters, numbers, and symbols together.",
                "Try using a long passphrase of four random words rather than one complex word."
            }},
            { "password manager", new List<string> {
                "Yes, reputable password managers use strong encryption and are highly recommended by security experts.",
                "They are much safer than reusing the same password across multiple websites!"
            }},
            { "password", new List<string> {
                "Use a unique password for every account and never reuse your email password anywhere else.",
                "A password manager can help you create and remember strong, unique passwords."
            }},
            { "phishing", new List<string> {
                "Phishing is when scammers send fake emails or messages pretending to be a bank or company to steal your details.",
                "It's a trick designed to make you click unsafe links or share private information."
            }},
            { "fake email", new List<string> {
                "Look closely at the sender's actual email address for typos, and check if the email sounds overly urgent.",
                "Hover over links before clicking them to see where they actually lead, and watch out for generic greetings like 'Dear Customer'."
            }},
            { "scam", new List<string> {
                "Scams often pressure you to act quickly. Pause, verify the source, and never share passwords or codes.",
                "If a message promises money or threatens account closure, verify it through the official website or app."
            }},
            { "privacy", new List<string> {
                "Review privacy settings on social media and limit who can see your personal information.",
                "Only share the information an app truly needs, and turn off location access when it is unnecessary."
            }},
            { "protect my privacy", new List<string> {
                "Regularly check your social media privacy settings and turn off location sharing for apps that don't need it.",
                "Be careful about sharing personal milestones, like your birthdate or address, publicly."
            }},
            { "public wi-fi", new List<string> {
                "Public Wi-Fi networks are generally unencrypted. Avoid logging into bank accounts on them unless you use a VPN.",
                "If you must use public Wi-Fi, try using your phone's mobile hotspot instead because it is more secure."
            }}
        };

        public string GetResponse(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return "Please type something so I can help you!";
            }

            string inputClean = CleanInput(input);

            foreach (var item in _responses)
            {
                if (inputClean.Contains(item.Key))
                {
                    return GetRandomTipForKey(item.Key);
                }
            }

            if (inputClean.Contains("how are you"))
            {
                return "I am functioning optimally and ready to discuss cybersecurity!";
            }

            if (inputClean.Contains("thank you") || inputClean.Contains("thanks"))
            {
                return "You are very welcome! Staying secure is a team effort.";
            }

            return "I didn't quite understand that. Could you rephrase?";
        }

        public ChatIntent DetectIntent(string input)
        {
            string text = CleanInput(input);

            if (ContainsAny(text, "activity log", "show log", "view log", "what have you done", "history"))
            {
                return ChatIntent.ShowActivityLog;
            }

            if (ContainsAny(text, "start quiz", "take quiz", "begin quiz", "quiz game", "cyber quiz"))
            {
                return ChatIntent.StartQuiz;
            }

            if (ContainsAny(text, "remind me", "set reminder", "create reminder", "reminder for", "reminder"))
            {
                return ChatIntent.SetReminder;
            }

            if (ContainsAny(text, "add task", "new task", "create task", "task to", "todo", "to do"))
            {
                return ChatIntent.AddTask;
            }

            return ChatIntent.Unknown;
        }

        public string CleanInput(string input)
        {
            return input.ToLower()
                .Trim()
                .Replace("?", "")
                .Replace("!", "")
                .Replace(".", "")
                .Replace(",", "");
        }

        private static bool ContainsAny(string text, params string[] keywords)
        {
            return keywords.Any(text.Contains);
        }

        private string GetRandomTipForKey(string key)
        {
            List<string> tipList = _responses[key];
            int randomIndex = _randomGenerator.Next(tipList.Count);
            return tipList[randomIndex];
        }
    }
}
