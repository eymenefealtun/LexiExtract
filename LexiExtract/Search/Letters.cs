namespace LexiExtract
{
    /// <summary>
    /// What a search has to know about the letters of each language. The keys are the names of the language classes.
    /// </summary>
    internal static class Letters
    {
        /// <summary>
        /// Letters with a mark that the language counts as letters of their own: "o" does not find "ö" in Turkish.
        /// Any other mark is an accent, which a search may leave out: "a" also finds "â".
        /// </summary>
        internal static readonly Dictionary<string, string> Own = new Dictionary<string, string>
        {
            [""] = "й ї ў ѓ ќ ӣ ӯ ड़ ढ़ ড় ঢ় য় ଡ଼ ଢ଼ ਖ਼ ਗ਼ ਜ਼ ਫ਼ ਲ਼ ਸ਼", // in every language that has them
            ["Azerbaijani"] = "ç ğ ı ö ş ü",
            ["Basque"] = "ñ",
            ["Belarusian"] = "ё",
            ["Bosnian"] = "č ć đ š ž",
            ["Croatian"] = "č ć đ š ž",
            ["Czech"] = "č ř š ž",
            ["Danish"] = "å ä æ ö ø",
            ["Esperanto"] = "ĉ ĝ ĥ ĵ ŝ ŭ",
            ["Estonian"] = "ä õ ö š ü ž",
            ["Filipino"] = "ñ",
            ["Finnish"] = "å ä ö",
            ["Galician"] = "ñ",
            ["German"] = "ä ö ü",
            ["Hungarian"] = "ö ő ü ű",
            ["Icelandic"] = "á æ ð é í ó ö ú ý",
            ["Igbo"] = "ị ṅ ọ ụ",
            ["Kabyle"] = "č ḍ ǧ ḥ ṛ ṣ ṭ ẓ",
            ["Kazakh"] = "ё",
            ["Kurdish"] = "ç ê î ş û",
            ["Kyrgyz"] = "ё",
            ["Latvian"] = "č ģ ķ ļ ņ ŗ š ž",
            ["Lithuanian"] = "č š ž",
            ["Maltese"] = "ċ ġ ħ ż",
            ["Mongolian"] = "ё",
            ["Norwegian"] = "å ä æ ö ø",
            ["Pashto"] = "\u0622 \u0626", // alef with madda, yeh with hamza
            ["Persian"] = "\u0622 \u0626",
            ["Polish"] = "ą ć ę ł ń ó ś ź ż",
            ["Romanian"] = "ă â î ș ț",
            ["Sindhi"] = "\u0622 \u0626",
            ["Slovak"] = "ä č ô š ž",
            ["Slovenian"] = "č ć đ š ž",
            ["Spanish"] = "ñ",
            ["Swedish"] = "å ä ö ø",
            ["Tajik"] = "ё",
            ["Tatar"] = "ё",
            ["Turkish"] = "ç ğ ı ö ş ü",
            ["Turkmen"] = "ä ç ň ö ş ü ý ž",
            ["Urdu"] = "\u0622 \u0626",
            ["Uyghur"] = "\u0626",
            ["Vietnamese"] = "ă â đ ê ô ơ ư",
            ["Yoruba"] = "ẹ ọ ṣ",
        };

        /// <summary>
        /// Unicode has no plain letter and mark for these, so they are given a mark here.
        /// </summary>
        internal static readonly Dictionary<int, (int Letter, int Mark)> Strokes = new Dictionary<int, (int, int)>
        {
            ['ø'] = ('o', 0x0338),
            ['ł'] = ('l', 0x0338),
            ['đ'] = ('d', 0x0338),
            ['ħ'] = ('h', 0x0338),
            ['ı'] = ('i', 0x0338),
        };

        /// <summary>
        /// The same letter under another code, from another keyboard, an older text or, in the Estonian list, by mistake.
        /// </summary>
        internal static readonly Dictionary<string, OrderedPairs> Same = new Dictionary<string, OrderedPairs>
        {
            [""] = new OrderedPairs
            {
                ["ς"] = "σ",
                ["ð"] = "đ", // their capitals look the same: Ð Đ
                ["\u0945\u0902"] = "\u0901", // Devanagari candra e with a dot looks the same as candrabindu
                ["\u00b5"] = "\u03bc", // the micro sign and mu
                ["ſ"] = "s",
                ["ﬀ"] = "ff",
                ["ﬁ"] = "fi",
                ["ﬂ"] = "fl",
                ["ﬃ"] = "ffi",
                ["ﬄ"] = "ffl",
                ["ﬅ"] = "st",
                ["ﬆ"] = "st",
                ["ĳ"] = "ij",
                ["ŀ"] = "l\u00b7",
                ["ŉ"] = "\u02bcn",
                ["ǆ"] = "dž",
                ["ǉ"] = "lj",
                ["ǌ"] = "nj",
                ["ᵈ"] = "d",
                ["ᵉ"] = "e",
                ["ʳ"] = "r",
                ["ˢ"] = "s",
                // Apostrophes and hyphens.
                ["\u2019"] = "'", ["\u2018"] = "'", ["\u02bc"] = "'", ["\u02bb"] = "'", ["\u02b9"] = "'",
                ["\u02be"] = "'", ["\u2032"] = "'", ["\u05f3"] = "'", ["`"] = "'", ["\u00b4"] = "'",
                ["\u2010"] = "-", ["\u2011"] = "-", ["\u2012"] = "-", ["\u2013"] = "-", ["\u2014"] = "-", ["\u05be"] = "-",
            },
            ["Arabic"] = new OrderedPairs { ["\u06a9"] = "\u0643", ["\u06cc"] = "\u064a" }, // Persian kaf and yeh
            ["Azerbaijani"] = new OrderedPairs { ["ә"] = "ə", ["ǝ"] = "ə" },
            ["Bengali"] = new OrderedPairs { ["ত্\u200d"] = "ৎ" },
            ["Dutch"] = new OrderedPairs { ["ij"] = "ĳ" },
            ["Estonian"] = new OrderedPairs { ["ð"] = "š", ["þ"] = "ž" },
            ["Hausa"] = new OrderedPairs { ["ƴ"] = "'y" },
            ["Kabyle"] = new OrderedPairs { ["ε"] = "ɛ", ["γ"] = "ɣ" },
            ["Khmer"] = new OrderedPairs { ["\u17d2\u178a"] = "\u17d2\u178f" }, // da and ta look alike under a letter
            ["Lao"] = new OrderedPairs { ["ຫນ"] = "ໜ", ["ຫມ"] = "ໝ" },
            ["Malayalam"] = new OrderedPairs
            {
                ["ണ്\u200d"] = "ൺ", ["ന്\u200d"] = "ൻ", ["ര്\u200d"] = "ർ", ["ല്\u200d"] = "ൽ", ["ള്\u200d"] = "ൾ",
                ["\u0d4c"] = "\u0d57",
            },
            ["Marathi"] = new OrderedPairs { ["र्\u200d"] = "ऱ्", ["अ\u0945"] = "\u0972" },
            ["Myanmar"] = new OrderedPairs
            {
                ["\u1025\u103a"] = "\u1009\u103a", ["\u1025\u1037\u103a"] = "\u1009\u1037\u103a",
                ["\u101e\u103c"] = "\u1029", ["\u1040"] = "\u101d",
            },
            ["Odia"] = new OrderedPairs { ["\u0b35"] = "\u0b71", ["\u0b4d\u0b2f"] = "\u0b4d\u0b5f" }, // wa, and ya under a letter
            ["Pashto"] = new OrderedPairs { ["\u0643"] = "\u06a9", ["\u0649"] = "\u06cc", ["\u06af"] = "\u06ab" }, // kaf, yeh, gaf
            ["Persian"] = new OrderedPairs { ["\u0643"] = "\u06a9", ["\u064a"] = "\u06cc", ["\u0649"] = "\u06cc" }, // Arabic kaf and yeh
            ["Romanian"] = new OrderedPairs { ["ş"] = "ș", ["ţ"] = "ț" },
            ["Sindhi"] = new OrderedPairs // kaf, yeh, heh
            {
                ["\u0643"] = "\u06aa", ["\u06cc"] = "\u064a", ["\u0649"] = "\u064a", ["\u06be"] = "\u0647", ["\u06c1"] = "\u0647",
            },
            ["Tamil"] = new OrderedPairs { ["ஶ்ரீ"] = "ஸ்ரீ" },
            ["Thai"] = new OrderedPairs { ["เเ"] = "แ", ["\u0e45"] = "\u0e32" },
            ["Urdu"] = new OrderedPairs
            {
                ["\u0643"] = "\u06a9", ["\u064a"] = "\u06cc", ["\u0649"] = "\u06cc", // kaf, yeh
                ["\u0647"] = "\u06c1", ["\u0629"] = "\u06c3", ["\u06c0"] = "\u06c2", ["\u06d3"] = "\u0626\u06d2", // heh, yeh with hamza
            },
            ["Uyghur"] = new OrderedPairs { ["\u06a9"] = "\u0643" },
            ["Yiddish"] = new OrderedPairs { ["\u05f0"] = "\u05d5\u05d5", ["\u05f1"] = "\u05d5\u05d9", ["\u05f2"] = "\u05d9\u05d9" }, // letter pairs
        };

        /// <summary>
        /// What else is found by typing a letter or a pair of letters, as long as accents are ignored.
        /// Some have a condition on what follows, written as in a regular expression.
        /// </summary>
        internal static readonly Dictionary<string, OrderedPairs> AlsoFinds = new Dictionary<string, OrderedPairs>
        {
            [""] = new OrderedPairs
            {
                ["ae"] = "æ",
                ["æ"] = "ae",
                ["oe"] = "œ",
                ["œ"] = "oe",
                ["ss"] = "ß",
                ["ll"] = "l\u00b7l",
                // In this order, so that WordIndex writes all three the same way.
                ["և"] = "եւ",
                ["եվ"] = "և",
                ["եւ"] = "և",
                // Hebrew final forms.
                ["\u05db"] = "\u05da", ["\u05de"] = "\u05dd", ["\u05e0"] = "\u05df", ["\u05e4"] = "\u05e3", ["\u05e6"] = "\u05e5",
                // Two ways to write a nasal vowel, in Devanagari and in Gurmukhi.
                ["\u0902"] = "\u0901",
                ["\u0a02"] = "\u0a70",
                ["\u0a70"] = "\u0a02",
            },
            ["Arabic"] = new OrderedPairs { ["\u0627"] = "\u0671", ["\u0647"] = "\u0629", ["\u064a"] = "\u0649" }, // alef, heh, yeh
            ["Bengali"] = new OrderedPairs { ["ত্"] = "ৎ", ["ৎ"] = "ত্(?![তথনবমযর])" },
            ["Danish"] = new OrderedPairs { ["æ"] = "ä", ["ø"] = "ö" },
            ["Hungarian"] = new OrderedPairs { ["ö"] = "ő", ["ü"] = "ű" },
            ["Japanese"] = new OrderedPairs(),
            ["Malayalam"] = new OrderedPairs { ["ണ്"] = "ൺ", ["ന്"] = "ൻ", ["ര്"] = "ർ", ["ല്"] = "ൽ", ["ള്"] = "ൾ" },
            ["Norwegian"] = new OrderedPairs { ["æ"] = "ä", ["ø"] = "ö" },
            ["Pashto"] = new OrderedPairs // two kinds of yeh look alike inside a word
            {
                ["\u064a"] = "\u06cc(?=" + Query.Letter + ")", ["\u06cc"] = "\u064a(?=" + Query.Letter + ")",
            },
            ["Russian"] = new OrderedPairs { ["ё"] = "е" }, // most texts, and most words in the list, have a plain е instead
            ["Swedish"] = new OrderedPairs { ["ä"] = "æ", ["ö"] = "ø" },
            ["Tamil"] = new OrderedPairs // au looks like e and lla
            {
                ["\u0bc6\u0bb3"] = "\u0bcc", ["\u0bcc"] = "\u0bc6\u0bb3(?![\u0bbe-\u0bcd])",
                ["\u0b92\u0bb3"] = "\u0b94", ["\u0b94"] = "\u0b92\u0bb3(?![\u0bbe-\u0bcd])",
            },
            ["Vietnamese"] = new OrderedPairs(),
        };

        static Letters()
        {
            // Ro comes last among the letters under a Khmer letter.
            for (char x = '\u1780'; x < '\u17a3'; x++)
                Same["Khmer"][$"\u17d2\u179a\u17d2{x}"] = $"\u17d2{x}\u17d2\u179a";

            // The vowel am of Lao and Thai, typed in two parts around the tone mark.
            foreach (string tone in new[] { "", "\u0ec8", "\u0ec9", "\u0eca", "\u0ecb" })
                Same["Lao"][$"\u0ecd{tone}\u0eb2"] = $"{tone}\u0eb3";
            foreach (string tone in new[] { "", "\u0e48", "\u0e49", "\u0e4a", "\u0e4b" })
                Same["Thai"][$"\u0e4d{tone}\u0e32"] = $"{tone}\u0e33";

            // Hiragana finds katakana, and the other way round.
            const int ToKatakana = 0x60;
            for (char x = '\u3041'; x < '\u3097'; x++)
                AlsoFinds["Japanese"][x.ToString()] = ((char)(x + ToKatakana)).ToString();
            for (char x = '\u3041'; x < '\u3097'; x++)
                AlsoFinds["Japanese"][((char)(x + ToKatakana)).ToString()] = x.ToString();

            // The tone mark of an open syllable has two accepted places: hòa and hoà.
            foreach (string vowels in new[] { "oa", "oe", "uy" })
            {
                foreach (char tone in "\u0300\u0301\u0303\u0309\u0323")
                {
                    string early = Unicode.Compose($"{vowels[0]}{tone}{vowels[1]}"), late = Unicode.Compose($"{vowels}{tone}");
                    AlsoFinds["Vietnamese"][early] = late;
                    AlsoFinds["Vietnamese"][late] = early;
                }
            }
        }
    }
}
