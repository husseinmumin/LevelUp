using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LevelUp.Domain.Models
{
    public class Avatar
    {
        public int Level { get; set; }
        public int XP { get; set; }

        public int XPNeeded { get; set; }


        public string HairColor { get; set; } = "#3C2260";
        public string EyeColor { get; set; } = "#5A8CD2";
        public string SkinColor { get; set; } = "#FFDCB9";
        public string ClothingColor { get; set; } = "#506ECC";

    }
}
