using System.Collections.Generic;
using System.Text.Json;

public static class Solution
{
    // Büyük/küçük harf farkını kaldırarak (Invariant) kontrol ediyoruz.
    private static bool IsVowel(char c)
    {
        switch (char.ToLowerInvariant(c))
        {
            case 'a': case 'e': case 'i': case 'o': case 'u':
                return true;
            default:
                return false;
        }
    }

    /// <summary>
    /// Her kelime için ardışık sesli harflerden oluşan en uzun alt diziyi bulur ve
    /// [{"word":..,"sequence":..,"length":..}, ...] şeklinde JSON döndürür.
    /// </summary>
    public static string LongestVowelSubsequenceAsJson(List<string> words)
    {
        var output = new List<object>();
        if (words == null || words.Count == 0)
            return JsonSerializer.Serialize(output);

        foreach (var word in words)
        {
            if (string.IsNullOrEmpty(word))
            {
                output.Add(new { word = word ?? "", sequence = "", length = 0 });
                continue;
            }

            int bestStart = 0, bestLen = 0;
            int i = 0;

            // Kelimeyi tek geçişte tara
            while (i < word.Length)
            {
                if (!IsVowel(word[i])) { i++; continue; }

                int start = i;
                while (i < word.Length && IsVowel(word[i])) i++;
                int len = i - start;

                // En uzun koşuyu seç; eşitlikte ilkini koruyoruz
                if (len > bestLen)
                {
                    bestLen = len;
                    bestStart = start;
                }
            }

            string seq = bestLen > 0 ? word.Substring(bestStart, bestLen) : "";
            // Alan adlarını küçük harf tutmak için anonim tipe 'word', 'sequence', 'length' yazıyoruz
            output.Add(new { word, sequence = seq, length = bestLen });
        }

        return JsonSerializer.Serialize(output);
    }
}
