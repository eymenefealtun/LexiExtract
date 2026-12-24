namespace LexiExtract
{
    /// <summary>
    /// What Unicode 16.0 says about letters and marks. Made from the unicodedata module of Python, not written by hand.
    /// </summary>
    internal static class UnicodeData
    {
        /// <summary>Each text starts with a mark. After it comes every letter that takes this mark, followed by both in one.</summary>
        internal static readonly string[] Composed =
        {
            "\u0300AÀEÈIÌOÒUÙaàeèiìoòuùÜǛüǜNǸnǹЕЀИЍеѐиѝĒḔēḕŌṐōṑWẀwẁÂẦâầĂẰăằÊỀêềÔỒôồƠỜơờƯỪưừYỲyỳἀἂἁἃἈἊἉἋἐἒἑἓἘἚἙἛἠἢἡἣἨἪἩἫἰἲἱἳ" +
                "ἸἺἹἻὀὂὁὃὈὊὉὋὐὒὑὓὙὛὠὢὡὣὨὪὩὫαὰεὲηὴιὶοὸυὺωὼΑᾺΕῈΗῊ\u1FBF\u1FCDϊῒΙῚ\u1FFE\u1FDDϋῢΥῪ\u00A8\u1FEDΟῸΩῺ",
            "\u0301AÁEÉIÍOÓUÚYÝaáeéiíoóuúyýCĆcćLĹlĺNŃnńRŔrŕSŚsśZŹzźÜǗüǘGǴgǵÅǺåǻÆǼæǽØǾøǿ\u00A8\u0385ΑΆΕΈΗΉΙΊΟΌΥΎΩΏϊΐαάεέηήιί" +
                "ϋΰοόυύωώϒϓГЃКЌгѓкќÇḈçḉĒḖēḗÏḮïḯKḰkḱMḾmḿÕṌõṍŌṒōṓPṔpṕŨṸũṹWẂwẃÂẤâấĂẮăắÊẾêếÔỐôốƠỚơớƯỨưứἀἄἁἅἈἌἉἍἐἔἑἕἘἜἙἝἠἤἡἥἨἬἩἭἰἴἱἵ" +
                "ἸἼἹἽὀὄὁὅὈὌὉὍὐὔὑὕὙὝὠὤὡὥὨὬὩὭ\u1FBF\u1FCE\u1FFE\u1FDE",
            "\u0302AÂEÊIÎOÔUÛaâeêiîoôuûCĈcĉGĜgĝHĤhĥJĴjĵSŜsŝWŴwŵYŶyŷZẐzẑẠẬạậẸỆẹệỌỘọộ",
            "\u0303AÃNÑOÕaãnñoõIĨiĩUŨuũVṼvṽÂẪâẫĂẴăẵEẼeẽÊỄêễÔỖôỗƠỠơỡƯỮưữYỸyỹ",
            "\u0304AĀaāEĒeēIĪiīOŌoōUŪuūÜǕüǖÄǞäǟȦǠȧǡÆǢæǣǪǬǫǭÖȪöȫÕȬõȭȮȰȯȱYȲyȳИӢиӣУӮуӯGḠgḡḶḸḷḹṚṜṛṝαᾱΑᾹιῑΙῙυῡΥῩ",
            "\u0306AĂaăEĔeĕGĞgğIĬiĭOŎoŏUŬuŭУЎИЙийуўЖӁжӂАӐаӑЕӖеӗȨḜȩḝẠẶạặαᾰΑᾸιῐΙῘυῠΥῨ",
            "\u0307CĊcċEĖeėGĠgġIİZŻzżAȦaȧOȮoȯBḂbḃDḊdḋFḞfḟHḢhḣMṀmṁNṄnṅPṖpṗRṘrṙSṠsṡŚṤśṥŠṦšṧṢṨṣṩTṪtṫWẆwẇXẊxẋYẎyẏſẛ" +
                "\U000105D2\U000105C9\U000105DA\U000105E4",
            "\u0308AÄEËIÏOÖUÜaäeëiïoöuüyÿYŸΙΪΥΫιϊυϋϒϔЕЁІЇеёіїАӒаӓӘӚәӛЖӜжӝЗӞзӟИӤиӥОӦоӧӨӪөӫЭӬэӭУӰуӱЧӴчӵЫӸыӹHḦhḧÕṎõṏŪṺūṻWẄwẅXẌ" +
                "xẍtẗ",
            "\u0309AẢaảÂẨâẩĂẲăẳEẺeẻÊỂêểIỈiỉOỎoỏÔỔôổƠỞơởUỦuủƯỬưửYỶyỷ",
            "\u030AAÅaåUŮuůwẘyẙ",
            "\u030BOŐoőUŰuűУӲуӳ",
            "\u030CCČcčDĎdďEĚeěLĽlľNŇnňRŘrřSŠsšTŤtťZŽzžAǍaǎIǏiǐOǑoǒUǓuǔÜǙüǚGǦgǧKǨkǩƷǮʒǯjǰHȞhȟ",
            "\u030FAȀaȁEȄeȅIȈiȉOȌoȍRȐrȑUȔuȕѴѶѵѷ",
            "\u0311AȂaȃEȆeȇIȊiȋOȎoȏRȒrȓUȖuȗ",
            "\u0313αἀΑἈεἐΕἘηἠΗἨιἰΙἸοὀΟὈυὐωὠΩὨρῤ",
            "\u0314αἁΑἉεἑΕἙηἡΗἩιἱΙἹοὁΟὉυὑΥὙωὡΩὩρῥΡῬ",
            "\u031BOƠoơUƯuư",
            "\u0323BḄbḅDḌdḍHḤhḥKḲkḳLḶlḷMṂmṃNṆnṇRṚrṛSṢsṣTṬtṭVṾvṿWẈwẉZẒzẓAẠaạEẸeẹIỊiịOỌoọƠỢơợUỤuụƯỰưựYỴyỵ",
            "\u0324UṲuṳ",
            "\u0325AḀaḁ",
            "\u0326SȘsșTȚtț",
            "\u0327CÇcçGĢgģKĶkķLĻlļNŅnņRŖrŗSŞsşTŢtţEȨeȩDḐdḑHḨhḩ",
            "\u0328AĄaąEĘeęIĮiįUŲuųOǪoǫ",
            "\u032DDḒdḓEḘeḙLḼlḽNṊnṋTṰtṱUṶuṷ",
            "\u032EHḪhḫ",
            "\u0330EḚeḛIḬiḭUṴuṵ",
            "\u0331BḆbḇDḎdḏKḴkḵLḺlḻNṈnṉRṞrṟTṮtṯZẔzẕhẖ",
            "\u0338\u2190\u219A\u2192\u219B\u2194\u21AE\u21D0\u21CD\u21D4\u21CE\u21D2\u21CF\u2203\u2204\u2208\u2209" +
                "\u220B\u220C\u2223\u2224\u2225\u2226\u223C\u2241\u2243\u2244\u2245\u2247\u2248\u2249\u003D\u2260\u2261\u2262" +
                "\u224D\u226D\u003C\u226E\u003E\u226F\u2264\u2270\u2265\u2271\u2272\u2274\u2273\u2275\u2276\u2278\u2277\u2279" +
                "\u227A\u2280\u227B\u2281\u2282\u2284\u2283\u2285\u2286\u2288\u2287\u2289\u22A2\u22AC\u22A8\u22AD\u22A9\u22AE" +
                "\u22AB\u22AF\u227C\u22E0\u227D\u22E1\u2291\u22E2\u2292\u22E3\u22B2\u22EA\u22B3\u22EB\u22B4\u22EC\u22B5\u22ED",
            "\u0342ἀἆἁἇἈἎἉἏἠἦἡἧἨἮἩἯἰἶἱἷἸἾἹἿὐὖὑὗὙὟὠὦὡὧὨὮὩὯαᾶ\u00A8\u1FC1ηῆ\u1FBF\u1FCFιῖϊῗ\u1FFE\u1FDFυῦϋῧωῶ",
            "\u0345ἀᾀἁᾁἂᾂἃᾃἄᾄἅᾅἆᾆἇᾇἈᾈἉᾉἊᾊἋᾋἌᾌἍᾍἎᾎἏᾏἠᾐἡᾑἢᾒἣᾓἤᾔἥᾕἦᾖἧᾗἨᾘἩᾙἪᾚἫᾛἬᾜἭᾝἮᾞἯᾟὠᾠὡᾡὢᾢὣᾣὤᾤὥᾥὦᾦὧᾧὨᾨὩᾩὪᾪὫᾫὬᾬὭᾭὮᾮὯᾯὰᾲαᾳάᾴᾶᾷ" +
                "ΑᾼὴῂηῃήῄῆῇΗῌὼῲωῳώῴῶῷΩῼ",
            "\u0653اآ",
            "\u0654اأوؤيئەۀہۂےۓ",
            "\u0655اإ",
            "\u093Cनऩरऱळऴ",
            "\u09BE\u09C7\u09CB",
            "\u09D7\u09C7\u09CC",
            "\u0B3E\u0B47\u0B4B",
            "\u0B56\u0B47\u0B48",
            "\u0B57\u0B47\u0B4C",
            "\u0BBE\u0BC6\u0BCA\u0BC7\u0BCB",
            "\u0BD7ஒஔ\u0BC6\u0BCC",
            "\u0C56\u0C46\u0C48",
            "\u0CC2\u0CC6\u0CCA",
            "\u0CD5\u0CBF\u0CC0\u0CC6\u0CC7\u0CCA\u0CCB",
            "\u0CD6\u0CC6\u0CC8",
            "\u0D3E\u0D46\u0D4A\u0D47\u0D4B",
            "\u0D57\u0D46\u0D4C",
            "\u0DCA\u0DD9\u0DDA\u0DDC\u0DDD",
            "\u0DCF\u0DD9\u0DDC",
            "\u0DDF\u0DD9\u0DDE",
            "\u102Eဥဦ",
            "\u1B35ᬅᬆᬇᬈᬉᬊᬋᬌᬍᬎᬑᬒ\u1B3A\u1B3B\u1B3C\u1B3D\u1B3E\u1B40\u1B3F\u1B41\u1B42\u1B43",
            "\u3099かがきぎくぐけげこごさざしじすずせぜそぞただちぢつづてでとどはばひびふぶへべほぼうゔゝゞカガキギクグケゲコゴサザシジスズセゼソゾタダチヂツヅテデトドハバヒビフブヘベホボウヴワヷヰヸヱヹヲヺヽヾ",
            "\u309Aはぱひぴふぷへぺほぽハパヒピフプヘペホポ",
            "\U000110BA\U00011099\U0001109A\U0001109B\U0001109C\U000110A5\U000110AB",
            "\U00011127\U00011131\U0001112E\U00011132\U0001112F",
            "\U0001133E\U00011347\U0001134B",
            "\U00011357\U00011347\U0001134C",
            "\U000113B8\U000113C2\U000113C7",
            "\U000113BB\U00011384\U00011385",
            "\U000113C2\U0001138B\U0001138E\U000113C2\U000113C5",
            "\U000113C9\U00011382\U00011383\U00011390\U00011391\U000113C2\U000113C8",
            "\U000114B0\U000114B9\U000114BC",
            "\U000114BA\U000114B9\U000114BB",
            "\U000114BD\U000114B9\U000114BE",
            "\U000115AF\U000115B8\U000115BA\U000115B9\U000115BB",
            "\U00011930\U00011935\U00011938",
            "\U0001611E\U0001611E\U00016121",
            "\U0001611F\U0001611E\U00016123\U00016129\U00016124\U00016121\U00016126\U00016122\U00016127",
            "\U00016120\U0001611E\U00016125\U00016121\U00016128",
            "\U00016129\U0001611E\U00016122",
            "\U00016D67\U00016D67\U00016D68\U00016D63\U00016D69\U00016D69\U00016D6A",
        };

        /// <summary>Letters that are always written as another one: the first of a row, and what each in the row turns into.</summary>
        internal static readonly (int First, string Letters)[] Replaced =
        {
            (0x0340, "\u0300\u0301"),
            (0x0343, "\u0313"),
            (0x0374, "ʹ"),
            (0x037E, "\u003B"),
            (0x0387, "\u00B7"),
            (0x1FBE, "ι"),
            (0x1FEF, "\u0060"),
            (0x1FFD, "\u00B4"),
            (0x2000, "\u2002\u2003"),
            (0x2126, "Ω"),
            (0x212A, "K"),
            (0x2329, "\u3008\u3009"),
            (0xF900, "\u8C48\u66F4\u8ECA\u8CC8\u6ED1\u4E32\u53E5\u9F9C\u9F9C\u5951\u91D1\u5587\u5948\u61F6\u7669\u7F85\u863F\u87BA" +
                "\u88F8\u908F\u6A02\u6D1B\u70D9\u73DE\u843D\u916A\u99F1\u4E82\u5375\u6B04\u721B\u862D\u9E1E\u5D50\u6FEB\u85CD" +
                "\u8964\u62C9\u81D8\u881F\u5ECA\u6717\u6D6A\u72FC\u90CE\u4F86\u51B7\u52DE\u64C4\u6AD3\u7210\u76E7\u8001\u8606" +
                "\u865C\u8DEF\u9732\u9B6F\u9DFA\u788C\u797F\u7DA0\u83C9\u9304\u9E7F\u8AD6\u58DF\u5F04\u7C60\u807E\u7262\u78CA" +
                "\u8CC2\u96F7\u58D8\u5C62\u6A13\u6DDA\u6F0F\u7D2F\u7E37\u964B\u52D2\u808B\u51DC\u51CC\u7A1C\u7DBE\u83F1\u9675" +
                "\u8B80\u62CF\u6A02\u8AFE\u4E39\u5BE7\u6012\u7387\u7570\u5317\u78FB\u4FBF\u5FA9\u4E0D\u6CCC\u6578\u7D22\u53C3" +
                "\u585E\u7701\u8449\u8AAA\u6BBA\u8FB0\u6C88\u62FE\u82E5\u63A0\u7565\u4EAE\u5169\u51C9\u6881\u7CE7\u826F\u8AD2" +
                "\u91CF\u52F5\u5442\u5973\u5EEC\u65C5\u6FFE\u792A\u95AD\u9A6A\u9E97\u9ECE\u529B\u66C6\u6B77\u8F62\u5E74\u6190" +
                "\u6200\u649A\u6F23\u7149\u7489\u79CA\u7DF4\u806F\u8F26\u84EE\u9023\u934A\u5217\u52A3\u54BD\u70C8\u88C2\u8AAA" +
                "\u5EC9\u5FF5\u637B\u6BAE\u7C3E\u7375\u4EE4\u56F9\u5BE7\u5DBA\u601C\u73B2\u7469\u7F9A\u8046\u9234\u96F6\u9748" +
                "\u9818\u4F8B\u79AE\u91B4\u96B8\u60E1\u4E86\u50DA\u5BEE\u5C3F\u6599\u6A02\u71CE\u7642\u84FC\u907C\u9F8D\u6688" +
                "\u962E\u5289\u677B\u67F3\u6D41\u6E9C\u7409\u7559\u786B\u7D10\u985E\u516D\u622E\u9678\u502B\u5D19\u6DEA\u8F2A" +
                "\u5F8B\u6144\u6817\u7387\u9686\u5229\u540F\u5C65\u6613\u674E\u68A8\u6CE5\u7406\u75E2\u7F79\u88CF\u88E1\u91CC" +
                "\u96E2\u533F\u6EBA\u541D\u71D0\u7498\u85FA\u96A3\u9C57\u9E9F\u6797\u6DCB\u81E8\u7ACB\u7B20\u7C92\u72C0\u7099" +
                "\u8B58\u4EC0\u8336\u523A\u5207\u5EA6\u62D3\u7CD6\u5B85\u6D1E\u66B4\u8F3B\u884C\u964D\u898B\u5ED3\u5140\u55C0"),
            (0xFA10, "\u585A"),
            (0xFA12, "\u6674"),
            (0xFA15, "\u51DE\u732A\u76CA\u793C\u795E\u7965\u798F\u9756\u7CBE\u7FBD"),
            (0xFA20, "\u8612"),
            (0xFA22, "\u8AF8"),
            (0xFA25, "\u9038\u90FD"),
            (0xFA2A, "\u98EF\u98FC\u9928\u9DB4\u90DE\u96B7\u4FAE\u50E7\u514D\u52C9\u52E4\u5351\u559D\u5606\u5668\u5840\u58A8\u5C64" +
                "\u5C6E\u6094\u6168\u618E\u61F2\u654F\u65E2\u6691\u6885\u6D77\u6E1A\u6F22\u716E\u722B\u7422\u7891\u793E\u7949" +
                "\u7948\u7950\u7956\u795D\u798D\u798E\u7A40\u7A81\u7BC0\u7DF4\u7E09\u7E41\u7F72\u8005\u81ED\u8279\u8279\u8457" +
                "\u8910\u8996\u8B01\u8B39\u8CD3\u8D08\u8FB6\u9038\u96E3\u97FF\u983B\u6075\U000242EE\u8218"),
            (0xFA70, "\u4E26\u51B5\u5168\u4F80\u5145\u5180\u52C7\u52FA\u559D\u5555\u5599\u55E2\u585A\u58B3\u5944\u5954\u5A62\u5B28" +
                "\u5ED2\u5ED9\u5F69\u5FAD\u60D8\u614E\u6108\u618E\u6160\u61F2\u6234\u63C4\u641C\u6452\u6556\u6674\u6717\u671B" +
                "\u6756\u6B79\u6BBA\u6D41\u6EDB\u6ECB\u6F22\u701E\u716E\u77A7\u7235\u72AF\u732A\u7471\u7506\u753B\u761D\u761F" +
                "\u76CA\u76DB\u76F4\u774A\u7740\u78CC\u7AB1\u7BC0\u7C7B\u7D5B\u7DF4\u7F3E\u8005\u8352\u83EF\u8779\u8941\u8986" +
                "\u8996\u8ABF\u8AF8\u8ACB\u8B01\u8AFE\u8AED\u8B39\u8B8A\u8D08\u8F38\u9072\u9199\u9276\u967C\u96E3\u9756\u97DB" +
                "\u97FF\u980B\u983B\u9B12\u9F9C\U0002284A\U00022844\U000233D5\u3B9D\u4018\u4039\U00025249\U00025CD0\U00027ED3" +
                "\u9F43\u9F8E"),
            (0x2F800, "\u4E3D\u4E38\u4E41\U00020122\u4F60\u4FAE\u4FBB\u5002\u507A\u5099\u50E7\u50CF\u349E\U0002063A\u514D\u5154\u5164" +
                "\u5177\U0002051C\u34B9\u5167\u518D\U0002054B\u5197\u51A4\u4ECC\u51AC\u51B5\U000291DF\u51F5\u5203\u34DF\u523B" +
                "\u5246\u5272\u5277\u3515\u52C7\u52C9\u52E4\u52FA\u5305\u5306\u5317\u5349\u5351\u535A\u5373\u537D\u537F\u537F" +
                "\u537F\U00020A2C\u7070\u53CA\u53DF\U00020B63\u53EB\u53F1\u5406\u549E\u5438\u5448\u5468\u54A2\u54F6\u5510\u5553" +
                "\u5563\u5584\u5584\u5599\u55AB\u55B3\u55C2\u5716\u5606\u5717\u5651\u5674\u5207\u58EE\u57CE\u57F4\u580D\u578B" +
                "\u5832\u5831\u58AC\U000214E4\u58F2\u58F7\u5906\u591A\u5922\u5962\U000216A8\U000216EA\u59EC\u5A1B\u5A27\u59D8" +
                "\u5A66\u36EE\u36FC\u5B08\u5B3E\u5B3E\U000219C8\u5BC3\u5BD8\u5BE7\u5BF3\U00021B18\u5BFF\u5C06\u5F53\u5C22\u3781" +
                "\u5C60\u5C6E\u5CC0\u5C8D\U00021DE4\u5D43\U00021DE6\u5D6E\u5D6B\u5D7C\u5DE1\u5DE2\u382F\u5DFD\u5E28\u5E3D\u5E69" +
                "\u3862\U00022183\u387C\u5EB0\u5EB3\u5EB6\u5ECA\U0002A392\u5EFE\U00022331\U00022331\u8201\u5F22\u5F22\u38C7" +
                "\U000232B8\U000261DA\u5F62\u5F6B\u38E3\u5F9A\u5FCD\u5FD7\u5FF9\u6081\u393A\u391C\u6094\U000226D4\u60C7\u6148" +
                "\u614C\u614E\u614C\u617A\u618E\u61B2\u61A4\u61AF\u61DE\u61F2\u61F6\u6210\u621B\u625D\u62B1\u62D4\u6350" +
                "\U00022B0C\u633D\u62FC\u6368\u6383\u63E4\U00022BF1\u6422\u63C5\u63A9\u3A2E\u6469\u647E\u649D\u6477\u3A6C\u654F" +
                "\u656C\U0002300A\u65E3\u66F8\u6649\u3B19\u6691\u3B08\u3AE4\u5192\u5195\u6700\u669C\u80AD\u43D9\u6717\u671B" +
                "\u6721\u675E\u6753\U000233C3\u3B49\u67FA\u6785\u6852\u6885\U0002346D\u688E\u681F\u6914\u3B9D\u6942\u69A3\u69EA" +
                "\u6AA8\U000236A3\u6ADB\u3C18\u6B21\U000238A7\u6B54\u3C4E\u6B72\u6B9F\u6BBA\u6BBB\U00023A8D\U00021D0B\U00023AFA" +
                "\u6C4E\U00023CBC\u6CBF\u6CCD\u6C67\u6D16\u6D3E\u6D77\u6D41\u6D69\u6D78\u6D85\U00023D1E\u6D34\u6E2F\u6E6E\u3D33" +
                "\u6ECB\u6EC7\U00023ED1\u6DF9\u6F6E\U00023F5E\U00023F8E\u6FC6\u7039\u701E\u701B\u3D96\u704A\u707D\u7077\u70AD" +
                "\U00020525\u7145\U00024263\u719C\U000243AB\u7228\u7235\u7250\U00024608\u7280\u7295\U00024735\U00024814\u737A" +
                "\u738B\u3EAC\u73A5\u3EB8\u3EB8\u7447\u745C\u7471\u7485\u74CA\u3F1B\u7524\U00024C36\u753E\U00024C92\u7570" +
                "\U0002219F\u7610\U00024FA1\U00024FB8\U00025044\u3FFC\u4008\u76F4\U000250F3\U000250F2\U00025119\U00025133\u771E" +
                "\u771F\u771F\u774A\u4039\u778B\u4046\u4096\U0002541D\u784E\u788C\u78CC\u40E3\U00025626\u7956\U0002569A" +
                "\U000256C5\u798F\u79EB\u412F\u7A40\u7A4A\u7A4F\U0002597C\U00025AA7\U00025AA7\u7AEE\u4202\U00025BAB\u7BC6\u7BC9" +
                "\u4227\U00025C80\u7CD2\u42A0\u7CE8\u7CE3\u7D00\U00025F86\u7D63\u4301\u7DC7\u7E02\u7E45\u4334\U00026228" +
                "\U00026247\u4359\U000262D9\u7F7A\U0002633E\u7F95\u7FFA\u8005\U000264DA\U00026523\u8060\U000265A8\u8070" +
                "\U0002335F\u43D5\u80B2\u8103\u440B\u813E\u5AB5\U000267A7\U000267B5\U00023393\U0002339C\u8201\u8204\u8F9E\u446B" +
                "\u8291\u828B\u829D\u52B3\u82B1\u82B3\u82BD\u82E6\U00026B3C\u82E5\u831D\u8363\u83AD\u8323\u83BD\u83E7\u8457" +
                "\u8353\u83CA\u83CC\u83DC\U00026C36\U00026D6B\U00026CD5\u452B\u84F1\u84F3\u8516\U000273CA\u8564\U00026F2C\u455D" +
                "\u4561\U00026FB1\U000270D2\u456B\u8650\u865C\u8667\u8669\u86A9\u8688\u870E\u86E2\u8779\u8728\u876B\u8786\u45D7" +
                "\u87E1\u8801\u45F9\u8860\u8863\U00027667\u88D7\u88DE\u4635\u88FA\u34BB\U000278AE\U00027966\u46BE\u46C7\u8AA0" +
                "\u8AED\u8B8A\u8C55\U00027CA8\u8CAB\u8CC1\u8D1B\u8D77\U00027F2F\U00020804\u8DCB\u8DBC\u8DF0\U000208DE\u8ED4" +
                "\u8F38\U000285D2\U000285ED\u9094\u90F1\u9111\U0002872E\u911B\u9238\u92D7\u92D8\u927C\u93F9\u9415\U00028BFA" +
                "\u958B\u4995\u95B7\U00028D77\u49E6\u96C3\u5DB2\u9723\U00029145\U0002921A\u4A6E\u4A76\u97E0\U0002940A\u4AB2" +
                "\U00029496\u980B\u980B\u9829\U000295B6\u98E2\u4B33\u9929\u99A7\u99C2\u99FE\u4BCE\U00029B30\u9B12\u9C40\u9CFD" +
                "\u4CCE\u4CED\u9D67\U0002A0CE\u4CF8\U0002A105\U0002A20E\U0002A291\u9EBB\u4D56\u9EF9\u9EFE\u9F05\u9F0F\u9F16" +
                "\u9F3B\U0002A600"),
        };

        /// <summary>Letters that are always written as several: the letter, then what it turns into.</summary>
        internal static readonly string[] Split =
        {
            "\u0344\u0308\u0301", "\u0958क\u093C", "\u0959ख\u093C", "\u095Aग\u093C", "\u095Bज\u093C",
            "\u095Cड\u093C", "\u095Dढ\u093C", "\u095Eफ\u093C", "\u095Fय\u093C", "\u09DCড\u09BC", "\u09DDঢ\u09BC",
            "\u09DFয\u09BC", "\u0A33ਲ\u0A3C", "\u0A36ਸ\u0A3C", "\u0A59ਖ\u0A3C", "\u0A5Aਗ\u0A3C", "\u0A5Bਜ\u0A3C",
            "\u0A5Eਫ\u0A3C", "\u0B5Cଡ\u0B3C", "\u0B5Dଢ\u0B3C", "\u0F43ག\u0FB7", "\u0F4Dཌ\u0FB7", "\u0F52ད\u0FB7",
            "\u0F57བ\u0FB7", "\u0F5Cཛ\u0FB7", "\u0F69ཀ\u0FB5", "\u0F73\u0F71\u0F72", "\u0F75\u0F71\u0F74",
            "\u0F76\u0FB2\u0F80", "\u0F78\u0FB3\u0F80", "\u0F81\u0F71\u0F80", "\u0F93\u0F92\u0FB7",
            "\u0F9D\u0F9C\u0FB7", "\u0FA2\u0FA1\u0FB7", "\u0FA7\u0FA6\u0FB7", "\u0FAC\u0FAB\u0FB7",
            "\u0FB9\u0F90\u0FB5", "\u1F71α\u0301", "\u1F73ε\u0301", "\u1F75η\u0301", "\u1F77ι\u0301",
            "\u1F79ο\u0301", "\u1F7Bυ\u0301", "\u1F7Dω\u0301", "\u1FBBΑ\u0301", "\u1FC9Ε\u0301", "\u1FCBΗ\u0301",
            "\u1FD3ι\u0308\u0301", "\u1FDBΙ\u0301", "\u1FE3υ\u0308\u0301", "\u1FEBΥ\u0301", "\u1FEE\u00A8\u0301",
            "\u1FF9Ο\u0301", "\u1FFBΩ\u0301", "\u212BA\u030A", "\u2ADC\u2ADD\u0338", "\uFB1Dי\u05B4",
            "\uFB1Fײ\u05B7", "\uFB2Aש\u05C1", "\uFB2Bש\u05C2", "\uFB2Cש\u05BC\u05C1", "\uFB2Dש\u05BC\u05C2",
            "\uFB2Eא\u05B7", "\uFB2Fא\u05B8", "\uFB30א\u05BC", "\uFB31ב\u05BC", "\uFB32ג\u05BC", "\uFB33ד\u05BC",
            "\uFB34ה\u05BC", "\uFB35ו\u05BC", "\uFB36ז\u05BC", "\uFB38ט\u05BC", "\uFB39י\u05BC", "\uFB3Aך\u05BC",
            "\uFB3Bכ\u05BC", "\uFB3Cל\u05BC", "\uFB3Eמ\u05BC", "\uFB40נ\u05BC", "\uFB41ס\u05BC", "\uFB43ף\u05BC",
            "\uFB44פ\u05BC", "\uFB46צ\u05BC", "\uFB47ק\u05BC", "\uFB48ר\u05BC", "\uFB49ש\u05BC", "\uFB4Aת\u05BC",
            "\uFB4Bו\u05B9", "\uFB4Cב\u05BF", "\uFB4Dכ\u05BF", "\uFB4Eפ\u05BF", "\U0001D15E\U0001D157\U0001D165",
            "\U0001D15F\U0001D158\U0001D165", "\U0001D160\U0001D158\U0001D165\U0001D16E",
            "\U0001D161\U0001D158\U0001D165\U0001D16F", "\U0001D162\U0001D158\U0001D165\U0001D170",
            "\U0001D163\U0001D158\U0001D165\U0001D171", "\U0001D164\U0001D158\U0001D165\U0001D172",
            "\U0001D1BB\U0001D1B9\U0001D165", "\U0001D1BC\U0001D1BA\U0001D165",
            "\U0001D1BD\U0001D1B9\U0001D165\U0001D16E", "\U0001D1BE\U0001D1BA\U0001D165\U0001D16E",
            "\U0001D1BF\U0001D1B9\U0001D165\U0001D16F", "\U0001D1C0\U0001D1BA\U0001D165\U0001D16F",
        };

        /// <summary>The first and the last of a row of marks, and their combining class: where they stand among the marks of one letter.</summary>
        internal static readonly int[] Classes =
        {
            0x0300, 0x0314, 230, 0x0315, 0x0315, 232, 0x0316, 0x0319, 220, 0x031A, 0x031A, 232, 0x031B, 0x031B, 216,
            0x031C, 0x0320, 220, 0x0321, 0x0322, 202, 0x0323, 0x0326, 220, 0x0327, 0x0328, 202, 0x0329, 0x0333, 220,
            0x0334, 0x0338, 1, 0x0339, 0x033C, 220, 0x033D, 0x0344, 230, 0x0345, 0x0345, 240, 0x0346, 0x0346, 230,
            0x0347, 0x0349, 220, 0x034A, 0x034C, 230, 0x034D, 0x034E, 220, 0x0350, 0x0352, 230, 0x0353, 0x0356, 220,
            0x0357, 0x0357, 230, 0x0358, 0x0358, 232, 0x0359, 0x035A, 220, 0x035B, 0x035B, 230, 0x035C, 0x035C, 233,
            0x035D, 0x035E, 234, 0x035F, 0x035F, 233, 0x0360, 0x0361, 234, 0x0362, 0x0362, 233, 0x0363, 0x036F, 230,
            0x0483, 0x0487, 230, 0x0591, 0x0591, 220, 0x0592, 0x0595, 230, 0x0596, 0x0596, 220, 0x0597, 0x0599, 230,
            0x059A, 0x059A, 222, 0x059B, 0x059B, 220, 0x059C, 0x05A1, 230, 0x05A2, 0x05A7, 220, 0x05A8, 0x05A9, 230,
            0x05AA, 0x05AA, 220, 0x05AB, 0x05AC, 230, 0x05AD, 0x05AD, 222, 0x05AE, 0x05AE, 228, 0x05AF, 0x05AF, 230,
            0x05B0, 0x05B0, 10, 0x05B1, 0x05B1, 11, 0x05B2, 0x05B2, 12, 0x05B3, 0x05B3, 13, 0x05B4, 0x05B4, 14,
            0x05B5, 0x05B5, 15, 0x05B6, 0x05B6, 16, 0x05B7, 0x05B7, 17, 0x05B8, 0x05B8, 18, 0x05B9, 0x05BA, 19,
            0x05BB, 0x05BB, 20, 0x05BC, 0x05BC, 21, 0x05BD, 0x05BD, 22, 0x05BF, 0x05BF, 23, 0x05C1, 0x05C1, 24,
            0x05C2, 0x05C2, 25, 0x05C4, 0x05C4, 230, 0x05C5, 0x05C5, 220, 0x05C7, 0x05C7, 18, 0x0610, 0x0617, 230,
            0x0618, 0x0618, 30, 0x0619, 0x0619, 31, 0x061A, 0x061A, 32, 0x064B, 0x064B, 27, 0x064C, 0x064C, 28,
            0x064D, 0x064D, 29, 0x064E, 0x064E, 30, 0x064F, 0x064F, 31, 0x0650, 0x0650, 32, 0x0651, 0x0651, 33,
            0x0652, 0x0652, 34, 0x0653, 0x0654, 230, 0x0655, 0x0656, 220, 0x0657, 0x065B, 230, 0x065C, 0x065C, 220,
            0x065D, 0x065E, 230, 0x065F, 0x065F, 220, 0x0670, 0x0670, 35, 0x06D6, 0x06DC, 230, 0x06DF, 0x06E2, 230,
            0x06E3, 0x06E3, 220, 0x06E4, 0x06E4, 230, 0x06E7, 0x06E8, 230, 0x06EA, 0x06EA, 220, 0x06EB, 0x06EC, 230,
            0x06ED, 0x06ED, 220, 0x0711, 0x0711, 36, 0x0730, 0x0730, 230, 0x0731, 0x0731, 220, 0x0732, 0x0733, 230,
            0x0734, 0x0734, 220, 0x0735, 0x0736, 230, 0x0737, 0x0739, 220, 0x073A, 0x073A, 230, 0x073B, 0x073C, 220,
            0x073D, 0x073D, 230, 0x073E, 0x073E, 220, 0x073F, 0x0741, 230, 0x0742, 0x0742, 220, 0x0743, 0x0743, 230,
            0x0744, 0x0744, 220, 0x0745, 0x0745, 230, 0x0746, 0x0746, 220, 0x0747, 0x0747, 230, 0x0748, 0x0748, 220,
            0x0749, 0x074A, 230, 0x07EB, 0x07F1, 230, 0x07F2, 0x07F2, 220, 0x07F3, 0x07F3, 230, 0x07FD, 0x07FD, 220,
            0x0816, 0x0819, 230, 0x081B, 0x0823, 230, 0x0825, 0x0827, 230, 0x0829, 0x082D, 230, 0x0859, 0x085B, 220,
            0x0897, 0x0898, 230, 0x0899, 0x089B, 220, 0x089C, 0x089F, 230, 0x08CA, 0x08CE, 230, 0x08CF, 0x08D3, 220,
            0x08D4, 0x08E1, 230, 0x08E3, 0x08E3, 220, 0x08E4, 0x08E5, 230, 0x08E6, 0x08E6, 220, 0x08E7, 0x08E8, 230,
            0x08E9, 0x08E9, 220, 0x08EA, 0x08EC, 230, 0x08ED, 0x08EF, 220, 0x08F0, 0x08F0, 27, 0x08F1, 0x08F1, 28,
            0x08F2, 0x08F2, 29, 0x08F3, 0x08F5, 230, 0x08F6, 0x08F6, 220, 0x08F7, 0x08F8, 230, 0x08F9, 0x08FA, 220,
            0x08FB, 0x08FF, 230, 0x093C, 0x093C, 7, 0x094D, 0x094D, 9, 0x0951, 0x0951, 230, 0x0952, 0x0952, 220,
            0x0953, 0x0954, 230, 0x09BC, 0x09BC, 7, 0x09CD, 0x09CD, 9, 0x09FE, 0x09FE, 230, 0x0A3C, 0x0A3C, 7,
            0x0A4D, 0x0A4D, 9, 0x0ABC, 0x0ABC, 7, 0x0ACD, 0x0ACD, 9, 0x0B3C, 0x0B3C, 7, 0x0B4D, 0x0B4D, 9,
            0x0BCD, 0x0BCD, 9, 0x0C3C, 0x0C3C, 7, 0x0C4D, 0x0C4D, 9, 0x0C55, 0x0C55, 84, 0x0C56, 0x0C56, 91,
            0x0CBC, 0x0CBC, 7, 0x0CCD, 0x0CCD, 9, 0x0D3B, 0x0D3C, 9, 0x0D4D, 0x0D4D, 9, 0x0DCA, 0x0DCA, 9,
            0x0E38, 0x0E39, 103, 0x0E3A, 0x0E3A, 9, 0x0E48, 0x0E4B, 107, 0x0EB8, 0x0EB9, 118, 0x0EBA, 0x0EBA, 9,
            0x0EC8, 0x0ECB, 122, 0x0F18, 0x0F19, 220, 0x0F35, 0x0F35, 220, 0x0F37, 0x0F37, 220, 0x0F39, 0x0F39, 216,
            0x0F71, 0x0F71, 129, 0x0F72, 0x0F72, 130, 0x0F74, 0x0F74, 132, 0x0F7A, 0x0F7D, 130, 0x0F80, 0x0F80, 130,
            0x0F82, 0x0F83, 230, 0x0F84, 0x0F84, 9, 0x0F86, 0x0F87, 230, 0x0FC6, 0x0FC6, 220, 0x1037, 0x1037, 7,
            0x1039, 0x103A, 9, 0x108D, 0x108D, 220, 0x135D, 0x135F, 230, 0x1714, 0x1715, 9, 0x1734, 0x1734, 9,
            0x17D2, 0x17D2, 9, 0x17DD, 0x17DD, 230, 0x18A9, 0x18A9, 228, 0x1939, 0x1939, 222, 0x193A, 0x193A, 230,
            0x193B, 0x193B, 220, 0x1A17, 0x1A17, 230, 0x1A18, 0x1A18, 220, 0x1A60, 0x1A60, 9, 0x1A75, 0x1A7C, 230,
            0x1A7F, 0x1A7F, 220, 0x1AB0, 0x1AB4, 230, 0x1AB5, 0x1ABA, 220, 0x1ABB, 0x1ABC, 230, 0x1ABD, 0x1ABD, 220,
            0x1ABF, 0x1AC0, 220, 0x1AC1, 0x1AC2, 230, 0x1AC3, 0x1AC4, 220, 0x1AC5, 0x1AC9, 230, 0x1ACA, 0x1ACA, 220,
            0x1ACB, 0x1ACE, 230, 0x1B34, 0x1B34, 7, 0x1B44, 0x1B44, 9, 0x1B6B, 0x1B6B, 230, 0x1B6C, 0x1B6C, 220,
            0x1B6D, 0x1B73, 230, 0x1BAA, 0x1BAB, 9, 0x1BE6, 0x1BE6, 7, 0x1BF2, 0x1BF3, 9, 0x1C37, 0x1C37, 7,
            0x1CD0, 0x1CD2, 230, 0x1CD4, 0x1CD4, 1, 0x1CD5, 0x1CD9, 220, 0x1CDA, 0x1CDB, 230, 0x1CDC, 0x1CDF, 220,
            0x1CE0, 0x1CE0, 230, 0x1CE2, 0x1CE8, 1, 0x1CED, 0x1CED, 220, 0x1CF4, 0x1CF4, 230, 0x1CF8, 0x1CF9, 230,
            0x1DC0, 0x1DC1, 230, 0x1DC2, 0x1DC2, 220, 0x1DC3, 0x1DC9, 230, 0x1DCA, 0x1DCA, 220, 0x1DCB, 0x1DCC, 230,
            0x1DCD, 0x1DCD, 234, 0x1DCE, 0x1DCE, 214, 0x1DCF, 0x1DCF, 220, 0x1DD0, 0x1DD0, 202, 0x1DD1, 0x1DF5, 230,
            0x1DF6, 0x1DF6, 232, 0x1DF7, 0x1DF8, 228, 0x1DF9, 0x1DF9, 220, 0x1DFA, 0x1DFA, 218, 0x1DFB, 0x1DFB, 230,
            0x1DFC, 0x1DFC, 233, 0x1DFD, 0x1DFD, 220, 0x1DFE, 0x1DFE, 230, 0x1DFF, 0x1DFF, 220, 0x20D0, 0x20D1, 230,
            0x20D2, 0x20D3, 1, 0x20D4, 0x20D7, 230, 0x20D8, 0x20DA, 1, 0x20DB, 0x20DC, 230, 0x20E1, 0x20E1, 230,
            0x20E5, 0x20E6, 1, 0x20E7, 0x20E7, 230, 0x20E8, 0x20E8, 220, 0x20E9, 0x20E9, 230, 0x20EA, 0x20EB, 1,
            0x20EC, 0x20EF, 220, 0x20F0, 0x20F0, 230, 0x2CEF, 0x2CF1, 230, 0x2D7F, 0x2D7F, 9, 0x2DE0, 0x2DFF, 230,
            0x302A, 0x302A, 218, 0x302B, 0x302B, 228, 0x302C, 0x302C, 232, 0x302D, 0x302D, 222, 0x302E, 0x302F, 224,
            0x3099, 0x309A, 8, 0xA66F, 0xA66F, 230, 0xA674, 0xA67D, 230, 0xA69E, 0xA69F, 230, 0xA6F0, 0xA6F1, 230,
            0xA806, 0xA806, 9, 0xA82C, 0xA82C, 9, 0xA8C4, 0xA8C4, 9, 0xA8E0, 0xA8F1, 230, 0xA92B, 0xA92D, 220,
            0xA953, 0xA953, 9, 0xA9B3, 0xA9B3, 7, 0xA9C0, 0xA9C0, 9, 0xAAB0, 0xAAB0, 230, 0xAAB2, 0xAAB3, 230,
            0xAAB4, 0xAAB4, 220, 0xAAB7, 0xAAB8, 230, 0xAABE, 0xAABF, 230, 0xAAC1, 0xAAC1, 230, 0xAAF6, 0xAAF6, 9,
            0xABED, 0xABED, 9, 0xFB1E, 0xFB1E, 26, 0xFE20, 0xFE26, 230, 0xFE27, 0xFE2D, 220, 0xFE2E, 0xFE2F, 230,
            0x101FD, 0x101FD, 220, 0x102E0, 0x102E0, 220, 0x10376, 0x1037A, 230, 0x10A0D, 0x10A0D, 220,
            0x10A0F, 0x10A0F, 230, 0x10A38, 0x10A38, 230, 0x10A39, 0x10A39, 1, 0x10A3A, 0x10A3A, 220,
            0x10A3F, 0x10A3F, 9, 0x10AE5, 0x10AE5, 230, 0x10AE6, 0x10AE6, 220, 0x10D24, 0x10D27, 230,
            0x10D69, 0x10D6D, 230, 0x10EAB, 0x10EAC, 230, 0x10EFD, 0x10EFF, 220, 0x10F46, 0x10F47, 220,
            0x10F48, 0x10F4A, 230, 0x10F4B, 0x10F4B, 220, 0x10F4C, 0x10F4C, 230, 0x10F4D, 0x10F50, 220,
            0x10F82, 0x10F82, 230, 0x10F83, 0x10F83, 220, 0x10F84, 0x10F84, 230, 0x10F85, 0x10F85, 220,
            0x11046, 0x11046, 9, 0x11070, 0x11070, 9, 0x1107F, 0x1107F, 9, 0x110B9, 0x110B9, 9, 0x110BA, 0x110BA, 7,
            0x11100, 0x11102, 230, 0x11133, 0x11134, 9, 0x11173, 0x11173, 7, 0x111C0, 0x111C0, 9,
            0x111CA, 0x111CA, 7, 0x11235, 0x11235, 9, 0x11236, 0x11236, 7, 0x112E9, 0x112E9, 7, 0x112EA, 0x112EA, 9,
            0x1133B, 0x1133C, 7, 0x1134D, 0x1134D, 9, 0x11366, 0x1136C, 230, 0x11370, 0x11374, 230,
            0x113CE, 0x113D0, 9, 0x11442, 0x11442, 9, 0x11446, 0x11446, 7, 0x1145E, 0x1145E, 230,
            0x114C2, 0x114C2, 9, 0x114C3, 0x114C3, 7, 0x115BF, 0x115BF, 9, 0x115C0, 0x115C0, 7, 0x1163F, 0x1163F, 9,
            0x116B6, 0x116B6, 9, 0x116B7, 0x116B7, 7, 0x1172B, 0x1172B, 9, 0x11839, 0x11839, 9, 0x1183A, 0x1183A, 7,
            0x1193D, 0x1193E, 9, 0x11943, 0x11943, 7, 0x119E0, 0x119E0, 9, 0x11A34, 0x11A34, 9, 0x11A47, 0x11A47, 9,
            0x11A99, 0x11A99, 9, 0x11C3F, 0x11C3F, 9, 0x11D42, 0x11D42, 7, 0x11D44, 0x11D45, 9, 0x11D97, 0x11D97, 9,
            0x11F41, 0x11F42, 9, 0x1612F, 0x1612F, 9, 0x16AF0, 0x16AF4, 1, 0x16B30, 0x16B36, 230,
            0x16FF0, 0x16FF1, 6, 0x1BC9E, 0x1BC9E, 1, 0x1D165, 0x1D166, 216, 0x1D167, 0x1D169, 1,
            0x1D16D, 0x1D16D, 226, 0x1D16E, 0x1D172, 216, 0x1D17B, 0x1D182, 220, 0x1D185, 0x1D189, 230,
            0x1D18A, 0x1D18B, 220, 0x1D1AA, 0x1D1AD, 230, 0x1D242, 0x1D244, 230, 0x1E000, 0x1E006, 230,
            0x1E008, 0x1E018, 230, 0x1E01B, 0x1E021, 230, 0x1E023, 0x1E024, 230, 0x1E026, 0x1E02A, 230,
            0x1E08F, 0x1E08F, 230, 0x1E130, 0x1E136, 230, 0x1E2AE, 0x1E2AE, 230, 0x1E2EC, 0x1E2EF, 230,
            0x1E4EC, 0x1E4ED, 232, 0x1E4EE, 0x1E4EE, 220, 0x1E4EF, 0x1E4EF, 230, 0x1E5EE, 0x1E5EE, 230,
            0x1E5EF, 0x1E5EF, 220, 0x1E8D0, 0x1E8D6, 220, 0x1E944, 0x1E949, 230, 0x1E94A, 0x1E94A, 7,
        };

        /// <summary>All marks up to U+30FF, as the first and the last of each row.</summary>
        internal const string Marks =
            "\u0300\u036F\u0483\u0489\u0591\u05BD\u05BF\u05BF\u05C1\u05C2\u05C4\u05C5\u05C7\u05C7\u0610\u061A\u064B\u065F" +
            "\u0670\u0670\u06D6\u06DC\u06DF\u06E4\u06E7\u06E8\u06EA\u06ED\u0711\u0711\u0730\u074A\u07A6\u07B0\u07EB\u07F3" +
            "\u07FD\u07FD\u0816\u0819\u081B\u0823\u0825\u0827\u0829\u082D\u0859\u085B\u0897\u089F\u08CA\u08E1\u08E3\u0903" +
            "\u093A\u093C\u093E\u094F\u0951\u0957\u0962\u0963\u0981\u0983\u09BC\u09BC\u09BE\u09C4\u09C7\u09C8\u09CB\u09CD" +
            "\u09D7\u09D7\u09E2\u09E3\u09FE\u09FE\u0A01\u0A03\u0A3C\u0A3C\u0A3E\u0A42\u0A47\u0A48\u0A4B\u0A4D\u0A51\u0A51" +
            "\u0A70\u0A71\u0A75\u0A75\u0A81\u0A83\u0ABC\u0ABC\u0ABE\u0AC5\u0AC7\u0AC9\u0ACB\u0ACD\u0AE2\u0AE3\u0AFA\u0AFF" +
            "\u0B01\u0B03\u0B3C\u0B3C\u0B3E\u0B44\u0B47\u0B48\u0B4B\u0B4D\u0B55\u0B57\u0B62\u0B63\u0B82\u0B82\u0BBE\u0BC2" +
            "\u0BC6\u0BC8\u0BCA\u0BCD\u0BD7\u0BD7\u0C00\u0C04\u0C3C\u0C3C\u0C3E\u0C44\u0C46\u0C48\u0C4A\u0C4D\u0C55\u0C56" +
            "\u0C62\u0C63\u0C81\u0C83\u0CBC\u0CBC\u0CBE\u0CC4\u0CC6\u0CC8\u0CCA\u0CCD\u0CD5\u0CD6\u0CE2\u0CE3\u0CF3\u0CF3" +
            "\u0D00\u0D03\u0D3B\u0D3C\u0D3E\u0D44\u0D46\u0D48\u0D4A\u0D4D\u0D57\u0D57\u0D62\u0D63\u0D81\u0D83\u0DCA\u0DCA" +
            "\u0DCF\u0DD4\u0DD6\u0DD6\u0DD8\u0DDF\u0DF2\u0DF3\u0E31\u0E31\u0E34\u0E3A\u0E47\u0E4E\u0EB1\u0EB1\u0EB4\u0EBC" +
            "\u0EC8\u0ECE\u0F18\u0F19\u0F35\u0F35\u0F37\u0F37\u0F39\u0F39\u0F3E\u0F3F\u0F71\u0F84\u0F86\u0F87\u0F8D\u0F97" +
            "\u0F99\u0FBC\u0FC6\u0FC6\u102B\u103E\u1056\u1059\u105E\u1060\u1062\u1064\u1067\u106D\u1071\u1074\u1082\u108D" +
            "\u108F\u108F\u109A\u109D\u135D\u135F\u1712\u1715\u1732\u1734\u1752\u1753\u1772\u1773\u17B4\u17D3\u17DD\u17DD" +
            "\u180B\u180D\u180F\u180F\u1885\u1886\u18A9\u18A9\u1920\u192B\u1930\u193B\u1A17\u1A1B\u1A55\u1A5E\u1A60\u1A7C" +
            "\u1A7F\u1A7F\u1AB0\u1ACE\u1B00\u1B04\u1B34\u1B44\u1B6B\u1B73\u1B80\u1B82\u1BA1\u1BAD\u1BE6\u1BF3\u1C24\u1C37" +
            "\u1CD0\u1CD2\u1CD4\u1CE8\u1CED\u1CED\u1CF4\u1CF4\u1CF7\u1CF9\u1DC0\u1DFF\u20D0\u20F0\u2CEF\u2CF1\u2D7F\u2D7F" +
            "\u2DE0\u2DFF\u302A\u302F\u3099\u309A";
    }
}
