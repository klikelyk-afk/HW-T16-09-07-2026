using System;
using System.Collections.Generic;
using System.Text;

namespace SerializationApp
{
    public class Article
    {
        public string Title { get; set; }
        public int CharCount { get; set; }
        public string Announcement { get; set; }

        public Article() { }

        public Article(string title, int charCount, string announcement)
        {
            Title = title;
            CharCount = charCount;
            Announcement = announcement;
        }

        public override string ToString() => $"Стаття: \"{Title}\" ({CharCount} симв.) - {Announcement}";
    }
}