namespace HallwayMonitor.Api.Features.Monitor;

/// <summary>
/// Zero-allocation sprite map for Norwegian characters.
/// Each character is 5 rows tall and between 1-5 columns wide.
/// Sprites are stored as packed bytes where each bit represents a pixel.
/// </summary>
internal static class CharacterSprites
{
    public const int Height = 5;

    /// <summary>
    /// Gets the sprite data for a character.
    /// </summary>
    /// <param name="character">The character to look up (case-insensitive for letters).</param>
    /// <param name="width">The width of the sprite in columns.</param>
    /// <returns>A span of 5 bytes, one per row, with bits representing pixels from left to right.</returns>
    public static ReadOnlySpan<byte> GetSprite(char character, out int width)
    {
        return character switch
        {
            'A' or 'a' => WithWidth(SpriteA, out width, 5),
            'B' or 'b' => WithWidth(SpriteB, out width, 4),
            'C' or 'c' => WithWidth(SpriteC, out width, 4),
            'D' or 'd' => WithWidth(SpriteD, out width, 4),
            'E' or 'e' => WithWidth(SpriteE, out width, 4),
            'F' or 'f' => WithWidth(SpriteF, out width, 4),
            'G' or 'g' => WithWidth(SpriteG, out width, 4),
            'H' or 'h' => WithWidth(SpriteH, out width, 5),
            'I' or 'i' => WithWidth(SpriteI, out width, 3),
            'J' or 'j' => WithWidth(SpriteJ, out width, 4),
            'K' or 'k' => WithWidth(SpriteK, out width, 4),
            'L' or 'l' => WithWidth(SpriteL, out width, 4),
            'M' or 'm' => WithWidth(SpriteM, out width, 5),
            'N' or 'n' => WithWidth(SpriteN, out width, 5),
            'O' or 'o' => WithWidth(SpriteO, out width, 4),
            'P' or 'p' => WithWidth(SpriteP, out width, 4),
            'Q' or 'q' => WithWidth(SpriteQ, out width, 4),
            'R' or 'r' => WithWidth(SpriteR, out width, 4),
            'S' or 's' => WithWidth(SpriteS, out width, 4),
            'T' or 't' => WithWidth(SpriteT, out width, 5),
            'U' or 'u' => WithWidth(SpriteU, out width, 4),
            'V' or 'v' => WithWidth(SpriteV, out width, 5),
            'W' or 'w' => WithWidth(SpriteW, out width, 5),
            'X' or 'x' => WithWidth(SpriteX, out width, 5),
            'Y' or 'y' => WithWidth(SpriteY, out width, 5),
            'Z' or 'z' => WithWidth(SpriteZ, out width, 4),
            'Æ' or 'æ' => WithWidth(SpriteAe, out width, 5),
            'Ø' or 'ø' => WithWidth(SpriteOSlash, out width, 4),
            'Å' or 'å' => WithWidth(SpriteARing, out width, 5),
            '0' => WithWidth(Sprite0, out width, 4),
            '1' => WithWidth(Sprite1, out width, 3),
            '2' => WithWidth(Sprite2, out width, 4),
            '3' => WithWidth(Sprite3, out width, 4),
            '4' => WithWidth(Sprite4, out width, 4),
            '5' => WithWidth(Sprite5, out width, 4),
            '6' => WithWidth(Sprite6, out width, 4),
            '7' => WithWidth(Sprite7, out width, 4),
            '8' => WithWidth(Sprite8, out width, 4),
            '9' => WithWidth(Sprite9, out width, 4),
            ' ' => WithWidth(SpriteSpace, out width, 2),
            '.' => WithWidth(SpritePeriod, out width, 1),
            ',' => WithWidth(SpriteComma, out width, 2),
            ':' => WithWidth(SpriteColon, out width, 1),
            '-' => WithWidth(SpriteDash, out width, 3),
            '!' => WithWidth(SpriteExclamation, out width, 1),
            '?' => WithWidth(SpriteQuestion, out width, 4),
            _ => WithWidth(SpriteUnknown, out width, 3),
        };
    }

