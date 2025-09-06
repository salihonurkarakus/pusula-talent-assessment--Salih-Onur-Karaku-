using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Xml.Linq;

public static class Solution
{
    /// <summary>
    /// XML içinden şu kriterlere uyan kişileri seçer:
    /// Age > 30, Department == "IT", Salary > 5000, HireDate.Year < 2019
    /// Çıktı: {"names":[...],"count":n,"totalSalary":...,"averageSalary":...,"maxSalary":...}
    /// </summary>
    public static string FilterPeopleFromXml(string xmlData)
    {
        // Boş veri durumunda boş bir özet döndür.
        if (string.IsNullOrWhiteSpace(xmlData))
        {
            var empty = new { names = Array.Empty<string>(), count = 0, totalSalary = 0m, averageSalary = 0m, maxSalary = 0m };
            return JsonSerializer.Serialize(empty);
        }

        // XML'ı yükle
        var doc = XDocument.Parse(xmlData);

        // Person düğümlerini al ve alanları güvenli şekilde parse et
        var people = doc.Descendants("Person")
            .Select(p => new
            {
                Name = (string)p.Element("Name") ?? "",
                Age = TryInt((string)p.Element("Age")),
                Department = ((string)p.Element("Department") ?? "").Trim(),
                Salary = TryDecimal((string)p.Element("Salary")),
                HireDate = TryDate((string)p.Element("HireDate"))
            })
            // Filtre: yaş, departman, maaş, işe giriş yılı
            .Where(x => x.Age > 30
                        && string.Equals(x.Department, "IT", StringComparison.OrdinalIgnoreCase)
                        && x.Salary > 5000m
                        && x.HireDate.Year < 2019)
            .ToList();

        // İsimleri alfabetik sırala (büyük/küçük harf duyarsız)
        var names = people.Select(x => x.Name)
                          .OrderBy(n => n, StringComparer.OrdinalIgnoreCase)
                          .ToList();

        int count = people.Count;
        decimal total = people.Sum(x => x.Salary);
        decimal max = count > 0 ? people.Max(x => x.Salary) : 0m;
        decimal average = count > 0 ? Math.Round(total / count, 2) : 0m;

        var payload = new
        {
            names,
            count,
            totalSalary = total,
            averageSalary = average,
            maxSalary = max
        };

        return JsonSerializer.Serialize(payload);
    }

    // ---- Yardımcı parse fonksiyonları ----
    private static int TryInt(string s) =>
        int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var v) ? v : 0;

    private static decimal TryDecimal(string s) =>
        decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out var v) ? v : 0m;

    private static DateTime TryDate(string s)
    {
        if (DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out var dt)) return dt;
        if (DateTime.TryParse(s, new CultureInfo("tr-TR"), DateTimeStyles.AssumeLocal, out dt)) return dt;
        return DateTime.MinValue; // geçersizse en eski tarih
    }
}
