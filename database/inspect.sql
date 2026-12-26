-- Open dict.db in DB Browser for SQLite and run each statement.
SELECT name, sql FROM sqlite_master WHERE type='table';
SELECT id, word, meaning, russian, description, favorite FROM words ORDER BY id;
SELECT COUNT(*) AS total FROM words;
SELECT * FROM words WHERE favorite = 1;
SELECT * FROM words WHERE word = 'book' COLLATE NOCASE;
SELECT * FROM words WHERE word LIKE 't%';
SELECT * FROM words WHERE word LIKE '%oo%';
