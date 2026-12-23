namespace AoC._2026._09._1
{
    [Flags]
    internal enum ConnectionDirection
    {
        None = 0x00,
        Top = 0x01,
        Right = 0x02,
        TopRight = 0x03,
        Bottom = 0x04,
        TopBottom = 0x05,
        BottomRight = 0x06,
        TopBottomRight = 0x07,
        Left = 0x08,
        TopLeft = 0x09,
        LeftRight = 0x0A,
        TopLeftRight = 0x0B,
        BottomLeft = 0x0C,
        TopBottomLeft = 0x0D,
        BottomLeftRight = 0x0E,
        All = 0x0F
    }
}
