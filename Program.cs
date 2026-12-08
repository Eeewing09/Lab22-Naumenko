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

// void PrintFrequencies(Dictionary<string, int> frequencies)
// {
//     if (frequencies.Count == 0)
//     {
//         Console.WriteLine("Нет слов для анализа");
//         return;
//     }

//     foreach (KeyValuePair<string, int> entry in frequencies)
//     {
//         Console.WriteLine($"{entry.Key}: {entry.Value}");
//     }
// }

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


// int SumFrequencies(Dictionary<string, int> frequencies)
// {
//     int total = 0;

//     foreach (KeyValuePair<string, int> entry in frequencies)
//     {
//         total += entry.Value;
//     }

//     return total;
// }
// Dictionary<string, int> testFrequencies = new Dictionary<string, int>
// {
//     { "код", 2 },
//     { "тест", 1 }
// };

// Dictionary<string, int> emptyFrequencies = new Dictionary<string, int>();

// void AddWord(Dictionary<string, int> frequencies, string word)
// {
//     frequencies.TryGetValue(word, out int count);
//     frequencies[word] = count + 1;
// }


// HashSet<string> first = new HashSet<string> { "код", "тест" };
// HashSet<string> second = new HashSet<string> { "тест", "план" };

// HashSet<string> union = new HashSet<string>(first);
// union.UnionWith(second);

// HashSet<string> intersection = new HashSet<string>(first);
// intersection.IntersectWith(second);

// HashSet<string> difference = new HashSet<string>(first);
// difference.ExceptWith(second);

// Console.WriteLine("Объединение:");
// foreach (string item in union)
// {
//     Console.WriteLine(item);
// }

// Console.WriteLine("Пересечение:");
// foreach (string item in intersection)
// {
//     Console.WriteLine(item);
// }

// Console.WriteLine("Разность:");
// foreach (string item in difference)
// {
//     Console.WriteLine(item);
// }

HashSet<string> excludedWords = new HashSet<string> { "и", "в", "на" };

Console.Write("Введите слово для добавления в исключения: ");
string wordToAdd = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
if (excludedWords.Add(wordToAdd))
{
    Console.WriteLine("Исключение добавлено");
}
else
{
    Console.WriteLine("Такое исключение уже есть");
}

Console.Write("Введите слово для удаления из исключений: ");
string wordToRemove = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
if (excludedWords.Remove(wordToRemove))
{
    Console.WriteLine("Исключение удалено");
}
else
{
    Console.WriteLine("Такого исключения нет");
}
Console.WriteLine($"Количество исключений: {excludedWords.Count}");

Console.Write("Введите текст: ");
string text = Console.ReadLine() ?? "";

string[] words = text.ToLowerInvariant()
    .Split(' ', StringSplitOptions.RemoveEmptyEntries);

Dictionary<string, int> frequencies = new Dictionary<string, int>();
foreach (string word in words)
{
    if (!excludedWords.Contains(word))
    {
        AddWord(frequencies, word);
    }
}

int totalWords = words.Length;
int countedWords = SumFrequencies(frequencies);
int skippedWords = totalWords - countedWords;
int uniqueCountedWords = frequencies.Count;

Console.WriteLine();
Console.WriteLine(">>> Анализ слов <<<");
Console.WriteLine();
Console.WriteLine($"Исходная строка: [{text}]");
Console.WriteLine($"Всего слов: {totalWords}");
Console.WriteLine($"Пропущено слов: {skippedWords}");
Console.WriteLine($"Учтено слов: {countedWords}");
Console.WriteLine($"Разных учтённых слов: {uniqueCountedWords}");
Console.WriteLine();
Console.WriteLine("Частоты слов:");
PrintFrequencies(frequencies);
Console.WriteLine();

Console.Write("Введите слово для поиска: ");
string searchWord = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
if (frequencies.TryGetValue(searchWord, out int count))
{
    Console.WriteLine($"Количество вхождений: {count}");
}
else
{
    Console.WriteLine("Слово не найдено");
}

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

void AddWord(Dictionary<string, int> frequencies, string word)
{
    if (frequencies.TryGetValue(word, out int count))
    {
        frequencies[word] = count + 1;
    }
    else
    {
        frequencies.Add(word, 1);
    }
}

int SumFrequencies(Dictionary<string, int> frequencies)
{
    int total = 0;

    foreach (KeyValuePair<string, int> entry in frequencies)
    {
        total += entry.Value;
    }

    return total;
}
int CountFrequentWords(Dictionary<string, int> frequencies, int limit)
{
    int count = 0;

    foreach (KeyValuePair<string, int> entry in frequencies)
    {
        if (entry.Value >= limit)
        {
            count++;
        }
    }

    return count;
}
