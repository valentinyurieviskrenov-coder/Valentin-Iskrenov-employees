using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employees.Domain.Entities
{
    public sealed class EmployeeProject
    {
        public int EmpId { get; }
        public int ProjectId { get; }
        public DateTime DateFrom { get; }
        public DateTime DateTo { get; }

        public EmployeeProject(int empId, int projectId, DateTime dateFrom, DateTime dateTo)
        {
            if (dateFrom > dateTo)
                throw new ArgumentException("DateFrom cannot be after DateTo.");

            EmpId = empId;
            ProjectId = projectId;
            DateFrom = dateFrom;
            DateTo = dateTo;
        }
    }
}
