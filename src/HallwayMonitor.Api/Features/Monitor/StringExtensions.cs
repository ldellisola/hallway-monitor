namespace HallwayMonitor.Api.Features.Monitor;

internal static class StringExtensions
{
    extension(string text)
    {
        public int GetSizeInPixels()
        {
            int width = 0;

            foreach (var c in text)
            {
                CharacterSprites.GetSprite(c, out var w);
                width += w;
                width += 1;
            }

            return width-1;
        }
    }

    extension(ReadOnlySpan<char> text)
    {
        public int GetSizeInPixels()
        {
            int width = 0;

            foreach (var c in text)
            {
                CharacterSprites.GetSprite(c, out var w);
                width += w;
                width += 1;
            }

            return width-1;
        }
    }
}