    /// <summary>
    /// Checks if a specific pixel is set in a sprite row.
    /// </summary>
    /// <param name="rowData">The byte representing one row of the sprite.</param>
    /// <param name="column">The column index (0-based, from left).</param>
    /// <returns>True if the pixel is set.</returns>
    public static bool IsPixelSet(byte rowData, int column) => (rowData & (0x80 >> column)) != 0;

    private static ReadOnlySpan<byte> WithWidth(ReadOnlySpan<byte> sprite, out int width, int w)
    {
        width = w;
        return sprite;
    }

    // Letters A-Z (5 rows each, bits packed from MSB = leftmost pixel)
    // Width 5: .####. = 0b01111000 = 0x78
    
    // A (width 5)
    // .###.  = 0b01110000 = 0x70
    // #...#  = 0b10001000 = 0x88
    // #####  = 0b11111000 = 0xF8
    // #...#  = 0b10001000 = 0x88
    // #...#  = 0b10001000 = 0x88
    private static ReadOnlySpan<byte> SpriteA => [0x70, 0x88, 0xF8, 0x88, 0x88];

    // B (width 4)
    // ###.  = 0b11100000 = 0xE0
    // #..#  = 0b10010000 = 0x90
    // ###.  = 0b11100000 = 0xE0
    // #..#  = 0b10010000 = 0x90
    // ###.  = 0b11100000 = 0xE0
    private static ReadOnlySpan<byte> SpriteB => [0xE0, 0x90, 0xE0, 0x90, 0xE0];

    // C (width 4)
    // .###  = 0b01110000 = 0x70
    // #...  = 0b10000000 = 0x80
    // #...  = 0b10000000 = 0x80
    // #...  = 0b10000000 = 0x80
    // .###  = 0b01110000 = 0x70
    private static ReadOnlySpan<byte> SpriteC => [0x70, 0x80, 0x80, 0x80, 0x70];

    // D (width 4)
    // ###.  = 0b11100000 = 0xE0
    // #..#  = 0b10010000 = 0x90
    // #..#  = 0b10010000 = 0x90
    // #..#  = 0b10010000 = 0x90
    // ###.  = 0b11100000 = 0xE0
    private static ReadOnlySpan<byte> SpriteD => [0xE0, 0x90, 0x90, 0x90, 0xE0];

    // E (width 4)
    // ####  = 0b11110000 = 0xF0
    // #...  = 0b10000000 = 0x80
    // ###.  = 0b11100000 = 0xE0
    // #...  = 0b10000000 = 0x80
    // ####  = 0b11110000 = 0xF0
    private static ReadOnlySpan<byte> SpriteE => [0xF0, 0x80, 0xE0, 0x80, 0xF0];

    // F (width 4)
    // ####  = 0b11110000 = 0xF0
    // #...  = 0b10000000 = 0x80
    // ###.  = 0b11100000 = 0xE0
    // #...  = 0b10000000 = 0x80
    // #...  = 0b10000000 = 0x80
    private static ReadOnlySpan<byte> SpriteF => [0xF0, 0x80, 0xE0, 0x80, 0x80];

    // G (width 4)
    // .###  = 0b01110000 = 0x70
    // #...  = 0b10000000 = 0x80
    // #.##  = 0b10110000 = 0xB0
    // #..#  = 0b10010000 = 0x90
    // .###  = 0b01110000 = 0x70
    private static ReadOnlySpan<byte> SpriteG => [0x70, 0x80, 0xB0, 0x90, 0x70];

    // H (width 5)
    // #...#  = 0b10001000 = 0x88
    // #...#  = 0b10001000 = 0x88
    // #####  = 0b11111000 = 0xF8
    // #...#  = 0b10001000 = 0x88
    // #...#  = 0b10001000 = 0x88
    private static ReadOnlySpan<byte> SpriteH => [0x88, 0x88, 0xF8, 0x88, 0x88];

