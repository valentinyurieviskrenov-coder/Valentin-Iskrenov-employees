
using Empoyees.Application.Interfaces;
using Employees.Domain.Entities;
using System.Globalization;

namespace Employees.Infrastructure.Parsers;

public class CsvEmployeeFileParser : IEmployeeFileParser
{
    private readonly string[] _formats =
    {
        "yyyy-MM-dd",
        "dd/MM/yyyy",
        "MM/dd/yyyy",
        "yyyy/MM/dd",
        "dd-MM-yyyy",
        "MM-dd-yyyy"
    };

    public async Task<IReadOnlyCollection<EmployeeProject>> ParseAsync(Stream stream)
    {
        var result = new List<EmployeeProject>();

        using var reader = new StreamReader(stream);

        while (!reader.EndOfStream)
        {
            var line = await reader.ReadLineAsync();
            if (string.IsNullOrWhiteSpace(line)) continue;

            var parts = line.Split(',', StringSplitOptions.TrimEntries);

            var empId = int.Parse(parts[0]);
            var projectId = int.Parse(parts[1]);
            var dateFrom = ParseDate(parts[2]);
            var dateTo = parts[3] == "NULL"
                ? DateTime.Today
                : ParseDate(parts[3]);

            result.Add(new EmployeeProject(empId, projectId, dateFrom, dateTo));
        }

        return result;
    }

    private DateTime ParseDate(string input)
    {
        if (DateTime.TryParseExact(input, _formats,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var date))
        {
            return date;
        }

        return DateTime.Parse(input);
    }
}