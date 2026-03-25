using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LevelUp.Domain.Models
{
        public class Quest
        {
            public string Title { get; set; }
            public string Description { get; set; }
            public int RewardXP { get; set; }
            public bool IsCompleted { get; set; }
        }

    
}