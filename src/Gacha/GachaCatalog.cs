using System;
using System.Collections.Generic;

namespace SilverPalace.Plugin;

public static class GachaCatalog
{

    private static readonly (string Zh, string Hant, string En, string Ja, string Ko)[] Entries =
    [
        ("灰姑娘", "灰姑娘", "Ashley", "シンデレラ", "신데렐라"),
        ("红蔷薇", "紅薔薇", "Red Rose", "レッドローズ", "레드 로즈"),
        ("馨西亚二世", "馨西亞二世", "Cynthia II", "シンシア2世", "신시아 2세"),
        ("侦探", "偵探", "Detective", "", "탐정"),
        ("库拉蒂", "庫拉蒂", "Gratia", "クラティ", "그라티아"),
        ("雷可司", "雷可司", "Rex", "レックス", "렉스"),
        ("摩戈", "摩戈", "Morgane", "モルガーヌ", "모르간"),
        ("汀思黎", "汀思黎", "Tinsley", "ティンズリー", "틴슬리"),
        ("阿芙", "阿芙", "Alf", "フウ", "알프"),
        ("尔阁", "爾閣", "Argos", "アーガス", "아르고스"),
        ("劳伦", "勞倫", "Lorin", "ローレン", "로린"),
        ("法索", "法索", "Firtho", "ファソ", "피르토"),
        ("边沁", "邊沁", "Bentham", "ベンサム", "벤담"),
        ("格林", "格林", "Grimm", "グリム", "그림"),
        ("古科", "古科", "Gucia", "グシア", "구시아"),
        ("咯噔队长", "咯噔隊長", "Captain Kaboom", "クランク隊長", ""),
        ("蓝舌", "藍舌", "Skink", "ブルータング", ""),
        ("考狄莱", "考狄萊", "Cordelia", "コーディリア", ""),
        ("梭闪", "梭閃", "Susan", "スーザン", ""),
        ("菲斯", "菲斯", "Feys", "フェイス", ""),
        ("石中流火之谜", "石中流火之謎", "The Burning Stone Mystery", "石中を流れる炎の謎", ""),
        ("隐秘齿轮之谜", "隱秘齒輪之謎", "The Unrecognised Gear Mystery", "隠された歯車の謎", ""),
        ("镜中你我之谜", "鏡中你我之謎", "The Doppelganger Mystery", "ドッペルゲンガーの謎", ""),
        ("条例之谜", "條例之謎", "The Ordinance Mystery", "秩序と罰の謎", ""),
        ("彼得潘之谜", "彼得潘之謎", "The Peter Pan Mystery", "ピーター・パンの謎", ""),
        ("骑士精神之谜", "騎士精神之謎", "The Chivalry Mystery", "騎士道精神の謎", ""),
        ("灰姑娘之谜", "灰姑娘之謎", "The Cinderella Mystery", "シンデレラの謎", ""),
        ("小红帽之谜", "小紅帽之謎", "The Little Red Riding Hood Mystery", "赤ずきんの謎", ""),
        ("海的女儿之谜", "海的女兒之謎", "The Little Mermaid Mystery", "人魚姫の謎", ""),
        ("血洗礼之谜", "血洗禮之謎", "The Bloodbath Mystery", "血の洗礼の謎", ""),
        ("爱与死之谜", "愛與死之謎", "The Love and Death Mystery", "愛と死の謎", ""),
        ("白雪公主之谜", "白雪公主之謎", "The Snow White Mystery", "白雪姫の謎", ""),
        ("午间梦之谜", "午間夢之謎", "The Daydream Mystery", "白昼夢の謎", ""),
        ("睡美人之谜", "睡美人之謎", "The Sleeping Beauty Mystery", "眠り姫の謎", ""),
        ("求知欲之谜", "求知欲之謎", "The Curiosity Mystery", "探求者の謎", ""),
        ("清明之谜", "清明之謎", "The Lucidity Mystery", "", ""),
        ("失窃白银之谜", "失竊白銀之謎", "The Stolen Silver Mystery", "", ""),
        ("猎人与猎物之谜", "獵人與獵物之謎", "The Hunted Hunter Mystery", "", ""),
        ("凋零紫罗兰之谜", "凋零紫羅蘭之謎", "The Withering Violets Mystery", "散りゆくスミレの謎", ""),
        ("破壳雏鸟之谜", "破殼雛鳥之謎", "The Hatching Fledgling Mystery", "雛鳥の孵化の謎", ""),
        ("心率之谜", "心率之謎", "The Heart Rate Mystery", "心拍数の謎", ""),
        ("形式主义之谜", "形式主義之謎", "The Formalism Mystery", "形式主義の謎", ""),
        ("狂野三重奏之谜", "狂野三重奏之謎", "The Wild Ones Mystery", "", ""),
        ("复苏之谜", "復蘇之謎", "The Resurrection Mystery", "", ""),
        ("无声雨之谜", "無聲雨之謎", "The Silent Rain Mystery", "音なき雨の謎", ""),
        ("生死相依之谜", "生死相依之謎", "The Entwined Fates Mystery", "", ""),
        ("记忆身影之谜", "記憶身影之謎", "The Remembered Figure Mystery", "", ""),
        ("降灵之谜", "降靈之謎", "The Conjuring Mystery", "死者降霊の謎", ""),
        ("事务所之谜", "事務所之謎", "The Office Mystery", "オフィスの謎", ""),
        ("机械造物之谜", "機械造物之謎", "The Mechanical Creations Mystery", "機巧の謎", ""),
        ("不朽皮囊之谜", "不朽皮囊之謎", "The Undying Flesh Mystery", "朽ちぬ肉体の謎", ""),
        ("辛劳工蜂之谜", "辛勞工蜂之謎", "The Toiling Bees Mystery", "", ""),
        ("异鳞漂泊之谜", "異鱗漂泊之謎", "The Scaled Sojourner Mystery", "さすらう異形の謎", ""),
        ("地下棺椁之谜", "地下棺槨之謎", "The Buried Coffin Mystery", "地下の棺の謎", ""),
        ("繁荣之谜", "繁榮之謎", "The Prosperity Mystery", "繁栄の輝きの謎", ""),
        ("思春期之谜", "思春期之謎", "The Adolescence Mystery", "思春期の謎", ""),
        ("昔日圣人之谜", "昔日聖人之謎", "The Bygone Saint Mystery", "昔日の聖人の謎", ""),
        ("高塔振翅之谜", "高塔振翅之謎", "The Wingbeats Among Towers Mystery", "", ""),
        ("觉醒仪式之谜", "覺醒儀式之謎", "The Rite of Awakening Mystery", "", ""),
        ("化烬之谜", "化燼之謎", "The Burned to Cinders Mystery", "", ""),
        ("象牙塔之谜", "象牙塔之謎", "The Ivory Tower Mystery", "象牙塔の謎", ""),
        ("伪成人之谜", "偽成人之謎", "The Would-Be Adult Mystery", "早熟な子どもの謎", ""),
        ("细密针脚之谜", "細密針腳之謎", "The Fine Stitches Mystery", "細かな針目の謎", ""),
        ("空壳铠甲之谜", "空殼鎧甲之謎", "The Empty Armour Mystery", "空っぽの鎧の謎", ""),
        ("思维殿堂之谜", "思維殿堂之謎", "The Mind Palace Mystery", "", ""),
        ("初始圣母之谜", "初始聖母之謎", "The Primordial Mother Mystery", "始まりの聖母の謎", ""),
        ("永恒之谜", "永恆之謎", "The Evermore Mystery", "", ""),
        ("假真心之谜", "假真心之謎", "The Duplicity Mystery", "偽心の謎", ""),
        ("闪光灯之谜", "閃光燈之謎", "The Flashbulb Mystery", "フラッシュの謎", ""),
        ("庆典饮品之谜", "慶典飲品之謎", "The Festival Drinks Mystery", "祝典珈琲の謎", ""),
        ("机智之谜", "機智之謎", "The Clever Tricks Mystery", "ちゃっかりの謎", ""),
        ("无魂者之谜", "無魂者之謎", "The Soulless Mystery", "魂なき者の謎", ""),
        ("狩猎之眼之谜", "狩獵之眼之謎", "The Hunting Eye Mystery", "狩りの眼の謎", ""),
        ("硬币之谜", "硬幣之謎", "The Coin Mystery", "", ""),
        ("尖啸之谜", "尖嘯之謎", "The Bellowing Mystery", "", ""),
        ("功勋之谜", "功勳之謎", "The Unsung Merit Mystery", "", ""),
        ("醇厚之谜", "醇厚之謎", "The Richness Mystery", "", ""),
        ("螯肢之谜", "螯肢之謎", "The Pincers Mystery", "", ""),
        ("重金之谜", "重金之謎", "The Sealed Fortune Mystery", "", ""),
        ("异类之谜", "異類之謎", "The Aberrant Mystery", "", ""),
        ("狂速之谜", "狂速之謎", "The Furious Speed Mystery", "", ""),
        ("断尾之谜", "斷尾之謎", "The Tailbreak Mystery", "", ""),
        ("守护之谜", "守護之謎", "The Protection Mystery", "", ""),
        ("婉歌之谜", "婉歌之謎", "The Soft Songs Mystery", "", ""),
        ("秘教之谜", "秘教之謎", "The Shadowed Cult Mystery", "", ""),
        ("铅弹之谜", "鉛彈之謎", "The Bullet Mystery", "", ""),
        ("刃风之谜", "刃風之謎", "The Blade Wind Mystery", "", ""),
        ("炮声之谜", "砲聲之謎", "The Cannon Fire Mystery", "", ""),
        ("糊涂之谜", "糊塗之謎", "The Fatuity Mystery", "", ""),
        ("馥郁之谜", "馥鬱之謎", "The Rich Fragrance Mystery", "", ""),
        ("宝匣之谜", "寶匣之謎", "The Treasure Casket Mystery", "", ""),
        ("清明之谜·异版", "清明之謎·異版", "The Lucidity Mystery (Alt)", "", ""),
        ("苦茶之谜", "苦茶之謎", "The Bitter Tea Mystery", "", ""),
        ("苦茶之谜·异版", "苦茶之謎·異版", "The Bitter Tea Mystery (Alt)", "", ""),
    ];

