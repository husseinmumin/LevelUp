using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LevelUp.Domain.Models
{
    public class DailyQuest
    {
        public string Title { get; set; } = "Perform your daily training";
        public string Description { get; set; } = "Complete all required exercises.";

        public int Pushups { get; set; }
        public int Situps { get; set; }
        public int Squats { get; set; }
        public int RunDistance { get; set; } 

        public int RewardXP { get; set; }
        public bool IsCompleted { get; set; }

        public void IncreaseDifficulty()
        {
            Pushups = (int)(Pushups * 1.05);
            Situps = (int)(Situps * 1.05);
            Squats = (int)(Squats * 1.05);
            RunDistance = (int)(RunDistance * 1.05);
            RewardXP = (int)(RewardXP * 1.05);
        }
    }
}
