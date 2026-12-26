# Validation — 2026-12-26

- .NET Framework 4.8 WinForms Release build: PASS, 0 warnings / 0 errors.
- .NET Framework 4.8 SmokeTests Release build: PASS, 0 warnings / 0 errors.
- Same WordRepository.cs and tests/Program.cs executed in a .NET 8 Linux runner:
  14 PASS, using System.Data.SQLite 2.0.5 and SourceGear.sqlite3 3.50.3.
- Windows x64 executable and native SQLite DLL packaged in publish/.
- SQLite integrity, schema, seed consistency, constraints and persistence: PASS.
- Original seed database remains at 16 rows, 0 favorites.

## Actual C# test cases passed

1. 16 seed words.
2. Exact English case-insensitive search.
3. Mongolian case-insensitive search.
4. Russian case-insensitive search.
5. Prefix search.
6. Substring search (book and moon for oo).
7. Literal wildcard input.
8. Parameterized insert with apostrophe.
9. Duplicate rejection.
10. Empty input rejection.
11. Edited description persists after new repository instance.
12. Favorite persists after new repository instance.
13. Unfavorite.
14. Delete persists.

## Not executed here

- Native Windows GUI interactions and 100% / 150% DPI layout.
- .NET Framework runtime smoke tests on Windows.
- Inno Setup compiler, installation, shortcuts and uninstall/reinstall behavior.

Run Build-Setup.bat on Windows to run the Framework tests and build Setup.exe.
No precompiled Setup.exe is claimed or included.
