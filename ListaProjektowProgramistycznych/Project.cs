using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListaProjektowProgramistycznych
{
    public class Project
    {
        public String Title { get; set; }
        public String Technology { get; set; }
        public int Difficulty { get; set; }
        public string Status { get; set;  }
        public Color StatusColor => Status switch
        {
            "Ukończony" => Colors.Green,
            "W trakcie" => Colors.Orange,
            _ => Colors.Gray,
        };
    }
}
