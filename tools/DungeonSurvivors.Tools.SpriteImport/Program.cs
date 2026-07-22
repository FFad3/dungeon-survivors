using System.Text.Json;
using System.Text.Json.Serialization;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Gif;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace DungeonSurvivors.Tools.SpriteImport;

/// <summary>
/// Build-time importer that "bakes" source art into runtime-friendly assets:
/// a packed sprite-sheet PNG plus an atlas descriptor (regions + animation
/// clips). Two input shapes are supported:
///
///   * an animated GIF    -> a single "default" clip, per-frame durations taken
///                           from the GIF frame delays;
///   * a character folder -> one clip per animation/direction, e.g.
///     animations/&lt;Anim&gt;/&lt;dir&gt;/frame_*.png  ->  clip "&lt;Anim&gt;_&lt;dir&gt;"
///     rotations/&lt;name&gt;.png                    ->  region "rotation_&lt;name&gt;"
///
/// The engine never sees the source; it only loads the PNG + JSON, so the
/// runtime format stays uniform regardless of what the art started as.
/// </summary>
internal static class Program
{
    private static int Main(string[] args)
    {
        try
        {
            if (args.Length > 0 && args[0] == "sample")
                return MakeSample(args);

            if (args.Length < 2)
            {
                Console.Error.WriteLine(
                    "usage: spriteimport <input.gif | inputDir> <outputDir> " +
                    "[--name <name>] [--columns <n>] [--fps <n>] [--default-delay <seconds>]");
                return 1;
            }

            var input = args[0];
            var outputDir = args[1];

            return Directory.Exists(input)
                ? ImportFolder(input, outputDir, args)
                : ImportGif(input, outputDir, args);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"error: {ex.Message}");
            return 1;
        }
    }

    // ----- GIF: single animated file -> one "default" clip ------------------

    private static int ImportGif(string inputPath, string outputDir, string[] args)
    {
        var name = GetOption(args, "--name") ?? Path.GetFileNameWithoutExtension(inputPath);
        var defaultDelay = float.TryParse(GetOption(args, "--default-delay"), out var d) ? d : 0.1f;

        using var gif = Image.Load<Rgba32>(inputPath);
        if (gif.Frames.Count == 0)
            throw new InvalidOperationException("GIF contains no frames.");

        var frames = new List<LoadedFrame>(gif.Frames.Count);
        var clipFrames = new List<FrameDto>(gif.Frames.Count);

        for (var i = 0; i < gif.Frames.Count; i++)
        {
            var regionName = $"{name}_{i}";

            // ImageSharp composes each GIF frame to full canvas size honoring
            // disposal methods, so a straight clone is correct.
            frames.Add(new LoadedFrame(regionName, gif.Frames.CloneFrame(i)));

            // GIF frame delay is centiseconds (1/100 s); 0 means "as fast as
            // possible" per spec, so clamp to the default.
            var centiseconds = gif.Frames[i].Metadata.GetGifMetadata().FrameDelay;
            var duration = centiseconds <= 0 ? defaultDelay : centiseconds / 100f;
            clipFrames.Add(new FrameDto(regionName, duration));
        }

        var animations = new List<AnimationDto> { new("default", Loop: true, clipFrames) };
        WriteAtlas(name, outputDir, frames, animations, GetColumns(args), inputPath);
        return 0;
    }

    // ----- Folder: character with animations + rotations --------------------

    private static int ImportFolder(string inputDir, string outputDir, string[] args)
    {
        var name = GetOption(args, "--name")
                   ?? Path.GetFileName(Path.TrimEndingDirectorySeparator(Path.GetFullPath(inputDir)));
        var fps = float.TryParse(GetOption(args, "--fps"), out var f) && f > 0 ? f : 12f;
        var frameDuration = 1f / fps;

        var frames = new List<LoadedFrame>();
        var animations = new List<AnimationDto>();

        var animationsDir = Path.Combine(inputDir, "animations");
        if (Directory.Exists(animationsDir))
        {
            foreach (var animDir in Directory.GetDirectories(animationsDir).OrderBy(Path.GetFileName, StringComparer.Ordinal))
            {
                var animName = Path.GetFileName(animDir)!;
                var directionDirs = Directory.GetDirectories(animDir)
                    .OrderBy(Path.GetFileName, StringComparer.Ordinal)
                    .ToList();

                if (directionDirs.Count > 0)
                {
                    // animations/<Anim>/<dir>/*.png -> clip "<Anim>_<dir>"
                    foreach (var directionDir in directionDirs)
                        AddClip($"{animName}_{Path.GetFileName(directionDir)}", directionDir, frameDuration, frames, animations);
                }
                else
                {
                    // animations/<Anim>/*.png -> clip "<Anim>"
                    AddClip(animName, animDir, frameDuration, frames, animations);
                }
            }
        }

        var rotationsDir = Path.Combine(inputDir, "rotations");
        if (Directory.Exists(rotationsDir))
        {
            foreach (var png in Directory.GetFiles(rotationsDir, "*.png").OrderBy(p => p, StringComparer.Ordinal))
                frames.Add(new LoadedFrame($"rotation_{Path.GetFileNameWithoutExtension(png)}", Image.Load<Rgba32>(png)));
        }

        if (frames.Count == 0)
            throw new InvalidOperationException(
                $"No sprites found under '{inputDir}' (expected an 'animations/' and/or 'rotations/' folder).");

        WriteAtlas(name, outputDir, frames, animations, GetColumns(args), inputDir);
        return 0;
    }

    private static void AddClip(
        string clipName,
        string directory,
        float frameDuration,
        List<LoadedFrame> frames,
        List<AnimationDto> animations)
    {
        var pngs = Directory.GetFiles(directory, "*.png").OrderBy(p => p, StringComparer.Ordinal).ToList();
        if (pngs.Count == 0)
            return;

        var clipFrames = new List<FrameDto>(pngs.Count);
        for (var i = 0; i < pngs.Count; i++)
        {
            var regionName = $"{clipName}_{i}";
            frames.Add(new LoadedFrame(regionName, Image.Load<Rgba32>(pngs[i])));
            clipFrames.Add(new FrameDto(regionName, frameDuration));
        }

        animations.Add(new AnimationDto(clipName, Loop: true, clipFrames));
    }

    // ----- Shared packing ---------------------------------------------------

    private static void WriteAtlas(
        string name,
        string outputDir,
        List<LoadedFrame> frames,
        List<AnimationDto> animations,
        int? columnsOverride,
        string sourceLabel)
    {
        Directory.CreateDirectory(outputDir);

        // Uniform grid cells sized to the largest frame; keeps the sheet roughly
        // square so we never trip GPU max-texture-width limits.
        var cellWidth = frames.Max(x => x.Image.Width);
        var cellHeight = frames.Max(x => x.Image.Height);

        var columns = columnsOverride is > 0
            ? columnsOverride.Value
            : (int)Math.Ceiling(Math.Sqrt(frames.Count));
        var rows = (int)Math.Ceiling(frames.Count / (double)columns);

        using var sheet = new Image<Rgba32>(columns * cellWidth, rows * cellHeight); // transparent

        var regions = new List<RegionDto>(frames.Count);
        for (var i = 0; i < frames.Count; i++)
        {
            var col = i % columns;
            var row = i / columns;
            var x = col * cellWidth;
            var y = row * cellHeight;

            var frame = frames[i];
            sheet.Mutate(ctx => ctx.DrawImage(frame.Image, new Point(x, y), 1f));
            regions.Add(new RegionDto(frame.RegionName, x, y, frame.Image.Width, frame.Image.Height));
            frame.Image.Dispose();
        }

        var textureFileName = $"{name}.png";
        var atlas = new AtlasDto(textureFileName, cellWidth, cellHeight, regions, animations);

        var pngPath = Path.Combine(outputDir, textureFileName);
        var jsonPath = Path.Combine(outputDir, $"{name}.atlas.json");

        sheet.SaveAsPng(pngPath);
        File.WriteAllText(jsonPath, JsonSerializer.Serialize(atlas, JsonOptions));

        Console.WriteLine(
            $"imported '{sourceLabel}': {frames.Count} frames, {animations.Count} clips -> " +
            $"{columns}x{rows} sheet ({sheet.Width}x{sheet.Height}px)");
        foreach (var animation in animations)
            Console.WriteLine($"  clip '{animation.Name}': {animation.Frames.Count} frames");
        Console.WriteLine($"  {pngPath}");
        Console.WriteLine($"  {jsonPath}");
    }

    // spriteimport sample <output.gif>  -- dev helper: synthesize a tiny animated GIF.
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
                {
                    gif = frame;
                }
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

    private static int? GetColumns(string[] args)
        => int.TryParse(GetOption(args, "--columns"), out var c) && c > 0 ? c : null;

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

internal readonly record struct LoadedFrame(string RegionName, Image<Rgba32> Image);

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