    private static readonly Dictionary<string, (string Hant, string En, string Ja, string Ko)> ByName =
        BuildIndex();

    private static Dictionary<string, (string, string, string, string)> BuildIndex()
    {
        var map = new Dictionary<string, (string, string, string, string)>(StringComparer.OrdinalIgnoreCase);
        foreach (var e in Entries)
        {
            map[e.Zh] = (e.Hant, e.En, e.Ja, e.Ko);
        }
        return map;
    }

    public static string Translate(string name, string lang)
    {
        if (string.IsNullOrWhiteSpace(name) || !ByName.TryGetValue(name.Trim(), out var row))
            return name;
        string code = (lang ?? "").Trim().ToLowerInvariant();
        return code switch
        {
            "zh-hant" or "zh-tw" or "zh-hk" => Pick(row.Hant, name),
            "en" => Pick(row.En, name),
            "ja" => Pick(row.Ja, name),
            "ko" => Pick(row.Ko, name),
            _ => name,
        };
    }

    private static string Pick(string candidate, string fallback)
        => string.IsNullOrWhiteSpace(candidate) ? fallback : candidate;

    private static readonly Dictionary<string, string> IconIds = new(StringComparer.Ordinal)
    {
        ["灰姑娘"] = "1501",
        ["红蔷薇"] = "1504",
        ["馨西亚二世"] = "1505",
        ["侦探"] = "1001",
        ["库拉蒂"] = "1502",
        ["雷可司"] = "1503",
        ["摩戈"] = "1507",
        ["汀思黎"] = "1509",
        ["阿芙"] = "1004",
        ["尔阁"] = "1007",
        ["劳伦"] = "1006",
        ["法索"] = "1003",
        ["边沁"] = "1008",
        ["格林"] = "1005",
        ["古科"] = "1016",
        ["咯噔队长"] = "1009",
        ["蓝舌"] = "1010",
        ["考狄莱"] = "1011",
        ["梭闪"] = "1013",
        ["菲斯"] = "1014",
    };

