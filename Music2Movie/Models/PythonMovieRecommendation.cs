namespace Music2Movie.Models;

/// <summary>
/// Python ML servisinden dönen ham veriyi birebir karşılamak için
/// kullanılan bir Veri Aktarım Nesnesi (DTO).
/// </summary>
public class PythonMovieRecommendation 
{
    public string Title { get; set; }
    public double VoteAverage { get; set; }
    public double EmotionScore { get; set; }
    public double FinalScore { get; set; }
    public string GenreGroup { get; set; }
}