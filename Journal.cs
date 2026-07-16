using System;
using System.Collections.Generic;

namespace SerializationApp
{
    public class Journal
    {
        public string Title { get; set; }
        public string Publisher { get; set; }
        public DateTime ReleaseDate { get; set; }
        public int Pages { get; set; }

        public List<Article> Articles { get; set; } = new List<Article>();

        public Journal() { }

        public Journal(string title, string publisher, DateTime releaseDate, int pages)
        {
            Title = title;
            Publisher = publisher;
            ReleaseDate = releaseDate;
            Pages = pages;
        }

        public void AddArticle(Article article)
        {
            Articles.Add(article);
        }

        public override string ToString() =>
            $"Журнал: \"{Title}\" | Видавець: {Publisher} | Статей: {Articles.Count}";
    }
}