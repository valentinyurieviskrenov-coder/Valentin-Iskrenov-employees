using Employees.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Empoyees.Application.Interfaces
{
    public interface IEmployeeFileParser
    {
        Task<IReadOnlyCollection<EmployeeProject>> ParseAsync(Stream stream);

    }
}
