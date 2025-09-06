using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

public static class Solution
{
    /// <summary>
    /// 25-40 yaş (dahil), IT/Finance departmanı, 5000-9000 maaş (dahil),
    /// HireDate.Year > 2017 kriterlerine uyan çalışanları seçer.
    /// İsimleri uzunlukça azalan; eşitlikte alfabetik sıralar.
    /// JSON: {"names":[...],"count":n,"totalSalary":...,"averageSalary":...,"minSalary":...,"maxSalary":...}
    /// </summary>
    public static string FilterEmployees(IEnumerable<(string Name, int Age, string Department, decimal Salary, DateTime HireDate)> employees)
    {
        var empty = new
        {
            names = Array.Empty<string>(),
            count = 0,
            totalSalary = 0m,
            averageSalary = 0m,
            minSalary = 0m,
            maxSalary = 0m
        };

        if (employees == null)
            return JsonSerializer.Serialize(empty);

        // --- Filtre ---
        var filtered = employees
            .Where(e => e.Age >= 25 && e.Age <= 40)
            .Where(e =>
                string.Equals(e.Department, "IT", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(e.Department, "Finance", StringComparison.OrdinalIgnoreCase))
            .Where(e => e.Salary >= 5000m && e.Salary <= 9000m)
            .Where(e => e.HireDate.Year > 2017)
            .ToList();

        // --- Sıralama: isim uzunluğu desc, eşitlikte alfabetik ---
        var names = filtered
            .Select(e => e.Name ?? string.Empty)
            .OrderByDescending(n => n.Length)
            .ThenBy(n => n, StringComparer.OrdinalIgnoreCase)
            .ToList();

        int count = filtered.Count;
        decimal total = filtered.Sum(e => e.Salary);
        decimal avg = count > 0 ? Math.Round(total / count, 2) : 0m;
        decimal min = count > 0 ? filtered.Min(e => e.Salary) : 0m;
        decimal max = count > 0 ? filtered.Max(e => e.Salary) : 0m;

        var payload = new
        {
            names,
            count,
            totalSalary = total,
            averageSalary = avg,
            minSalary = min,
            maxSalary = max
        };

        return JsonSerializer.Serialize(payload);
    }
}
