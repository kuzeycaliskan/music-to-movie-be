namespace Music2Movie.Models;

public class MovieRecommendation
{
    public string Title { get; set; }
    public double Imdb { get; set; } // 'vote_average' yerine doğrudan 'Imdb' kullanacağız.
    public string PosterUrl { get; set; }
    public double EmotionScore { get; set; }
    public double FinalScore { get; set; }
    public string GenreGroup { get; set; }
}