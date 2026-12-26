using System;
using System.IO;
using System.Linq;
using DictionaryApp;

internal static class Program
{
    private static void Check(bool condition, string name)
    {
        if (!condition) throw new Exception("FAIL: " + name);
        Console.WriteLine("PASS: " + name);
    }
    private static int Main(string[] args)
    {
        string folder = Path.Combine(Path.GetTempPath(), "DictionaryTests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        string path = Path.Combine(folder, "dict.db");
        try
        {
            File.Copy(args[0], path);
            var repo = new WordRepository(path);
            Check(repo.ReadAll().Count == 16, "16 seed words");
            Check(WordRepository.Filter(repo.ReadAll(), "BOOK", SearchMode.Exact, false).Single().Meaning == "ном", "exact English ignores case");
            Check(WordRepository.Filter(repo.ReadAll(), "НОМ", SearchMode.Exact, false).Single().Word == "book", "Mongolian ignores case");
            Check(WordRepository.Filter(repo.ReadAll(), "КНИГА", SearchMode.Exact, false).Single().Word == "book", "Russian ignores case");
            Check(WordRepository.Filter(repo.ReadAll(), "th", SearchMode.StartsWith, false).Single().Word == "three", "prefix search");
            Check(WordRepository.Filter(repo.ReadAll(), "oo", SearchMode.Contains, false).Select(w => w.Word).SequenceEqual(new[] { "book", "moon" }), "substring search");
            Check(WordRepository.Filter(repo.ReadAll(), "%", SearchMode.Contains, false).Count == 0, "literal wildcard");
            repo.Save(new WordEntry { Word="reader's", Meaning="уншигчийн", Russian="читателя", Description="Тайлбар ' Unicode" }, true);
            var added = repo.ReadAll().Single(w => w.Word == "reader's");
            Check(repo.ReadAll().Count == 17, "parameterized insert with apostrophe");
            bool duplicate = false;
            try { repo.Save(new WordEntry { Word="BOOK", Meaning="ном", Russian="книга" }, true); }
            catch (InvalidOperationException) { duplicate = true; }
            Check(duplicate, "duplicate rejected");
            bool blank = false;
            try { repo.Save(new WordEntry { Word=" ", Meaning="ном", Russian="книга" }, true); }
            catch (InvalidOperationException) { blank = true; }
            Check(blank, "empty input rejected");
            added.Description = "Өөрчлөгдсөн тайлбар";
            repo.Save(added, false);
            repo.SetFavorite(added.Id, true);
            var reopened = new WordRepository(path);
            Check(reopened.ReadAll().Single(w => w.Id == added.Id).Description == added.Description, "edit persists after reopen");
            Check(WordRepository.Filter(reopened.ReadAll(), "", SearchMode.Contains, true).Single().Id == added.Id, "favorite persists");
            repo.SetFavorite(added.Id, false);
            Check(WordRepository.Filter(repo.ReadAll(), "", SearchMode.Contains, true).Count == 0, "unfavorite");
            repo.Delete(added.Id);
            Check(new WordRepository(path).ReadAll().Count == 16, "delete persists");
            Console.WriteLine("ALL TESTS PASSED"); return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
        finally { try { Directory.Delete(folder, true); } catch { } }
    }
}
