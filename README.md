# Толь бичгийн программ 1.0

Windows дээр ажилладаг Англи / Монгол / Орос толь бичиг. C# Windows Forms,
.NET Framework 4.8, SQLite (`dict.db`) ашиглана. Visual Studio 2022 болон түүнээс
шинэ хувилбарт нээнэ. Үндсэн харагдах байдал нь өгсөн зурагтай ижил: дээр хайлт,
дунд гурван хэл + ★ хүснэгт, доор оруулах талбарууд болон үйлдлийн товчнууд.
Шаардлагын дагуу хайлтын төрөл, тайлбарын талбар нэмж оруулсан.

## Онцлог

- Гурван хэлээр үг хайх, орчуулга болон тайлбар харах.
- Үг нэмэх / засах / устгах. Устгахын өмнө баталгаажуулна.
- Яг таарсан / эхлэлээр / хэсэгчлэн хайлт; Монгол, Орос том жижиг үсгийг ялгахгүй.
- ★ Санах, санасан үгсийг шүүх; тэмдэглэгээ хааж нээхэд хадгалагдана.
- 16 жишээ үгтэй. Англи үг давхардахгүй.
- `dict.db` файлд өгөгдөл хадгалдаг тул интернетгүй ажиллана.
- Өөрчлөлт бүр SQLite-д шууд хадгалагдана. Цэвэрлэх нь зөвхөн оруулах талбаруудыг цэвэрлэнэ.

## Шаардлага

**Ажиллуулах:** Windows 10 / 11, x64, .NET Framework 4.8 эсвэл 4.8.1.
.NET 8/10/11 нь .NET Framework 4.8-ыг орлохгүй.

**Хөгжүүлэх:** Visual Studio 2022 буюу шинэ хувилбар, `.NET desktop development`
workload, анхны NuGet restore хийх интернет. NuGet: `System.Data.SQLite 2.0.5`,
`SourceGear.sqlite3 3.50.3`. `Microsoft.NETFramework.ReferenceAssemblies 1.0.3`
нь compile-time reference assemblies. SQLite native x64 DLL автоматаар output руу хуулна.

