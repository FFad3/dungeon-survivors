using System.Text.Json;
using System.Text.Json.Serialization;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Gif;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace DungeonSurvivors.Tools.GifImport;

/// <summary>
/// Build-time importer that "bakes" an animated GIF into runtime-friendly assets:
/// a packed sprite-sheet PNG plus an atlas descriptor (regions + a default
/// animation clip carrying per-frame durations taken from the GIF).
///
/// The engine never sees the GIF; it only ever loads the PNG + JSON. This keeps
/// the runtime format uniform (texture + Sprite regions + SpriteAnimationClip)
/// regardless of what the source art happened to be.
/// </summary>
internal static class Program
{
    private static int Main(string[] args)
    {
        try
        {
            if (args.Length > 0 && args[0] == "sample")
                return MakeSample(args);

            return Import(args);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"error: {ex.Message}");
            return 1;
        }
    }

    // gifimport <input.gif> <outputDir> [--name ranger] [--columns N] [--default-delay 0.1]
    private static int Import(string[] args)
    {
        if (args.Length < 2)
        {
            Console.Error.WriteLine(
                "usage: gifimport <input.gif> <outputDir> [--name <name>] [--columns <n>] [--default-delay <seconds>]");
            return 1;
        }

        var inputPath = args[0];
        var outputDir = args[1];
        var name = GetOption(args, "--name") ?? Path.GetFileNameWithoutExtension(inputPath);
        var columnsOpt = GetOption(args, "--columns");
        var defaultDelay = float.TryParse(GetOption(args, "--default-delay"), out var d) ? d : 0.1f;

        Directory.CreateDirectory(outputDir);

        using var gif = Image.Load<Rgba32>(inputPath);

        var frameCount = gif.Frames.Count;
        if (frameCount == 0)
            throw new InvalidOperationException("GIF contains no frames.");

        var frameWidth = gif.Width;
        var frameHeight = gif.Height;

        // Grid packing: keep the sheet roughly square so we never produce an
        // ultra-wide texture that trips GPU max-texture-width limits.
        var columns = int.TryParse(columnsOpt, out var c) && c > 0
            ? c
            : (int)Math.Ceiling(Math.Sqrt(frameCount));
        var rows = (int)Math.Ceiling(frameCount / (double)columns);

        var sheetWidth = columns * frameWidth;
        var sheetHeight = rows * frameHeight;

        var regions = new List<RegionDto>(frameCount);
        var frames = new List<FrameDto>(frameCount);

        using var sheet = new Image<Rgba32>(sheetWidth, sheetHeight); // transparent by default

        for (var i = 0; i < frameCount; i++)
        {
            var col = i % columns;
            var row = i / columns;
            var x = col * frameWidth;
            var y = row * frameHeight;

            // ImageSharp composes each GIF frame to full canvas size honoring
            // disposal methods, so a straight copy is correct.
            using var frame = gif.Frames.CloneFrame(i);
            sheet.Mutate(ctx => ctx.DrawImage(frame, new Point(x, y), 1f));

            var regionName = $"{name}_{i}";
            regions.Add(new RegionDto(regionName, x, y, frameWidth, frameHeight));

            // GIF frame delay is stored in centiseconds (1/100 s). A zero delay
            // means "as fast as possible" per spec; clamp to the default.
            var centiseconds = gif.Frames[i].Metadata.GetGifMetadata().FrameDelay;
            var duration = centiseconds <= 0 ? defaultDelay : centiseconds / 100f;

            frames.Add(new FrameDto(regionName, duration));
        }

        var textureFileName = $"{name}.png";
        var atlas = new AtlasDto(
            textureFileName,
            frameWidth,
            frameHeight,
            regions,
            [new AnimationDto("default", Loop: true, frames)]);

        var pngPath = Path.Combine(outputDir, textureFileName);
        var jsonPath = Path.Combine(outputDir, $"{name}.atlas.json");

        sheet.SaveAsPng(pngPath);
        File.WriteAllText(jsonPath, JsonSerializer.Serialize(atlas, JsonOptions));

        var totalSeconds = frames.Sum(f => f.Duration);
        Console.WriteLine(
            $"imported '{inputPath}': {frameCount} frames -> {columns}x{rows} sheet " +
            $"({sheetWidth}x{sheetHeight}px), {totalSeconds:0.###}s loop");
        Console.WriteLine($"  {pngPath}");
        Console.WriteLine($"  {jsonPath}");
        return 0;
    }

    // gifimport sample <output.gif>  -- dev helper: synthesize a tiny animated GIF.
    private static int MakeSample(string[] args)
    {
        var outPath = args.Length > 1 ? args[1] : "sample.gif";
        const int size = 16;
        const int frameCount = 4;

        var palette = new[]
        {
            new Rgba32(220, 60, 60),
            new Rgba32(60, 200, 90),
            new Rgba32(70, 120, 230),
            new Rgba32(230, 200, 60),
        };

        Image<Rgba32>? gif = null;
        try
        {
            for (var i = 0; i < frameCount; i++)
            {
                var frame = new Image<Rgba32>(size, size); // transparent background

                // A 6x6 block that walks diagonally across the canvas per frame.
                var offset = i * 3;
                for (var yy = 0; yy < 6; yy++)
                for (var xx = 0; xx < 6; xx++)
                {
                    var px = offset + xx;
                    var py = offset + yy;
                    if (px < size && py < size)
                        frame[px, py] = palette[i];
                }

                var meta = frame.Frames.RootFrame.Metadata.GetGifMetadata();
                meta.FrameDelay = 10; // centiseconds -> 0.1s
                meta.DisposalMethod = GifDisposalMethod.RestoreToBackground;

                if (gif is null)
                    gif = frame;
                else
                {
                    gif.Frames.AddFrame(frame.Frames.RootFrame);
                    frame.Dispose();
                }
            }

            gif!.Metadata.GetGifMetadata().RepeatCount = 0; // loop forever
            gif.SaveAsGif(outPath);
            Console.WriteLine($"wrote sample gif: {outPath} ({frameCount} frames, {size}x{size})");
            return 0;
        }
        finally
        {
            gif?.Dispose();
        }
    }

    private static string? GetOption(string[] args, string key)
    {
        var idx = Array.IndexOf(args, key);
        return idx >= 0 && idx + 1 < args.Length ? args[idx + 1] : null;
    }

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.Never,
    };
}

internal sealed record AtlasDto(
    [property: JsonPropertyName("texture")] string Texture,
    [property: JsonPropertyName("frameWidth")] int FrameWidth,
    [property: JsonPropertyName("frameHeight")] int FrameHeight,
    [property: JsonPropertyName("regions")] IReadOnlyList<RegionDto> Regions,
    [property: JsonPropertyName("animations")] IReadOnlyList<AnimationDto> Animations);

internal sealed record RegionDto(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("x")] int X,
    [property: JsonPropertyName("y")] int Y,
    [property: JsonPropertyName("w")] int W,
    [property: JsonPropertyName("h")] int H);

internal sealed record AnimationDto(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("loop")] bool Loop,
    [property: JsonPropertyName("frames")] IReadOnlyList<FrameDto> Frames);

internal sealed record FrameDto(
    [property: JsonPropertyName("region")] string Region,
    [property: JsonPropertyName("duration")] float Duration);