    // I (width 3)
    // ###  = 0b11100000 = 0xE0
    // .#.  = 0b01000000 = 0x40
    // .#.  = 0b01000000 = 0x40
    // .#.  = 0b01000000 = 0x40
    // ###  = 0b11100000 = 0xE0
    private static ReadOnlySpan<byte> SpriteI => [0xE0, 0x40, 0x40, 0x40, 0xE0];

    // J (width 4)
    // ..##  = 0b00110000 = 0x30
    // ...#  = 0b00010000 = 0x10
    // ...#  = 0b00010000 = 0x10
    // #..#  = 0b10010000 = 0x90
    // .##.  = 0b01100000 = 0x60
    private static ReadOnlySpan<byte> SpriteJ => [0x30, 0x10, 0x10, 0x90, 0x60];

    // K (width 4)
    // #..#  = 0b10010000 = 0x90
    // #.#.  = 0b10100000 = 0xA0
    // ##..  = 0b11000000 = 0xC0
    // #.#.  = 0b10100000 = 0xA0
    // #..#  = 0b10010000 = 0x90
    private static ReadOnlySpan<byte> SpriteK => [0x90, 0xA0, 0xC0, 0xA0, 0x90];

    // L (width 4)
    // #...  = 0b10000000 = 0x80
    // #...  = 0b10000000 = 0x80
    // #...  = 0b10000000 = 0x80
    // #...  = 0b10000000 = 0x80
    // ####  = 0b11110000 = 0xF0
    private static ReadOnlySpan<byte> SpriteL => [0x80, 0x80, 0x80, 0x80, 0xF0];

    // M (width 5)
    // #...#  = 0b10001000 = 0x88
    // ##.##  = 0b11011000 = 0xD8
    // #.#.#  = 0b10101000 = 0xA8
    // #...#  = 0b10001000 = 0x88
    // #...#  = 0b10001000 = 0x88
    private static ReadOnlySpan<byte> SpriteM => [0x88, 0xD8, 0xA8, 0x88, 0x88];

    // N (width 5)
    // #...#  = 0b10001000 = 0x88
    // ##..#  = 0b11001000 = 0xC8
    // #.#.#  = 0b10101000 = 0xA8
    // #..##  = 0b10011000 = 0x98
    // #...#  = 0b10001000 = 0x88
    private static ReadOnlySpan<byte> SpriteN => [0x88, 0xC8, 0xA8, 0x98, 0x88];

    // O (width 4)
    // .##.  = 0b01100000 = 0x60
    // #..#  = 0b10010000 = 0x90
    // #..#  = 0b10010000 = 0x90
    // #..#  = 0b10010000 = 0x90
    // .##.  = 0b01100000 = 0x60
    private static ReadOnlySpan<byte> SpriteO => [0x60, 0x90, 0x90, 0x90, 0x60];

    // P (width 4)
    // ###.  = 0b11100000 = 0xE0
    // #..#  = 0b10010000 = 0x90
    // ###.  = 0b11100000 = 0xE0
    // #...  = 0b10000000 = 0x80
    // #...  = 0b10000000 = 0x80
    private static ReadOnlySpan<byte> SpriteP => [0xE0, 0x90, 0xE0, 0x80, 0x80];

    // Q (width 4)
    // .##.  = 0b01100000 = 0x60
    // #..#  = 0b10010000 = 0x90
    // #..#  = 0b10010000 = 0x90
    // #.#.  = 0b10100000 = 0xA0
    // .#.#  = 0b01010000 = 0x50
    private static ReadOnlySpan<byte> SpriteQ => [0x60, 0x90, 0x90, 0xA0, 0x50];

    // R (width 4)
    // ###.  = 0b11100000 = 0xE0
    // #..#  = 0b10010000 = 0x90
    // ###.  = 0b11100000 = 0xE0
    // #.#.  = 0b10100000 = 0xA0
    // #..#  = 0b10010000 = 0x90
    private static ReadOnlySpan<byte> SpriteR => [0xE0, 0x90, 0xE0, 0xA0, 0x90];

