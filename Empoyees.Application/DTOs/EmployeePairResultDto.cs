using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Empoyees.Application.DTOs
{
    public class EmployeePairResultDto
    {
        public int Employee1 { get; set; }
        public int Employee2 { get; set; }
        public int TotalDaysWorked { get; set; }
        public List<ProjectOverlapDto> Projects { get; set; } = new();
    }
}
