using System;
using System.Collections.Generic;

 public class NewsArticle
    {
    public string Title { get; }
    public string Description { get; }

    public NewsArticle(string Title , string Describtion)
    { 
        this.Title = Title;
        this.Description = Describtion;
    }

    }

public class NewsPublisher
{
    public event EventHandler<NewsArticle> NewNewsPublished;

    public void PublishNews(string Title , string Description)
    {
        var Article = new NewsArticle(Title , Description);

        OnNewNewsPublished(Article);
    }

    protected virtual void OnNewNewsPublished(NewsArticle Article)
    {
        NewNewsPublished?.Invoke(this, Article);
    }


}

public class NewsSubscriber
{
    public string Name { get; }

    public NewsSubscriber(string Name)
    {
        this.Name = Name;
    }

    public void Subscribe(NewsPublisher Article)
    {
        Article.NewNewsPublished += HandleNewNews;
    }
    public void UnSubscribe(NewsPublisher Article)
    {
        Article.NewNewsPublished -= HandleNewNews;

    }

    public void HandleNewNews(object Sender , NewsArticle Article)
    {
        Console.WriteLine($"\n\n Subscriber {Name} Resived New News");
        Console.WriteLine($"Title : {Article.Title}");
        Console.WriteLine($"Describtion {Article.Description}");
    }

}

    internal class Program
    {
        static void Main(string[] args)
        {
            NewsPublisher pub1 = new NewsPublisher();
            NewsSubscriber subscriber1 = new NewsSubscriber("Subscriber1");

            subscriber1.Subscribe( pub1 );
            pub1.PublishNews("A Critical Thing Happend" , "New Critica News Happend");
        

            NewsSubscriber Subscriber2 = new NewsSubscriber("Subscriber2");
            Subscriber2.Subscribe( pub1 );
            pub1.PublishNews("Tech News", "New Tech Just Arrived");

            Subscriber2.UnSubscribe( pub1 );
            pub1.PublishNews("Weather is good today","Its warm and sunny");

            subscriber1.UnSubscribe( pub1 );
            pub1.PublishNews("Last Important Todays News", "New News for today");


        Console.ReadLine();

        }
    }