    // S (width 4)
    // .###  = 0b01110000 = 0x70
    // #...  = 0b10000000 = 0x80
    // .##.  = 0b01100000 = 0x60
    // ...#  = 0b00010000 = 0x10
    // ###.  = 0b11100000 = 0xE0
    private static ReadOnlySpan<byte> SpriteS => [0x70, 0x80, 0x60, 0x10, 0xE0];

    // T (width 5)
    // #####  = 0b11111000 = 0xF8
    // ..#..  = 0b00100000 = 0x20
    // ..#..  = 0b00100000 = 0x20
    // ..#..  = 0b00100000 = 0x20
    // ..#..  = 0b00100000 = 0x20
    private static ReadOnlySpan<byte> SpriteT => [0xF8, 0x20, 0x20, 0x20, 0x20];

    // U (width 4)
    // #..#  = 0b10010000 = 0x90
    // #..#  = 0b10010000 = 0x90
    // #..#  = 0b10010000 = 0x90
    // #..#  = 0b10010000 = 0x90
    // .##.  = 0b01100000 = 0x60
    private static ReadOnlySpan<byte> SpriteU => [0x90, 0x90, 0x90, 0x90, 0x60];

    // V (width 5)
    // #...#  = 0b10001000 = 0x88
    // #...#  = 0b10001000 = 0x88
    // #...#  = 0b10001000 = 0x88
    // .#.#.  = 0b01010000 = 0x50
    // ..#..  = 0b00100000 = 0x20
    private static ReadOnlySpan<byte> SpriteV => [0x88, 0x88, 0x88, 0x50, 0x20];

    // W (width 5)
    // #...#  = 0b10001000 = 0x88
    // #...#  = 0b10001000 = 0x88
    // #.#.#  = 0b10101000 = 0xA8
    // ##.##  = 0b11011000 = 0xD8
    // #...#  = 0b10001000 = 0x88
    private static ReadOnlySpan<byte> SpriteW => [0x88, 0x88, 0xA8, 0xD8, 0x88];

    // X (width 5)
    // #...#  = 0b10001000 = 0x88
    // .#.#.  = 0b01010000 = 0x50
    // ..#..  = 0b00100000 = 0x20
    // .#.#.  = 0b01010000 = 0x50
    // #...#  = 0b10001000 = 0x88
    private static ReadOnlySpan<byte> SpriteX => [0x88, 0x50, 0x20, 0x50, 0x88];

    // Y (width 5)
    // #...#  = 0b10001000 = 0x88
    // .#.#.  = 0b01010000 = 0x50
    // ..#..  = 0b00100000 = 0x20
    // ..#..  = 0b00100000 = 0x20
    // ..#..  = 0b00100000 = 0x20
    private static ReadOnlySpan<byte> SpriteY => [0x88, 0x50, 0x20, 0x20, 0x20];

    // Z (width 4)
    // ####  = 0b11110000 = 0xF0
    // ...#  = 0b00010000 = 0x10
    // .##.  = 0b01100000 = 0x60
    // #...  = 0b10000000 = 0x80
    // ####  = 0b11110000 = 0xF0
    private static ReadOnlySpan<byte> SpriteZ => [0xF0, 0x10, 0x60, 0x80, 0xF0];

    // Norwegian special characters

    // Æ (width 5)
    // .####  = 0b01111000 = 0x78
    // #.#..  = 0b10100000 = 0xA0
    // #.###  = 0b10111000 = 0xB8
    // #.#..  = 0b10100000 = 0xA0
    // #.###  = 0b10111000 = 0xB8
    private static ReadOnlySpan<byte> SpriteAe => [0x78, 0xA0, 0xB8, 0xA0, 0xB8];

    // Ø (width 4)
    // .##.  = 0b01100000 = 0x60
    // #.##  = 0b10110000 = 0xB0
    // #.#.  = 0b10100000 = 0xA0 (corrected: ##.# for diagonal)
    // ##.#  = 0b11010000 = 0xD0
    // .##.  = 0b01100000 = 0x60
    private static ReadOnlySpan<byte> SpriteOSlash => [0x60, 0xB0, 0x90, 0xD0, 0x60];

