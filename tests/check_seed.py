"""Validate packaged SQLite data without modifying the original database."""
from pathlib import Path
import sqlite3, tempfile, shutil, json
root = Path(__file__).resolve().parents[1]
seed = root / 'Dictionary' / 'dict.db'
with tempfile.TemporaryDirectory() as tmp:
    dbfile = Path(tmp) / 'dict.db'
    shutil.copy2(seed, dbfile)
    with sqlite3.connect(dbfile) as db:
        assert db.execute('PRAGMA integrity_check').fetchone()[0] == 'ok'
        columns = [row[1] for row in db.execute('PRAGMA table_info(words)')]
        assert columns == ['id','word','meaning','russian','description','favorite']
        assert db.execute('SELECT COUNT(*) FROM words').fetchone()[0] == 16
        expected = json.loads((root/'database/seed.json').read_text(encoding='utf-8'))
        actual = [dict(zip(['word','meaning','russian','description'], row)) for row in db.execute('SELECT word,meaning,russian,description FROM words ORDER BY id')]
        assert expected == actual
        for bad in [('', 'a', 'b', 0), ('BOOK','a','b',0), ('test','a','b',2)]:
            try:
                db.execute('INSERT INTO words(word,meaning,russian,favorite) VALUES(?,?,?,?)',bad)
            except sqlite3.IntegrityError:
                pass
            else:
                raise AssertionError('Invalid row accepted')
        db.execute('INSERT INTO words(word,meaning,russian,description) VALUES(?,?,?,?)',("reader's",'уншигчийн','читателя',"Ө ү '"))
        key = db.execute('SELECT last_insert_rowid()').fetchone()[0]
        db.execute('UPDATE words SET description=?, favorite=1 WHERE id=?',('Шинэ тайлбар',key))
    with sqlite3.connect(dbfile) as db:
        assert db.execute('SELECT description,favorite FROM words WHERE id=?',(key,)).fetchone() == ('Шинэ тайлбар',1)
        db.execute('DELETE FROM words WHERE id=?',(key,))
    with sqlite3.connect(dbfile) as db:
        assert db.execute('SELECT COUNT(*) FROM words').fetchone()[0] == 16
print('PASS: integrity, schema, seed consistency, constraints, Unicode, insert/update/favorite/reopen/delete')
