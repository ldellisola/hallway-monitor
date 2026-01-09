namespace HallwayMonitor.Api.Features.Monitor;



public class Display(int totalRows, int totalCols)
{
    public record Position(int Row, int Col)
    {
        public static readonly Position Start = new(0, 0);
    }
    
    public enum WriteMode
    {
        Auto,
        Normal,
        TrimToFit,
        Carousel
    }
    
    
    protected int Cols => totalCols;
    protected int Rows => totalRows;
    private readonly bool[,] _display = new bool[totalRows, totalCols];
    
    
    protected Position Write(char @char, Position start)
    {
        var (startRow, startCol) = start;
        return Write(@char, startRow, startCol);
    }  
    
    protected Position Write(char @char, int startRow, int startCol)
    {
        var sprite = CharacterSprites.GetSprite(@char, out var width);
        for (int row = 0; row < CharacterSprites.Height; row++)
        {
            for (int col = 0; col < width; col++)
            {
                if (CharacterSprites.IsPixelSet(sprite[row], col))
                {
                    _display[startRow + row,startCol+ col] = true;
                }
            }
        }
        return new (startRow + CharacterSprites.Height, startCol + width);
    }


    protected Position Write(string text, Position start, WriteMode writeMode = WriteMode.Auto)
    {
        // return Write(text.AsSpan(), start, writeMode);
    // }

    // protected Position Write(ReadOnlySpan<char> text, Position start, WriteMode writeMode = WriteMode.Auto)
    // {
        return writeMode switch
        {
            WriteMode.Carousel => WriteCarouselSting(text, start),
            WriteMode.TrimToFit => WriteFittedString(text, start),
            WriteMode.Normal => WriteString(text, start),
            WriteMode.Auto => WriteStringAuto(text, start),
            _ => throw new ArgumentOutOfRangeException(nameof(writeMode), writeMode, null)
        };
    }


    private Position WriteStringAuto(string text, Position start)
    {
        if (text.GetSizeInPixels() + start.Col >= totalCols)
            return Write(text, start, WriteMode.TrimToFit);
        
        return Write(text, start, WriteMode.Normal);
    }
    
    private Position WriteFittedString(string text, Position start)
    {
        var emptyCols = totalCols - start.Col;
        var fittedText = GetFittedString(text.AsSpan(), emptyCols);
        return WriteString(fittedText, start);
    }
    
    private static ReadOnlySpan<char> GetFittedString(ReadOnlySpan<char> text, int emptyCols)
    {
        int i = 0;
        do
        {
            CharacterSprites.GetSprite(text[i], out var w);
            emptyCols -= w;
            emptyCols -= 1;
            i++;
        } while (emptyCols > 0);

        if (emptyCols < 0)
            i--;

        return text[..i];
    }
    
    private Position WriteCarouselSting(string text, Position start)
    {
        var (startRow, startCol) = start;
        var textSize = text.GetSizeInPixels();
        if (textSize + startCol < totalCols)
        {
            // update to be carrouselly
            // var bld = new StringBuilder(totalCols-startCol);
            // bld.Append(text);
            // bld.AppendJoin(null, new string(' ', totalCols-startCol- textSize));
            // text = bld.ToString();
            // textSize = text.GetSizeInPixels() - 10;
        }

        var displayTextColumns = textSize + 10;
        var displayText = new Display(CharacterSprites.Height, displayTextColumns);
        
        displayText.Write(text, Position.Start, WriteMode.Normal);
        
        int offset = (int) ((DateTime.Now.Ticks / (TimeSpan.TicksPerMillisecond * 200)) % displayText.Cols);
        
        displayText.WriteTo(this, start,offset);
        
        //TODO: FIX
        return start with { Col = startCol };
    }

    private Position WriteString(ReadOnlySpan<char> text, Position start)
    {
        var (startRow, startCol) = start;
        if (text.GetSizeInPixels() + startCol >= totalCols)
            throw new InvalidOperationException("text too big for screen");
        
        foreach (var c in text)
        {
            startCol = Write(c, startRow,startCol).Col + 1;
        }
        return start with { Col = startCol };
    }
    
    
    public void ClearScreen()
    {
        Array.Clear(_display);
    }


    public void WriteTo(Display dest, Position destPosition, int srcOffset = 0)
    {
        var (startRow, startCol) = destPosition;
        
        for (var col = 0; col  < dest.Cols - startCol  ; col++)
        {
            for (var row = 0; row < CharacterSprites.Height ; row++)
            {
                dest._display[startRow + row, startCol + col] = _display[row, (col + srcOffset) % Cols];
            }
        }
    }

    public void Serialize(BinaryWriter streamWriter)
    {
        byte @byte = 0;
        int byteIndex = 0;
        for (var row = 0; row < totalRows; row++)
        {
            for (var col = 0; col < totalCols; col++)
            {
                if (_display[row, col]) 
                    @byte |= (byte)(1 << 7 - byteIndex);
                
                byteIndex++;

                if (byteIndex == 8)
                {
                    byteIndex = 0;
                    streamWriter.Write(@byte);
                    @byte = 0;
                }
            }
        }
        
        // add the last byte, padded with 0s
        if (byteIndex != 0)
            streamWriter.Write(@byte); 
        streamWriter.Seek(0, SeekOrigin.Begin);
    }

}