    // Å (width 5)
    // .#.   row -1 would be ring, but we have 5 rows, so incorporate
    // .###.  = 0b01110000 = 0x70 (ring on top)
    // #...#  = 0b10001000 = 0x88
    // #####  = 0b11111000 = 0xF8
    // #...#  = 0b10001000 = 0x88
    // #...#  = 0b10001000 = 0x88
    // For 5 rows with ring: use smaller A with ring indicator
    // ..#..  = 0b00100000 = 0x20 (ring dot)
    // .###.  = 0b01110000 = 0x70
    // #...#  = 0b10001000 = 0x88
    // #####  = 0b11111000 = 0xF8
    // #...#  = 0b10001000 = 0x88
    private static ReadOnlySpan<byte> SpriteARing => [0x20, 0x70, 0x88, 0xF8, 0x88];

    // Numbers 0-9

    // 0 (width 4)
    // .##.  = 0b01100000 = 0x60
    // #..#  = 0b10010000 = 0x90
    // #..#  = 0b10010000 = 0x90
    // #..#  = 0b10010000 = 0x90
    // .##.  = 0b01100000 = 0x60
    private static ReadOnlySpan<byte> Sprite0 => [0x60, 0x90, 0x90, 0x90, 0x60];

    // 1 (width 3)
    // .#.  = 0b01000000 = 0x40
    // ##.  = 0b11000000 = 0xC0
    // .#.  = 0b01000000 = 0x40
    // .#.  = 0b01000000 = 0x40
    // ###  = 0b11100000 = 0xE0
    private static ReadOnlySpan<byte> Sprite1 => [0x40, 0xC0, 0x40, 0x40, 0xE0];

    // 2 (width 4)
    // .##.  = 0b01100000 = 0x60
    // #..#  = 0b10010000 = 0x90
    // ..#.  = 0b00100000 = 0x20
    // .#..  = 0b01000000 = 0x40
    // ####  = 0b11110000 = 0xF0
    private static ReadOnlySpan<byte> Sprite2 => [0x60, 0x90, 0x20, 0x40, 0xF0];

    // 3 (width 4)
    // ####  = 0b11110000 = 0xF0
    // ...#  = 0b00010000 = 0x10
    // .##.  = 0b01100000 = 0x60
    // ...#  = 0b00010000 = 0x10
    // ####  = 0b11110000 = 0xF0
    private static ReadOnlySpan<byte> Sprite3 => [0xF0, 0x10, 0x60, 0x10, 0xF0];

    // 4 (width 4)
    // #..#  = 0b10010000 = 0x90
    // #..#  = 0b10010000 = 0x90
    // ####  = 0b11110000 = 0xF0
    // ...#  = 0b00010000 = 0x10
    // ...#  = 0b00010000 = 0x10
    private static ReadOnlySpan<byte> Sprite4 => [0x90, 0x90, 0xF0, 0x10, 0x10];

    // 5 (width 4)
    // ####  = 0b11110000 = 0xF0
    // #...  = 0b10000000 = 0x80
    // ###.  = 0b11100000 = 0xE0
    // ...#  = 0b00010000 = 0x10
    // ###.  = 0b11100000 = 0xE0
    private static ReadOnlySpan<byte> Sprite5 => [0xF0, 0x80, 0xE0, 0x10, 0xE0];

    // 6 (width 4)
    // .##.  = 0b01100000 = 0x60
    // #...  = 0b10000000 = 0x80
    // ###.  = 0b11100000 = 0xE0
    // #..#  = 0b10010000 = 0x90
    // .##.  = 0b01100000 = 0x60
    private static ReadOnlySpan<byte> Sprite6 => [0x60, 0x80, 0xE0, 0x90, 0x60];

