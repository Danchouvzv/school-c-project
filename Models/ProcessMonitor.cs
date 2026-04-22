using System.Diagnostics;

namespace TamagotchiApp.Models
{
    public class ProcessMonitor
    {
        private readonly List<string> _gameBlacklist = new()
        {
            "minecraft", "javaw", "fortnite", "valorant", "csgo", "cs2",
            "dota2", "robloxplayerbeta", "robloxplayer", "roblox",
            "genshinimpact", "epicgameslauncher",
            "leagueclient", "league of legends", "leagueoflegends",
            "pubg", "overwatch", "apex_legends", "gta5", "gtav",
            "Among Us", "amongus", "terraria", "brawlhalla"
        };

        private readonly List<string> _educationWhitelist = new()
        {
            "winword", "excel", "powerpnt", "onenote",
            "devenv", "code", "notepad", "notepad++",
            "mspaint", "calculator", "calc", "wordpad"
        };

        public List<string> GameBlacklist => _gameBlacklist;
        public List<string> EducationWhitelist => _educationWhitelist;

        public void AddToBlacklist(string name)
        {
            string lower = name.ToLower().Trim();
            if (!string.IsNullOrEmpty(lower) && !_gameBlacklist.Contains(lower))
                _gameBlacklist.Add(lower);
        }

        public void RemoveFromBlacklist(string name)
        {
            _gameBlacklist.Remove(name.ToLower().Trim());
        }

        public void AddToWhitelist(string name)
        {
            string lower = name.ToLower().Trim();
            if (!string.IsNullOrEmpty(lower) && !_educationWhitelist.Contains(lower))
                _educationWhitelist.Add(lower);
        }

        public void RemoveFromWhitelist(string name)
        {
            _educationWhitelist.Remove(name.ToLower().Trim());
        }

        public List<(string Name, string Title, string Category)> GetRunningProcesses()
        {
            var result = new List<(string, string, string)>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var proc in Process.GetProcesses())
            {
                try
                {
                    string name = proc.ProcessName;
                    if (seen.Contains(name)) continue;
                    seen.Add(name);

                    string title = proc.MainWindowTitle;
                    string lower = name.ToLower();

                    bool isGame = _gameBlacklist.Contains(lower);
                    bool isEdu = _educationWhitelist.Contains(lower);

                    if (string.IsNullOrWhiteSpace(title) && !isGame && !isEdu)
                        continue;

                    string category = isGame ? "Игра"
                                   : isEdu ? "Учёба"
                                   : "Другое";

                    result.Add((name, title, category));
                }
                catch { }
            }

            return result.OrderBy(x => x.Item3).ThenBy(x => x.Item1).ToList();
        }

        public List<string> DetectGames()
        {
            var games = new List<string>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var proc in Process.GetProcesses())
            {
                try
                {
                    string lower = proc.ProcessName.ToLower();
                    if (_gameBlacklist.Contains(lower) && seen.Add(lower))
                        games.Add(proc.ProcessName);
                }
                catch { }
            }
            return games;
        }

        public List<string> DetectEducation()
        {
            var edu = new List<string>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var proc in Process.GetProcesses())
            {
                try
                {
                    string lower = proc.ProcessName.ToLower();
                    if (_educationWhitelist.Contains(lower) && seen.Add(lower))
                        edu.Add(proc.ProcessName);
                }
                catch { }
            }
            return edu;
        }
    }
}
