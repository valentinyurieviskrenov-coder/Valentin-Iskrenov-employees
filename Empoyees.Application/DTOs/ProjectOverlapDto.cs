using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Empoyees.Application.DTOs
{
    public class ProjectOverlapDto
    {
        public int Employee1 { get; set; }
        public int Employee2 { get; set; }
        public int ProjectId { get; set; }
        public int DaysWorked { get; set; }
    }
}
