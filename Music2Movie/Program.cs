using Music2Movie.Services;

var builder = WebApplication.CreateBuilder(args);

// ------------------- SERVİSLERİ EKLEME (Dependency Injection) -------------------

// 1. Controller'ları ve servislerini devreye alır. API Controller'ların çalışması için zorunludur.
// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // JSON property isimlerini camelCase (örn: accessToken) olarak ayarla.
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });

// 2. Backend'den Spotify API'sine HTTP istekleri atabilmek için HttpClient servisini ekler.
builder.Services.AddHttpClient();

// Analysis Service
builder.Services.AddScoped<IMusicAnalysisService, MusicAnalysisService>();

// Recommendation Service
builder.Services.AddScoped<IMovieRecommendationService, MovieRecommendationService>();

// 3. Kendi yazdığın Spotify servislerini uygulamaya tanıtma.
builder.Services.AddScoped<ISpotifyAuthService, SpotifyAuthService>();
builder.Services.AddScoped<ISpotifyApiService, SpotifyApiService>();

// 4. Tarayıcı güvenlik kuralları (CORS) için bir politika ekliyoruz.
// Bu, frontend'in (Ionic uygulamanın) backend'e sorunsuzca istek atabilmesini sağlar.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowIonicApp", policy =>
    {
        policy.WithOrigins("http://localhost:8100", "https://a3a1-213-14-174-227.ngrok-free.app") // Frontend'in adresleri
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});


// ------------------- UYGULAMAYI YAPILANDIRMA -------------------

var app = builder.Build();

// Geliştirme ortamındaysak Swagger gibi araçları etkinleştirebiliriz (isteğe bağlı).
if (app.Environment.IsDevelopment())
{
    // Swagger/OpenAPI kullanmak istersen bu satırları açabilirsin
    // builder.Services.AddEndpointsApiExplorer();
    // builder.Services.AddSwaggerGen();
    // app.UseSwagger();
    // app.UseSwaggerUI();
}

// 5. Proxy ile HTTP üzerinden çalıştığımız için bu satır kapalı kalmalı.
// app.UseHttpsRedirection();

// 6. Yukarıda tanımladığımız CORS politikasını uygulamaya dahil et.
app.UseCors("AllowIonicApp");

// 7. Yetkilendirme (Authorization) mekanizmalarını devreye alır.
app.UseAuthorization();

// 8. EN ÖNEMLİ SATIR: Controller'lardaki [Route], [HttpGet], [HttpPost] gibi
// öznitelikleri okuyarak API endpoint'lerini oluşturur ve aktif hale getirir.
app.MapControllers();

// 9. Uygulamayı çalıştırır.
app.Run();