**Setup үүсгэх:** [Inno Setup 6](https://jrsoftware.org/isdl.php).

## Суулгах

1. GitHub-ийн `installer-output/Setup.exe` эсвэл Releases дахь `Setup.exe`-г татна.
   Эх кодын ZIP-д compiled Setup ороогүй бол доорх “Setup үүсгэх” алхмаар эхлээд үүсгэнэ.
2. Setup-ийг ажиллуулж Next → Install → Finish дарна.
3. Start цэснээс **Толь бичиг** программыг нээнэ.
4. Desktop shortcut хэрэгтэй бол суулгах үеийн сонголтыг тэмдэглэнэ.

`dict.db` нь `.exe`-тэй нэг хавтаст байх ёстой. Суулгагч нэг хэрэглэгчид зориулж
`%LOCALAPPDATA%\Programs\JawhaaDictionary` дотор суулгана. Ингэснээр админ эрхгүй
өгөгдөл бичиж чадна. Бүх файлыг Program Files руу гараар зөөхгүй.
Дахин суулгахад санг дарж солихгүй, uninstall хийсэн ч `dict.db`-г хадгална.
Бүрэн устгахыг хүсвэл эхлээд нөөцлөөд үлдсэн санг өөрөө устгана.
Багшийн компьютер өөрийн локал сантай; Firebase/cloud синхрончлол ашиглаагүй.

## Хөгжүүлэгчдэд

```powershell
git clone https://github.com/Jawhaacoder/dictionary.git
```

Энэ багцыг repo-д `SQLiteVersion` нэртэй хавтсанд байрлуулсан бол:

1. `SQLiteVersion\Dictionary.sln` файлыг Visual Studio-д нээнэ.
2. NuGet restore дуусахыг хүлээнэ (эсвэл Solution → Restore NuGet Packages).
3. **F5** дарна. `dict.db` нь анхны build үед `Dictionary\bin\Debug` руу автоматаар хуулна.
4. Интерфэйс `MainForm.cs`, сангийн үйлдлүүд `WordRepository.cs` дотор бий.
   UI нь кодоор үүсдэг тул харагдах байдлыг F5-ээр үзнэ; хоосон Designer нь алдаа биш.

Шинэ багц нь өмнөх .NET 10 / Firebase төслөөс тусдаа. Хуучин Form1.cs дээр кодыг
хэсэгчлэн хуулж холихгүй; энэ `.sln`-ийг бүтнээр нээнэ.

## Build болон Setup үүсгэх

1. ZIP-ийг **Extract All** хийж бүтнээр задална.
2. `Build.bat`-ыг ажиллуулна. SQLite-ийн автомат шалгалтуудыг ажиллуулж,
   Release build хийж `publish/` багц үүсгэнэ. `publish\dictionary.exe`-г нээж шалгана.
3. Inno Setup 6 суулгана.
4. `Build-Setup.bat`-ыг ажиллуулна. Бүх шалгалт, build амжилттай бол
   **`installer-output\Setup.exe`** үүснэ.
5. Setup-ийг ажиллуулж суулгаад Start цэснээс нээж шалгана.

BAT нь зөвхөн энэ төслийн PowerShell скриптийг тухайн process-д ажиллуулах
ExecutionPolicy параметр хэрэглэдэг; системийн бодлогыг байнга өөрчлөхгүй.
Байгууллагын бодлого хориглосон бол админаас зөвшөөрөл авна; хамгаалалтыг унтраахгүй.

Суулгагчийн wizard нь англи; үндсэн программ нь Монгол интерфэйстэй.
`Setup.exe` нь гарын үсэг зураагүй сургалтын build байна.

## Өгөгдлийн сангийн бүтэц

Хүснэгт: **words**

| Талбар | Төрөл | Тайлбар |
|---|---|---|
| id | INTEGER PRIMARY KEY AUTOINCREMENT | Үгийн дугаар |
| word | TEXT NOT NULL UNIQUE | Англи үг, том жижиг үсэг үл ялгах давхардлын шалгалт |
| meaning | TEXT NOT NULL | Монгол орчуулга |
| russian | TEXT NOT NULL | Орос орчуулга |
| description | TEXT NOT NULL | Үгийн тайлбар |
| favorite | INTEGER NOT NULL DEFAULT 0 | Санасан бол 1, бусад үед 0 |

Жишээ шаардлагын `id, word, meaning` талбарууд дээр Орос хэл, тайлбар, санах
боломжид хэрэгтэй гурван талбар нэмсэн. SQL бүтэц: `database/schema.sql`.
Жишээ өгөгдөл: `database/seed.json` ба `Dictionary/dict.db`.

## Багш өгөгдлийн санг шалгах

1. Программын **Тухай** товчоор ашиглаж байгаа `dict.db`-ийн яг замыг харна.
2. Программыг хаана. Тэр файлыг DB Browser for SQLite зэрэг SQLite үзэгчээр нээнэ.
3. Browse Data → `words` сонгоно.
4. Execute SQL дотор `database/inspect.sql`-ийн SELECT асуулгуудыг ажиллуулна.
5. Программд үг нэмээд хааж, сангаа дахин нээхэд шинэ мөрийг харж болно.

`Dictionary/dict.db` нь эх жишээ сан. Debug, publish, суулгасан программын
сангууд тусдаа хуулбар тул өөрчилсөн зөв файлаа нээх хэрэгтэй.
Нөөцлөхдөө программыг хаагаад `dict.db` файлыг хуулна.

## Шалгах жагсаалт

- F5: бүх багана, товч харагдах; 100% болон 150% DPI дээр шалгах.
- book / BOOK / НОМ / КНИГА гэж хайх.
- `th` → Эхлэлээр; `oo` → Хэсэгчлэн; `book` → Яг таарсан.
- Үг нэмэх, засах, давхардсан/хоосон үг оруулах, устгахын Cancel/No-г шалгах.
- ★ дээр дарж санах; санасан жагсаалт руу орж дахин тэмдэглэгээг арилгах.
- Хааж нээгээд өгөгдөл болон ★ хадгалагдсан эсэхийг шалгах.
- Setup суулгах → шинэ үг нэмэх → дахин Setup суулгах → шинэ үг хадгалагдсан эсэх.

## GitHub

Одоогийн repository-д өмнөх файлуудыг устгахгүйгээр нэмэх зааврыг
**START_HERE_MN.md** файлаас үзнэ. README-г repo root руу хуулж шинэ хувилбарыг заана.
Энэ ZIP-д хөрвүүлсэн `publish/` багц орсон. `installer-output/Setup.exe` нь Windows
дээр Build-Setup.bat ажиллуулсны дараа бий болно. Setup-г Releases-д байрлуулж болно.

## Баталгаажуулалтын хүрээ

Үндсэн WinForms .NET Framework 4.8 төсөл болон тестийн төсөл Linux орчноос
cross-compile хийхэд **0 алдаа, 0 анхааруулга** гарсан. Хөрвүүлсэн `publish/`
багцыг ZIP-д оруулсан. `WordRepository.cs`-ийн яг ижил кодыг .NET 8 Linux тестийн
runner дээр System.Data.SQLite 2.0.5 + SourceGear.sqlite3 ашиглан ажиллуулж,
**14 шалгалт амжилттай** гарсан. Энэ нь Windows UI-г ажиллуулж шалгасантай адил биш.
`dict.db` integrity/schema/constraints/persistence шалгалт мөн амжилттай.

Windows GUI, DPI, Setup install/uninstall нь энэ орчинд ажиллуулж баталгаажуулаагүй.
`Build.bat` нь .NET Framework 4.8 дээр жинхэнэ System.Data.SQLite provider-той
CRUD/search/persistence тестүүдийг Windows дээр дахин ажиллуулна.
Шалгалтын тайлан: `VALIDATION.md`.

## Албан баримт бичиг

- https://www.nuget.org/packages/System.Data.SQLite/2.0.5
- https://www.nuget.org/packages/SourceGear.sqlite3/3.50.3
- https://jrsoftware.org/ishelp/topic_filessection.htm
- https://jrsoftware.org/ishelp/topic_setup_privilegesrequired.htm
- https://dotnet.microsoft.com/download/dotnet-framework/net48
