using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Linq;

namespace DictionaryApp
{
    public sealed class WordEntry
    {
        public long Id { get; set; }
        public string Word { get; set; }
        public string Meaning { get; set; }
        public string Russian { get; set; }
        public string Description { get; set; }
        public bool Favorite { get; set; }
    }

    public enum SearchMode { Contains, Exact, StartsWith }

    public sealed class WordRepository
    {
        public string DatabasePath { get; private set; }
        public WordRepository(string path)
        {
            DatabasePath = Path.GetFullPath(path);
            if (!File.Exists(DatabasePath))
                throw new FileNotFoundException("dict.db файл олдсонгүй. ZIP-ийг бүтнээр задлах эсвэл дахин суулгана уу.", DatabasePath);
            // Validate the expected schema immediately; never silently reset a damaged DB.
            ReadAll();
        }
        private SQLiteConnection Open()
        {
            var builder = new SQLiteConnectionStringBuilder
            {
                DataSource = DatabasePath, Version = 3, FailIfMissing = true, Pooling = false
            };
            var connection = new SQLiteConnection(builder.ConnectionString);
            try { connection.Open(); return connection; }
            catch { connection.Dispose(); throw; }
        }
        public List<WordEntry> ReadAll()
        {
            var list = new List<WordEntry>();
            using (var connection = Open())
            using (var command = new SQLiteCommand(
                "SELECT id, word, meaning, russian, description, favorite FROM words ORDER BY id", connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read()) list.Add(new WordEntry {
                    Id = reader.GetInt64(0), Word = reader.GetString(1), Meaning = reader.GetString(2),
                    Russian = reader.GetString(3), Description = reader.GetString(4), Favorite = reader.GetInt64(5) == 1
                });
            }
            return list;
        }
        // .NET comparison supports Mongolian/Russian case folding, unlike SQLite's default ASCII LIKE.
        public static List<WordEntry> Filter(IEnumerable<WordEntry> words, string query, SearchMode mode, bool favoritesOnly)
        {
            query = (query ?? "").Trim();
            return words.Where(w => (!favoritesOnly || w.Favorite) &&
                (query.Length == 0 || Matches(w.Word, query, mode) || Matches(w.Meaning, query, mode) ||
                 Matches(w.Russian, query, mode))).ToList();
        }
        private static bool Matches(string value, string query, SearchMode mode)
        {
            switch (mode)
            {
                case SearchMode.Exact: return string.Equals(value, query, StringComparison.OrdinalIgnoreCase);
                case SearchMode.StartsWith: return value.StartsWith(query, StringComparison.OrdinalIgnoreCase);
                default: return value.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
            }
        }
        public void Save(WordEntry entry, bool isNew)
        {
            entry.Word = (entry.Word ?? "").Trim();
            entry.Meaning = (entry.Meaning ?? "").Trim();
            entry.Russian = (entry.Russian ?? "").Trim();
            entry.Description = (entry.Description ?? "").Trim();
            if (entry.Word.Length == 0 || entry.Meaning.Length == 0 || entry.Russian.Length == 0)
                throw new InvalidOperationException("Англи, Монгол, Орос гурван талбарыг бөглөнө үү.");
            if (entry.Word.Length > 100 || entry.Meaning.Length > 200 || entry.Russian.Length > 200 || entry.Description.Length > 1000)
                throw new InvalidOperationException("Талбарын урт зөвшөөрөгдөх хэмжээнээс хэтэрсэн байна.");
            if (ReadAll().Any(w => (isNew || w.Id != entry.Id) && string.Equals(w.Word, entry.Word, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Энэ англи үг бүртгэлтэй байна. Сонгоод Засах товчийг ашиглана уу.");
            using (var connection = Open())
            using (var command = new SQLiteCommand(isNew
                ? "INSERT INTO words(word,meaning,russian,description,favorite) VALUES(@word,@meaning,@russian,@description,@favorite)"
                : "UPDATE words SET word=@word,meaning=@meaning,russian=@russian,description=@description,favorite=@favorite WHERE id=@id", connection))
            {
                command.Parameters.AddWithValue("@word", entry.Word);
                command.Parameters.AddWithValue("@meaning", entry.Meaning);
                command.Parameters.AddWithValue("@russian", entry.Russian);
                command.Parameters.AddWithValue("@description", entry.Description);
                command.Parameters.AddWithValue("@favorite", entry.Favorite ? 1 : 0);
                command.Parameters.AddWithValue("@id", entry.Id);
                if (command.ExecuteNonQuery() != 1) throw new InvalidOperationException("Үг олдсонгүй. Жагсаалтыг шинэчилнэ үү.");
            }
        }
        public void Delete(long id) { Execute("DELETE FROM words WHERE id=@id", id, false); }
        public void SetFavorite(long id, bool value) { Execute("UPDATE words SET favorite=@value WHERE id=@id", id, value); }
        private void Execute(string sql, long id, bool value)
        {
            using (var connection = Open())
            using (var command = new SQLiteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", id);
                command.Parameters.AddWithValue("@value", value ? 1 : 0);
                if (command.ExecuteNonQuery() != 1) throw new InvalidOperationException("Сонгосон үг олдсонгүй.");
            }
        }
    }
}