    public static string? IconId(string name)
        => !string.IsNullOrWhiteSpace(name) && IconIds.TryGetValue(name.Trim(), out string? id) ? id : null;

    private static readonly Dictionary<string, string> WeaponIconIds = new(StringComparer.Ordinal)
    {
        ["硬币之谜"] = "12031001",
        ["尖啸之谜"] = "12031002",
        ["功勋之谜"] = "12031003",
        ["醇厚之谜"] = "12032001",
        ["螯肢之谜"] = "12032002",
        ["重金之谜"] = "12032003",
        ["异类之谜"] = "12033001",
        ["狂速之谜"] = "12033002",
        ["断尾之谜"] = "12033003",
        ["守护之谜"] = "12034001",
        ["婉歌之谜"] = "12034002",
        ["秘教之谜"] = "12034003",
        ["铅弹之谜"] = "12035001",
        ["刃风之谜"] = "12035002",
        ["炮声之谜"] = "12035003",
        ["糊涂之谜"] = "12036001",
        ["馥郁之谜"] = "12036002",
        ["宝匣之谜"] = "12036003",
        ["求知欲之谜"] = "12041001",
        ["清明之谜"] = "12041002",
        ["清明之谜·异版"] = "12041003",
        ["失窃白银之谜"] = "12041005",
        ["凋零紫罗兰之谜"] = "12041008",
        ["破壳雏鸟之谜"] = "12041009",
        ["心率之谜"] = "12042001",
        ["形式主义之谜"] = "12042002",
        ["狂野三重奏之谜"] = "12042003",
        ["复苏之谜"] = "12042004",
        ["无声雨之谜"] = "12042005",
        ["生死相依之谜"] = "12042006",
        ["记忆身影之谜"] = "12042008",
        ["降灵之谜"] = "12042009",
        ["事务所之谜"] = "12043001",
        ["机械造物之谜"] = "12043002",
        ["不朽皮囊之谜"] = "12043003",
        ["辛劳工蜂之谜"] = "12043004",
        ["异鳞漂泊之谜"] = "12043005",
        ["地下棺椁之谜"] = "12043007",
        ["繁荣之谜"] = "12044001",
        ["思春期之谜"] = "12044002",
        ["昔日圣人之谜"] = "12044003",
        ["高塔振翅之谜"] = "12044005",
        ["觉醒仪式之谜"] = "12044006",
        ["化烬之谜"] = "12044008",
        ["象牙塔之谜"] = "12045001",
        ["伪成人之谜"] = "12045002",
        ["细密针脚之谜"] = "12045003",
        ["空壳铠甲之谜"] = "12045004",
        ["思维殿堂之谜"] = "12045005",
        ["永恒之谜"] = "12045007",
        ["假真心之谜"] = "12046001",
        ["闪光灯之谜"] = "12046002",
        ["庆典饮品之谜"] = "12046003",
        ["机智之谜"] = "12046004",
        ["无魂者之谜"] = "12046005",
        ["狩猎之眼之谜"] = "12046008",
        ["镜中你我之谜"] = "12051001",
        ["条例之谜"] = "12051002",
        ["彼得潘之谜"] = "12051003",
        ["骑士精神之谜"] = "12052001",
        ["灰姑娘之谜"] = "12052002",
        ["石中流火之谜"] = "12053001",
        ["小红帽之谜"] = "12053002",
        ["隐秘齿轮之谜"] = "12053003",
        ["海的女儿之谜"] = "12054001",
        ["血洗礼之谜"] = "12055001",
        ["爱与死之谜"] = "12055002",
        ["白雪公主之谜"] = "12055003",
        ["午间梦之谜"] = "12056001",
        ["睡美人之谜"] = "12056002",
    };

    public static string? WeaponIconId(string name)
        => !string.IsNullOrWhiteSpace(name) && WeaponIconIds.TryGetValue(name.Trim(), out string? id) ? id : null;

    public static string Canonical(string? lang)
    {
        string code = (lang ?? "").Trim().ToLowerInvariant();
        return code is "zh-hant" or "en" or "ja" or "ko" ? code : "zh-hans";
    }
}
