using System.Collections.Generic;

namespace FinalCyberSecurityBot
{
    public class QuizService
    {
        public List<QuizQuestion> Questions { get; } = new List<QuizQuestion>
        {
            new QuizQuestion { Question = "What makes a password stronger?", Options = new List<string> { "Using your name", "Using a long unique passphrase", "Using 123456" }, CorrectIndex = 1, Explanation = "Long, unique passphrases are harder to guess and safer than reused passwords." },
            new QuizQuestion { Question = "True or False: You should use the same password on many websites.", Options = new List<string> { "True", "False" }, CorrectIndex = 1, Explanation = "Reusing passwords is risky because one breach can expose many accounts." },
            new QuizQuestion { Question = "What is phishing?", Options = new List<string> { "A fake message that tries to steal information", "A safe browser update", "A password manager feature" }, CorrectIndex = 0, Explanation = "Phishing tricks users into clicking unsafe links or sharing sensitive details." },
            new QuizQuestion { Question = "Which sign can indicate a phishing email?", Options = new List<string> { "Urgent threats and suspicious links", "Correct spelling only", "A normal newsletter you subscribed to" }, CorrectIndex = 0, Explanation = "Urgent pressure and strange links are common phishing warning signs." },
            new QuizQuestion { Question = "True or False: Two-factor authentication adds extra account protection.", Options = new List<string> { "True", "False" }, CorrectIndex = 0, Explanation = "Two-factor authentication requires a second proof beyond your password." },
            new QuizQuestion { Question = "What should you do before entering details on a website?", Options = new List<string> { "Check the address and HTTPS lock", "Ignore the web address", "Click every pop-up" }, CorrectIndex = 0, Explanation = "Checking the site address helps you avoid fake login pages." },
            new QuizQuestion { Question = "Social engineering attacks usually target what?", Options = new List<string> { "Human trust and emotions", "Only computer hardware", "Only printers" }, CorrectIndex = 0, Explanation = "Social engineering manipulates people into taking unsafe actions." },
            new QuizQuestion { Question = "True or False: Public Wi-Fi is always safe for online banking.", Options = new List<string> { "True", "False" }, CorrectIndex = 1, Explanation = "Public Wi-Fi can expose your traffic. Use mobile data or a trusted VPN for sensitive tasks." },
            new QuizQuestion { Question = "Which app permission should you review often?", Options = new List<string> { "Location access", "The app icon color", "The splash screen" }, CorrectIndex = 0, Explanation = "Location access can reveal private routines and should only be allowed when needed." },
            new QuizQuestion { Question = "What is the safest response to a suspicious link?", Options = new List<string> { "Click it quickly", "Verify through the official website", "Forward it to everyone" }, CorrectIndex = 1, Explanation = "Use trusted official channels instead of following suspicious links." },
            new QuizQuestion { Question = "True or False: A password manager can help create unique passwords.", Options = new List<string> { "True", "False" }, CorrectIndex = 0, Explanation = "Password managers are designed to store and generate strong unique passwords." },
            new QuizQuestion { Question = "What should you avoid posting publicly?", Options = new List<string> { "Personal details like address or birthdate", "General cybersecurity tips", "A reminder to update software" }, CorrectIndex = 0, Explanation = "Personal details can be used for scams, identity theft, or password recovery attacks." }
        };

        public int CurrentIndex { get; private set; }
        public int CorrectAnswers { get; private set; }
        public int TotalQuestions => Questions.Count;
        public bool IsFinished => CurrentIndex >= Questions.Count;

        public void Start()
        {
            CurrentIndex = 0;
            CorrectAnswers = 0;
        }

        public QuizQuestion? CurrentQuestion()
        {
            return IsFinished ? null : Questions[CurrentIndex];
        }

        public bool SubmitAnswer(int selectedIndex, out string explanation)
        {
            QuizQuestion question = Questions[CurrentIndex];
            bool isCorrect = selectedIndex == question.CorrectIndex;
            if (isCorrect)
            {
                CorrectAnswers++;
            }

            explanation = question.Explanation;
            CurrentIndex++;
            return isCorrect;
        }

        public string GetPerformanceMessage()
        {
            double score = TotalQuestions == 0 ? 0 : (double)CorrectAnswers / TotalQuestions;

            if (score >= 0.8)
            {
                return "Great job! You're a cybersecurity pro!";
            }

            if (score >= 0.5)
            {
                return "Good effort! Keep practising to sharpen your cybersecurity habits.";
            }

            return "Keep learning to stay safe online!";
        }
    }
}
