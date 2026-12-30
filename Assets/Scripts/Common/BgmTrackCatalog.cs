using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// BGM 曲目显示信息（歌名 / 来源）。
/// 键为 AudioClip.name（即 Resources/bgm 下的文件名，不含扩展名）。
/// 歌曲名 / 来源主要取自 MP3 内嵌标签（ubw 按文件名推断）；没有收录的会回退为“文件名 + 未知”。
/// 新增音乐时在此补充即可。
/// </summary>
public static class BgmTrackCatalog
{
    public readonly struct TrackInfo
    {
        public readonly string Title;
        public readonly string Source;

        public TrackInfo(string title, string source)
        {
            Title = title;
            Source = source;
        }
    }

    private static readonly Dictionary<string, TrackInfo> Entries =
        new Dictionary<string, TrackInfo>(StringComparer.OrdinalIgnoreCase)
    {
        // 登录
        { "dieriver", new TrackInfo("穿越冥河", "TFR : OST") },

        // TFR / TNO
        { "tfr1", new TrackInfo("烈焰升腾", "TFR : OST") },
        { "tfr2", new TrackInfo("且听龙吟", "TFR : OST") },
        { "tfr3", new TrackInfo("从正午到黎明", "TFR : OST") },
        { "tno1", new TrackInfo("趁手工具", "TNO : OST") },
        { "tno2", new TrackInfo("千禧黎明", "千禧黎明 : OST") },
        { "tno3", new TrackInfo("日升之屋", "TNO : OST") },

        // 游戏王 Master Duel
        { "n1", new TrackInfo("Duel Normal 01", "Yu-Gi-Oh! Master Duel : BGM") },
        { "n5", new TrackInfo("Duel Normal 05", "Yu-Gi-Oh! Master Duel : BGM") },
        { "n11", new TrackInfo("Duel Normal 11", "Yu-Gi-Oh! Master Duel : BGM") },
        { "k1", new TrackInfo("Duel Keycard 01", "Yu-Gi-Oh! Master Duel : BGM") },
        { "k5", new TrackInfo("Duel Keycard 05", "Yu-Gi-Oh! Master Duel : BGM") },
        { "k11", new TrackInfo("Duel Keycard 11", "Yu-Gi-Oh! Master Duel : BGM") },
        { "c1", new TrackInfo("Duel Climax 01", "Yu-Gi-Oh! Master Duel : BGM") },
        { "c5", new TrackInfo("Duel Climax 05", "Yu-Gi-Oh! Master Duel : BGM") },
        { "c11", new TrackInfo("Duel Climax 11", "Yu-Gi-Oh! Master Duel : BGM") },
        { "cdn1", new TrackInfo("Duelist Cup 01 · Normal", "Yu-Gi-Oh! Master Duel : BGM") },
        { "cdk1", new TrackInfo("Duelist Cup 01 · Keycard", "Yu-Gi-Oh! Master Duel : BGM") },
        { "cdc1", new TrackInfo("Duelist Cup 01 · Climax", "Yu-Gi-Oh! Master Duel : BGM") },

        // Galgame OST
        { "g1", new TrackInfo("寂しく暗い森で", "いろとりどりのセカイ : OST") },
        { "g2", new TrackInfo("蒼の彼方へ", "蒼の彼方のフォーリズム : OST") },
        { "g3", new TrackInfo("Execute you", "ヘンタイ・プリズン : OST") },

        // 百闻牌 OST
        { "bwp1", new TrackInfo("驚風起", "百闻牌 : OST") },
        { "bwp2", new TrackInfo("薄曇松籟", "百闻牌 : OST") },
        { "bpw3", new TrackInfo("万陣破", "百闻牌 : OST") },
        { "bgm2", new TrackInfo("妖怪音戯ノ国", "百闻牌 : OST") },
        { "bgm1", new TrackInfo("式神帳", "百闻牌 : OST") },

        // 主题曲
        { "ubw", new TrackInfo("Unlimited Blade Works", "Fate/stay night : UBW") },
    };

    public static TrackInfo Resolve(AudioClip clip)
    {
        if (clip == null) return new TrackInfo(string.Empty, string.Empty);
        if (Entries.TryGetValue(clip.name, out TrackInfo info)) return info;
        return new TrackInfo(clip.name, "未知");
    }
}