    // 7 (width 4)
    // ####  = 0b11110000 = 0xF0
    // ...#  = 0b00010000 = 0x10
    // ..#.  = 0b00100000 = 0x20
    // .#..  = 0b01000000 = 0x40
    // .#..  = 0b01000000 = 0x40
    private static ReadOnlySpan<byte> Sprite7 => [0xF0, 0x10, 0x20, 0x40, 0x40];

    // 8 (width 4)
    // .##.  = 0b01100000 = 0x60
    // #..#  = 0b10010000 = 0x90
    // .##.  = 0b01100000 = 0x60
    // #..#  = 0b10010000 = 0x90
    // .##.  = 0b01100000 = 0x60
    private static ReadOnlySpan<byte> Sprite8 => [0x60, 0x90, 0x60, 0x90, 0x60];

    // 9 (width 4)
    // .##.  = 0b01100000 = 0x60
    // #..#  = 0b10010000 = 0x90
    // .###  = 0b01110000 = 0x70
    // ...#  = 0b00010000 = 0x10
    // .##.  = 0b01100000 = 0x60
    private static ReadOnlySpan<byte> Sprite9 => [0x60, 0x90, 0x70, 0x10, 0x60];

    // Punctuation and special characters

    // Space (width 2)
    private static ReadOnlySpan<byte> SpriteSpace => [0x00, 0x00, 0x00, 0x00, 0x00];

    // . Period (width 1)
    // .  = 0b00000000 = 0x00
    // .  = 0b00000000 = 0x00
    // .  = 0b00000000 = 0x00
    // .  = 0b00000000 = 0x00
    // #  = 0b10000000 = 0x80
    private static ReadOnlySpan<byte> SpritePeriod => [0x00, 0x00, 0x00, 0x00, 0x80];

    // , Comma (width 2)
    // ..  = 0b00000000 = 0x00
    // ..  = 0b00000000 = 0x00
    // ..  = 0b00000000 = 0x00
    // .#  = 0b01000000 = 0x40
    // #.  = 0b10000000 = 0x80
    private static ReadOnlySpan<byte> SpriteComma => [0x00, 0x00, 0x00, 0x40, 0x80];

    // : Colon (width 1)
    // .  = 0b00000000 = 0x00
    // #  = 0b10000000 = 0x80
    // .  = 0b00000000 = 0x00
    // #  = 0b10000000 = 0x80
    // .  = 0b00000000 = 0x00
    private static ReadOnlySpan<byte> SpriteColon => [0x00, 0x80, 0x00, 0x80, 0x00];

    // - Dash (width 3)
    // ...  = 0b00000000 = 0x00
    // ...  = 0b00000000 = 0x00
    // ###  = 0b11100000 = 0xE0
    // ...  = 0b00000000 = 0x00
    // ...  = 0b00000000 = 0x00
    private static ReadOnlySpan<byte> SpriteDash => [0x00, 0x00, 0xE0, 0x00, 0x00];

    // ! Exclamation (width 1)
    // #  = 0b10000000 = 0x80
    // #  = 0b10000000 = 0x80
    // #  = 0b10000000 = 0x80
    // .  = 0b00000000 = 0x00
    // #  = 0b10000000 = 0x80
    private static ReadOnlySpan<byte> SpriteExclamation => [0x80, 0x80, 0x80, 0x00, 0x80];

    // ? Question (width 4)
    // .##.  = 0b01100000 = 0x60
    // #..#  = 0b10010000 = 0x90
    // ..#.  = 0b00100000 = 0x20
    // ....  = 0b00000000 = 0x00
    // ..#.  = 0b00100000 = 0x20
    private static ReadOnlySpan<byte> SpriteQuestion => [0x60, 0x90, 0x20, 0x00, 0x20];

    // Unknown character placeholder (width 3)
    // ###  = 0b11100000 = 0xE0
    // #.#  = 0b10100000 = 0xA0
    // #.#  = 0b10100000 = 0xA0
    // #.#  = 0b10100000 = 0xA0
    // ###  = 0b11100000 = 0xE0
    private static ReadOnlySpan<byte> SpriteUnknown => [0xE0, 0xA0, 0xA0, 0xA0, 0xE0];
}
