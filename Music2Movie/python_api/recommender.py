import os
import pandas as pd
import joblib
import gdown

class Recommender:
    def __init__(self, model_path="emotion_score_model.pkl", data_path="movie_df_ml.csv"):
        self.ensure_data_files(model_path, data_path)

        self.model = joblib.load(model_path)

        self.movie_df = pd.read_csv(
            data_path,
            encoding="ISO-8859-1",
            on_bad_lines='skip'
        )

        self.movie_df["emotion_score"] = pd.to_numeric(self.movie_df["emotion_score"], errors="coerce")
        self.X_columns = self.model.feature_names_in_

    def ensure_data_files(self, model_path, data_path):
        if not os.path.exists(model_path):
            print("Model indiriliyor...")
            MODEL_URL = "https://drive.google.com/uc?id=1OPw9MxGWBqUCxFhezObCohf5J-EQ9xRM"
            gdown.download(MODEL_URL, model_path, quiet=False)

        if not os.path.exists(data_path):
            print(f"HATA: '{data_path}' bulunamadı. Lütfen bu dosyayı app.py ile aynı dizine koyun.")

    def recommend_varied_films(self, genre_keyword, tolerance=3.0, top_n=3, candidate_pool=15):
        matched_cols = [col for col in self.X_columns if genre_keyword.lower() in col.lower()]

        # --- GÜNCELLEME BAŞLANGICI ---
        # Bu, her iki senaryoda da döndüreceğimiz standart sütun listesidir.
        output_columns = ["title", "emotion_score", "vote_average", "final_score", "genre_group"]

        if not matched_cols:
            pool = self.movie_df.sort_values(by="final_score", ascending=False).head(candidate_pool)
            sampled = pool.sample(n=min(top_n, len(pool)))

            # Eksik olan 'emotion_score' ve 'final_score' sütunlarını varsayılan
            # değerlerle oluşturuyoruz ki C# tarafı hata vermesin.
            # Eğer bu sütunlar zaten varsa, bu kod bir şey yapmaz.
            if 'emotion_score' not in sampled.columns:
                sampled['emotion_score'] = 0.0
            if 'final_score' not in sampled.columns:
                sampled['final_score'] = 0.0

            return sampled[output_columns]

        # ... (Başarılı senaryo aynı şekilde devam eder) ...
        input_df = pd.DataFrame(data=[0]*len(self.X_columns), index=self.X_columns).T
        for col in matched_cols:
            input_df.at[0, col] = 1

        predicted_score = self.model.predict(input_df)[0]

        mask = self.movie_df["emotion_score"].between(predicted_score - tolerance, predicted_score + tolerance)
        filtered = self.movie_df[mask]

        if filtered.empty:
            pool = self.movie_df.sort_values(by="final_score", ascending=False).head(candidate_pool)
            sampled = pool.sample(n=min(top_n, len(pool)))
            if 'emotion_score' not in sampled.columns:
                sampled['emotion_score'] = 0.0
            return sampled[output_columns]

        filtered_sorted = filtered.sort_values(by="final_score", ascending=False).head(candidate_pool)
        sampled = filtered_sorted.sample(n=min(top_n, len(filtered_sorted)))

        return sampled[output_columns]