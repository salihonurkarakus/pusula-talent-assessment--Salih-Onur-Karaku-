using System.Collections.Generic;
using System.Text.Json;

public static class Solution
{
    // Not: PDF'te metod adı iki yerde "MaxIncreasingSubarrayAsJson" ve "MaxIncreasingSubArrayAsJson"
    // olarak geçiyor. Aşağıda asıl çözümü "Subarray" isimli imzayla veriyor,
    // diğerine de uyumluluk için bir yönlendirme ekliyoruz.

    /// <summary>
    /// Verilen tam sayı listesinde, ardışık artan alt dizilerden
    /// toplamı en yüksek olanı bulur ve JSON (dizi) olarak döndürür.
    /// Ör.: [1,3,5,4,7,8,2] -> "[4,7,8]"
    /// Boş veya null giriş -> "[]"
    /// </summary>
    public static string MaxIncreasingSubarrayAsJson(List<int> numbers)
    {
        // Güvenliğin ilk adımı: null/boş kontrolü
        if (numbers == null || numbers.Count == 0)
            return JsonSerializer.Serialize(new List<int>());

        // "En iyi" (best) segmentin başlangıcı, uzunluğu ve toplamı
        int bestStart = 0;
        int bestLen = 1;
        long bestSum = numbers[0];

        // "Mevcut" (current) artan segmentin başlangıcı ve toplamı
        int currStart = 0;
        long currSum = numbers[0];

        // i=1..n-1: artış devam ediyorsa segmenti uzat, yoksa kapat ve karşılaştır
        for (int i = 1; i < numbers.Count; i++)
        {
            if (numbers[i] > numbers[i - 1])
            {
                // Artış sürüyor: toplama ekle
                currSum += numbers[i];
            }
            else
            {
                // Segment kapandı: en iyi ile kıyasla
                if (currSum > bestSum)
                {
                    bestSum = currSum;
                    bestStart = currStart;
                    bestLen = i - currStart; // [currStart..i-1]
                }

                // Yeni segmenti başlat
                currStart = i;
                currSum = numbers[i];
            }
        }

        // Döngü bitti: son segmenti de kapatıp kıyasla
        if (currSum > bestSum)
        {
            bestSum = currSum;
            bestStart = currStart;
            bestLen = numbers.Count - currStart; // [currStart..n-1]
        }

        // Sonucu çıkar: bestStart'tan itibaren bestLen kadar eleman
        var result = numbers.GetRange(bestStart, bestLen);

        // İstenen biçim: JSON DİZİ string'i (ör. "[4,7,8]")
        return JsonSerializer.Serialize(result);
    }

    // PDF'teki ikinci isim varyantı için yönlendirme (opsiyonel ama uyumluluk sağlar)
    public static string MaxIncreasingSubArrayAsJson(List<int> numbers)
        => MaxIncreasingSubarrayAsJson(numbers);
}
