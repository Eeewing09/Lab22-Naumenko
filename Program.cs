using System.Collections.Generic;
// Dictionary<string, int> frequencies = new Dictionary<string, int>();

// frequencies.Add("код", 2);
// frequencies.Add("тест", 1);

// Console.WriteLine(frequencies.Count);
// Console.WriteLine(frequencies["код"]);

// Dictionary<string, int> repeated = new Dictionary<string, int>();
// repeated.Add("код", 1);
// repeated["код"] = 2;
// Console.WriteLine(repeated["код"]);

// Dictionary<string, int> lookup = new Dictionary<string, int>
// {
//     { "код", 2 },
//     { "тест", 1 }
// };

// Console.WriteLine(lookup.ContainsKey("код"));
// Console.WriteLine(lookup.ContainsKey("план"));

// Dictionary<string, int> lookup = new Dictionary<string, int>
// {
//     { "код", 2 },
//     { "тест", 1 }
// };

// PrintFrequencies(lookup);

void PrintFrequencies(Dictionary<string, int> frequencies)
{
    if (frequencies.Count == 0)
    {
        Console.WriteLine("Нет слов для анализа");
        return;
    }

    foreach (KeyValuePair<string, int> entry in frequencies)
    {
        Console.WriteLine($"{entry.Key}: {entry.Value}");
    }
}

// Console.WriteLine(lookup.Remove("тест"));
// Console.WriteLine(lookup.Remove("план"));
// Console.WriteLine(lookup.Count);

// lookup.Clear();
// Console.WriteLine(lookup.Count);

// Dictionary<string, int> checkedWords = new Dictionary<string, int>
// {
//     { "код", 2 }
// };

// if (checkedWords.TryGetValue("план", out int countPlan))
// {
//     Console.WriteLine($"Найдено: {countPlan}");
// }
// else
// {
//     Console.WriteLine("Слово не найдено");
// }

// // 2. Проверяем существующий ключ "код"
// if (checkedWords.TryGetValue("код", out int countCode))
// {
//     Console.WriteLine($"Найдено: {countCode}");
// }
// else
// {
//     Console.WriteLine("Слово не найдено");
// }
// HashSet<string> uniqueWords = new HashSet<string>();

// Console.WriteLine(uniqueWords.Add("код"));
// Console.WriteLine(uniqueWords.Add("тест"));
// Console.WriteLine(uniqueWords.Add("код"));
// Console.WriteLine(uniqueWords.Count);
// Console.WriteLine(uniqueWords.Contains("код"));
// Console.WriteLine(uniqueWords.Contains("план"));
// Console.WriteLine(uniqueWords.Remove("тест"));
// Console.WriteLine(uniqueWords.Remove("план"));
// Console.WriteLine(uniqueWords.Count);

// uniqueWords.Clear();
// Console.WriteLine(uniqueWords.Count);

// string[] words = { "код", "код", "тест" };
// HashSet<string> unique = new HashSet<string>(words);

// Console.WriteLine($"Всего слов: {words.Length}");
// Console.WriteLine($"Разных слов: {unique.Count}");


// void AddWord(Dictionary<string, int> frequencies, string word)
// {
//     if (frequencies.TryGetValue(word, out int count))
//     {
//         frequencies[word] = count + 1;
//     }
//     else
//     {
//         frequencies.Add(word, 1);
//     }
// }
// Dictionary<string, int> testFrequencies = new Dictionary<string, int>();

// AddWord(testFrequencies, "код");
// AddWord(testFrequencies, "тест");
// AddWord(testFrequencies, "код");

// PrintFrequencies(testFrequencies);
// Console.WriteLine(testFrequencies.Count);


int SumFrequencies(Dictionary<string, int> frequencies)
{
    int total = 0;

    foreach (KeyValuePair<string, int> entry in frequencies)
    {
        total += entry.Value;
    }

    return total;
}
Dictionary<string, int> testFrequencies = new Dictionary<string, int>
{
    { "код", 2 },
    { "тест", 1 }
};

Dictionary<string, int> emptyFrequencies = new Dictionary<string, int>();

void AddWord(Dictionary<string, int> frequencies, string word)
{
    if (frequencies.ContainsKey(word))
    {
        frequencies[word]++;
    }
    else
    {
        frequencies[word] = 1;
    }
}


