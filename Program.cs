using System;
using System.IO;
using System.Text.Json;

namespace SerializationApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            string filePath = "journals.json";

            Journal[] journals =
            {
                new Journal("Tech Today", "Tech Media", new DateTime(2025, 1, 15), 120),
                new Journal("Science Weekly", "Science House", new DateTime(2025, 2, 10), 95),
                new Journal("Health & Life", "Healthy Press", new DateTime(2025, 3, 5), 80)
            };

            journals[0].AddArticle(new Article("Artificial Intelligence", 4500, "Overview of modern AI technologies."));
            journals[0].AddArticle(new Article("Cloud Computing", 3245, "Benefits of cloud services."));
            journals[1].AddArticle(new Article("Space Exploration", 5000, "Latest discoveries in space."));
            journals[1].AddArticle(new Article("Quantum Physics", 4100, "Basics of quantum mechanics."));
            journals[2].AddArticle(new Article("Healthy Nutrition", 2800, "Tips for a balanced diet."));
            journals[2].AddArticle(new Article("Morning Exercise", 2300, "Why daily exercise matters."));

            string jsonString = JsonSerializer.Serialize(journals, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, jsonString);
            Console.WriteLine("Масив журналів успішно серіалізовано у файл!");

            string loadedJson = File.ReadAllText(filePath);
            Journal[] deserializedJournals = JsonSerializer.Deserialize<Journal[]>(loadedJson);

            Console.WriteLine("\n=== Дані після десеріалізації ===");
            foreach (var j in deserializedJournals)
            {
                Console.WriteLine(j);
                foreach (var art in j.Articles)
                {
                    Console.WriteLine($" Стаття: \"{art.Title}\"");
                    Console.WriteLine($" Обсяг: {art.CharCount} знаків | Анонс: {art.Announcement}");
                    Console.WriteLine(new string('-', 50));
                }
            }
        }
    }
}