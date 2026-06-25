using System;
using System.Collections.Generic;
using System.Linq;

namespace FinalCyberSecurityBot
{
    public class ActivityLogService
    {
        private readonly List<string> _entries = new List<string>();

        public void Add(string description)
        {
            _entries.Insert(0, $"[{DateTime.Now:HH:mm}] {description}");
        }

        public List<string> GetRecent(int count = 10)
        {
            return _entries.Take(count).ToList();
        }
    }
}
