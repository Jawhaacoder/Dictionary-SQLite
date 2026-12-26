# Эндээс эхэл

## 1. Ажиллуулах

Шууд турших: ZIP-ийг бүтнээр задалсны дараа `publish\dictionary.exe` дээр хоёр дар.
Доторх DLL болон dict.db файлуудыг хамт байлгана. .NET Framework 4.8 шаардлагатай.

Кодыг Visual Studio-д нээх:

1. ZIP → баруун товч → Extract All.
2. Задалсан `Dictionary_SQLite_Setup` хавтас доторх **Dictionary.sln**-ийг нээ.
3. Visual Studio NuGet restore хийхэд интернет хэрэгтэй. `.NET desktop development`
   workload байхгүй бол Visual Studio Installer → Modify хэсгээс нэм.
4. **F5** дар. Шинэ project үүсгэж код хуулж тавих шаардлагагүй.

Ажилласны дараа интернетгүй ашиглаж болно. Бэлэн `dict.db` нь 16 үгтэй.
Үндсэн байрлал зурагтай адил, шаардлагын нэмэлтүүд нь хайлтын төрөл ба тайлбарын мөр.

## 2. Setup.exe үүсгэх

1. Программаа хааж, Visual Studio debug ажиллаж байвал Shift+F5 дар.
2. https://jrsoftware.org/isdl.php хаягаас **Inno Setup 6** суулга.
3. Төслийн хавтас дахь **Build-Setup.bat** дээр хоёр дар.
4. SQLite tests болон build дууссаны дараа `installer-output` хавтас нээгдэнэ.
5. Тэндхийн **Setup.exe**-г ажиллуулж суулга.
6. Start цэс → **Толь бичиг**. Desktop shortcut-ыг Setup дотор сонгож болно.

Setup өөр дээрээ .NET Framework 4.8-ийн суулгагч агуулаагүй. Байхгүй компьютерт
шаардлагыг тайлбарлаж зогсоно; Framework 4.8 суулгаад дахин ажиллуул.
ZIP-д compile хийсэн Setup.exe агуулаагүй. Дээрх BAT түүнийг Windows дээр үүсгэнэ.

## 3. Одоо байгаа GitHub repository-д оруулах

Хуучин dictionary төслийн файлуудыг дарж солихгүйгээр шинэ хувилбарыг тусад нь нэмнэ.

1. Одоогийн repo хавтсаа нээ:
   `C:\Users\PC\source\repos\dictionary`
2. Тэнд **SQLiteVersion** нэртэй шинэ хавтас үүсгэ.
3. Задалсан багцын **доторх бүх файлыг** SQLiteVersion дотор хуул.
   Зөв бүтэц: `dictionary\SQLiteVersion\Dictionary.sln`.
4. SQLiteVersion дотор Build-Setup.bat ажиллуулж Setup үүсгэ.
5. Доорх командыг Visual Studio → Developer PowerShell дотор мөр бүрээр ажиллуул.

```powershell
cd "C:\Users\PC\source\repos\dictionary"
git remote -v
git status
```

Remote нь `https://github.com/Jawhaacoder/dictionary.git` руу зааж байгааг шалга.
Үгүй бол шууд push хийхгүй, зөв repo-г эхлээд нээ.

```powershell
Copy-Item .\SQLiteVersion\README.md .\README.md
New-Item -ItemType Directory -Force .\publish | Out-Null
Copy-Item .\SQLiteVersion\publish\* .\publish -Recurse -Force
New-Item -ItemType Directory -Force .\installer-output | Out-Null
Copy-Item .\SQLiteVersion\installer-output\Setup.exe .\installer-output\Setup.exe -Force
git add README.md SQLiteVersion
git add -f publish installer-output/Setup.exe SQLiteVersion/Dictionary/dict.db
git diff --cached --stat
git commit -m "Add SQLite dictionary and Windows installer"
git push
```

Энэ copy нь root publish дотор ижил нэртэй өмнөх файлуудыг шинэчилнэ.
Тэнд өөрийн нэмсэн өгөгдөл байгаа бол урьдчилж `dict.db`-г нөөцөл.
`git diff --cached --stat`-д .vs, bin, obj орсон бол commit хийхээс өмнө зогсоож шалга.
GitHub файл тус бүрийн 100 MB хязгаарт хүрвэл том файлыг Releases-д байрлуул.
`git push` rejected бол force push хийхгүй; гарсан алдааг харуулж тохирох merge/rebase хий.

GitHub шинэ repository-д оруулах бол Visual Studio → Git → Create Git Repository,
repository name `dictionary`, Visibility `Public`, өөрийн аккаунт → Create and Push.
Гэхдээ өмнөх dictionary repo байгаа тул дээрх одоогийн repo-д нэмэх аргыг хэрэглэ.

## 4. Багшид өгөх

- Repository: https://github.com/Jawhaacoder/dictionary
- Root `installer-output/Setup.exe`: татаж суулгах.
- `SQLiteVersion/Dictionary.sln`: код нээх.
- `SQLiteVersion/Dictionary/dict.db`: жишээ SQLite сан.
- Суулгасан апп дахь Тухай → сангийн байршил: нэмсэн/зассан бодит өгөгдөл.
- `SQLiteVersion/database/inspect.sql`: сан шалгах SQL командууд.

GitHub дээр source, publish, Setup байгаа эсэхийг refresh хийж шалга.
Багш өөрийн компьютер дээр шинээр суулгахад 16 эх үг харагдана. Таны компьютерт
нэмсэн үг автоматаар багш руу синк хийхгүй; энэ нь offline SQLite хувилбар.
