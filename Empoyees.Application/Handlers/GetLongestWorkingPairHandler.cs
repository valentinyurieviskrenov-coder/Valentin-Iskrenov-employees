using Empoyees.Application.DTOs;
using Empoyees.Application.Interfaces;
using Empoyees.Application.Queries;

namespace Employees.Application.Handlers;

public class GetLongestWorkingPairHandler
{
    private readonly IEmployeeFileParser _parser;

    public GetLongestWorkingPairHandler(IEmployeeFileParser parser)
    {
        _parser = parser;
    }

    public async Task<EmployeePairResultDto?> Handle(GetLongestWorkingPairQuery query)
    {
        var records = await _parser.ParseAsync(query.FileStream);

        var groupedByProject = records.GroupBy(r => r.ProjectId);

        var pairDictionary = new Dictionary<(int, int), EmployeePairResultDto>();

        foreach (var project in groupedByProject)
        {
            var employees = project.ToList();

            for (int i = 0; i < employees.Count; i++)
            {
                for (int j = i + 1; j < employees.Count; j++)
                {
                    var emp1 = employees[i];
                    var emp2 = employees[j];

                    var overlapStart = emp1.DateFrom > emp2.DateFrom ? emp1.DateFrom : emp2.DateFrom;
                    var overlapEnd = emp1.DateTo < emp2.DateTo ? emp1.DateTo : emp2.DateTo;

                    if (overlapStart < overlapEnd)
                    {
                        var days = (overlapEnd - overlapStart).Days;

                        var key = emp1.EmpId < emp2.EmpId
                            ? (emp1.EmpId, emp2.EmpId)
                            : (emp2.EmpId, emp1.EmpId);

                        if (!pairDictionary.ContainsKey(key))
                        {
                            pairDictionary[key] = new EmployeePairResultDto
                            {
                                Employee1 = key.Item1,
                                Employee2 = key.Item2
                            };
                        }

                        pairDictionary[key].TotalDaysWorked += days;

                        pairDictionary[key].Projects.Add(new ProjectOverlapDto
                        {
                            Employee1 = key.Item1,
                            Employee2 = key.Item2,
                            ProjectId = project.Key,
                            DaysWorked = days
                        });
                    }
                }
            }
        }

        return pairDictionary.Values
            .OrderByDescending(p => p.TotalDaysWorked)
            .FirstOrDefault();
    }
}