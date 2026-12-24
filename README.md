# LexiExtract
![LexiExtract](https://raw.githubusercontent.com/eymenefealtun/LexiExtract/master/RepoResources/LexiExtractMainIcon.png)

[![NuGet](https://img.shields.io/nuget/v/LexiExtract.svg)](https://nuget.org/packages/LexiExtract) [![Nuget](https://img.shields.io/nuget/dt/LexiExtract.svg)](https://nuget.org/packages/LexiExtract)

**LexiExtract** is a .NET library that allows developers to retrieve millions of words for the requested language with just one line of code.
All the data is stored in [all-words-in-all-languages](https://github.com/eymenefealtun/all-words-in-all-languages) repository.

### Important Note:
Via this library, you are going to be sending a GET request to the [all-words-in-all-languages](https://github.com/eymenefealtun/all-words-in-all-languages).

---

### How to use?

LexiExtract can be installed using the Nuget package manager or the `dotnet` CLI.

```
dotnet add package LexiExtract 
```

---

### Example
```csharp
using LexiExtract;


string[] englishWords = new LexiExtract.Languages.English().GetAllWords();
string[] englishWordsAsync = await new LexiExtract.Languages.English().GetAllWordsAsync();

string randomWord = englishWords.GetRandomWord();
string[] randomWords = englishWords.GetRandomWords(10);

```
---

### Search
```csharp
using LexiExtract.Languages;


Turkish turkish = new Turkish();

string[] words = turkish.Search(startsWith: "ka", length: 5); // words with 5 letters that start with "ka"

words = turkish.Search(pattern: "k.t.p"); // kitap, kutup, kâtip... a dot is any one letter

words = turkish.Search(contains: "deniz", maxLength: 8); // a word has to fit everything that is given

words = await turkish.SearchAsync(endsWith: "lik", minLength: 5, maxLength: 6); // runs in the background

```
It follows the rules of each language:
* Capital letters make no difference.
* An accent can be left out: `a` also finds `â`. One that you type has to be there, unless no word fits. Use `ignoreAccents: false` to always compare accents.
* Letters of the alphabet of the language are not accented letters: `o` does not find `ö` in Turkish, but it does in French.
* Letters are counted as they are read: `हिन्दी` has 2.

Every list is in one script, so search in that one: Serbian is in Cyrillic, Chinese in simplified characters.

The first search downloads the list, and the next ones on the same object use it again.

---

### Check a word
```csharp
bool hasWord = turkish.HasWord("Kitap"); // true

hasWord = await turkish.HasWordAsync("kitapp"); // false

```
Letters are compared as in the search. Accents make no difference, unless you use `ignoreAccents: false`.

The first check prepares the list, which takes less than a second for most languages and about 3 seconds for the longest ones. After that you get the answer at once.

---

### Save the lists
Your program downloads its lists again every time it starts. With `UseCache` they are saved on the computer or server that runs it, and the next start reads them from there. Call it once, before you use a language:
```csharp
LexiExtractor.UseCache(); // saves the lists in ~/.cache/lexiextract (~ is your user folder)

LexiExtractor.UseCache("/data/words"); // or in a folder of your choice

```
* It is off unless you call it.
* A saved list is downloaded again only when it has changed. Without an internet connection the saved one is used.
* If a list cannot be saved, for example in a read-only folder, there is a warning in `System.Diagnostics.Trace` and everything else works as usual. To see it in a console program, add `Trace.Listeners.Add(new ConsoleTraceListener());`.
* Turkish takes about 7 MB, all languages together take about 260 MB.

---

### Available languages
[All words in all languages](https://github.com/eymenefealtun/all-words-in-all-languages) 

Every language is a class with its English name, written without spaces: `Turkish`, `HaitianCreole`, `ScotsGaelic`.

You can also get a language by its code:
```csharp
Language language = LexiExtractor.GetLanguage("tr"); // the same as new Turkish(), or null if there is no such language

Dictionary<string, string> codes = LexiExtractor.GetLanguageCodes(); // all codes and names: af Afrikaans, am Amharic, ar Arabic...

```
These are the codes of ISO 639 with two or three letters, such as `tr` and `tur`. `tr-TR` and `Turkish` work as well.

The word lists keep the license of the source they come from. See [NOTICE.md](https://github.com/eymenefealtun/all-words-in-all-languages/blob/main/NOTICE.md) before using a list in a product.

---

### How to contribute?
 1. [Fork](https://github.com/eymenefealtun/LexiExtract/fork) the repository.
 2. Make changes.
 3. Submit a pull request.
 
---

### How to support?
* [Buy me a coffee](https://www.buymeacoffee.com/altuneymenefe) 

