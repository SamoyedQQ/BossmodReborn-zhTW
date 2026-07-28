namespace BossMod;

public enum ReplayLogFormat
{
    [PropertyDisplay("壓縮二進位")]
    BinaryCompressed,

    [PropertyDisplay("原始二進位")]
    BinaryUncompressed,

    [PropertyDisplay("精簡文字")]
    TextCondensed,

    [PropertyDisplay("詳細文字")]
    TextVerbose,
}

public static class ReplayLogFormatMagic
{
    public static readonly FourCC CompressedBinary = new("BLCB"u8); // bossmod log compressed brotli
    public static readonly FourCC RawBinary = new("BLOG"u8); // bossmod log
}
