CREATE TABLE words (
 id INTEGER PRIMARY KEY AUTOINCREMENT,
 word TEXT NOT NULL COLLATE NOCASE UNIQUE CHECK(length(trim(word)) BETWEEN 1 AND 100),
 meaning TEXT NOT NULL CHECK(length(trim(meaning)) BETWEEN 1 AND 200),
 russian TEXT NOT NULL CHECK(length(trim(russian)) BETWEEN 1 AND 200),
 description TEXT NOT NULL DEFAULT '' CHECK(length(description) <= 1000),
 favorite INTEGER NOT NULL DEFAULT 0 CHECK(favorite IN (0,1))
);
