from flask import Flask, request, jsonify
from flask_cors import CORS
# GÜNCELLEME: Kendi yazdığımız recommender modülünü import ediyoruz.
from recommender import Recommender

# --- Flask API Kurulumu ---
app = Flask(__name__)
CORS(app)

# Uygulama başlarken Recommender'ı bir kere oluştur.
# Bu, her istekte modeli tekrar tekrar yüklememizi engeller.
try:
    recommender_instance = Recommender()
    print("✅ Recommender başarıyla yüklendi.")
except Exception as e:
    print(f"❌ Recommender yüklenirken ciddi bir hata oluştu: {e}")
    recommender_instance = None


@app.route("/recommend", methods=['GET'])
def recommend():
    if not recommender_instance:
        return jsonify({"error": "Recommender servisi başlatılamadı."}), 503  # Service Unavailable

    genre = request.args.get('genre')
    if not genre:
        return jsonify({"error": "Genre parametresi eksik"}), 400

    try:
        recommendations_df = recommender_instance.recommend_varied_films(genre)

        if recommendations_df.empty:
            return jsonify([])

        # Gerekli sütunları seçerek çıktıyı oluştur
        output_df = recommendations_df[["title", "emotion_score", "vote_average", "final_score", "genre_group"]]

        result = output_df.to_dict(orient="records")
        return jsonify(result)

    except Exception as e:
        # Hata ayıklama için hatayı konsola yazdır
        print(f"Hata oluştu: {e}")
        return jsonify({"error": "Öneri yapılırken bir hata oluştu."}), 500


if __name__ == '__main__':
    # Bu API'yi 5001 portunda çalıştır.
    app.run(port=5001, debug=True)
