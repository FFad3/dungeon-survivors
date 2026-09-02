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
///   * a packed sheet + sidecar .json -> the shape the character generator
///     exports: a uniform grid whose rows are either "rotations" (one still per
///     compass direction) or "animation" (a clip in one direction). Pass the
///     .json; the .png beside it is sliced back into frames and repacked, so the
///     runtime format is identical whatever the art started as.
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
                    "usage: spriteimport <input.gif | inputDir | sheet.json> <outputDir> " +
                    "[--name <n>] [--columns <n>] [--fps <n>] [--default-delay <s>] " +
                    "[--rename <from>=<to>]... [--no-loop <clip>]...");
                return 1;
            }

            var input = args[0];
            var outputDir = args[1];

            if (Directory.Exists(input))
                return ImportFolder(input, outputDir, args);

            return input.EndsWith(".json", StringComparison.OrdinalIgnoreCase)
                ? ImportSheet(input, outputDir, args)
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


    // ----- Packed sheet + sidecar json -> sliced, then repacked -------------

    private static int ImportSheet(string jsonPath, string outputDir, string[] args)
    {
        var descriptor = JsonSerializer.Deserialize<SheetDto>(File.ReadAllText(jsonPath), SheetJsonOptions)
                         ?? throw new InvalidOperationException($"Could not read sheet descriptor '{jsonPath}'.");

        var sheetInfo = descriptor.Spritesheet
                        ?? throw new InvalidOperationException("Descriptor has no 'spritesheet' section.");

        var name = GetOption(args, "--name") ?? Path.GetFileNameWithoutExtension(jsonPath);
        var fps = float.TryParse(GetOption(args, "--fps"), out var f) && f > 0 ? f : 12f;
        var frameDuration = 1f / fps;

        var renames = ParseRenames(args);
        var noLoop = new HashSet<string>(GetOptions(args, "--no-loop"), StringComparer.OrdinalIgnoreCase);

        // The generator writes the png next to the json.
        var sheetPath = Path.Combine(
            Path.GetDirectoryName(Path.GetFullPath(jsonPath))!,
            sheetInfo.Path ?? Path.GetFileNameWithoutExtension(jsonPath) + ".png");

        using var sheet = Image.Load<Rgba32>(sheetPath);

        var cellSize = sheetInfo.CellSize
                       ?? throw new InvalidOperationException("Descriptor has no cell size.");

        var frames = new List<LoadedFrame>();
        var animations = new List<AnimationDto>();

        foreach (var row in sheetInfo.Rows ?? [])
        {
            var y = row.Row * cellSize.Height;

            if (string.Equals(row.Type, "rotations", StringComparison.OrdinalIgnoreCase))
            {
                // One still per compass direction. Regions, not a clip: nothing
                // animates, the game just picks the one matching its facing.
                var directions = row.Directions ?? [];

                for (var i = 0; i < row.FrameCount && i < directions.Count; i++)
                {
                    frames.Add(new LoadedFrame(
                        $"rotation_{directions[i]}",
                        Crop(sheet, i * cellSize.Width, y, cellSize.Width, cellSize.Height)));
                }

                continue;
            }

            // An animation row: one clip, in a single direction. Sheets carry
            // several animations now, so the name comes from the descriptor and
            // --rename maps it to whatever the game asks for.
            var baseName = Rename(Sanitize(row.Animation ?? "animation"), renames);

            var clipName = string.IsNullOrWhiteSpace(row.Direction)
                ? baseName
                : $"{baseName}_{row.Direction}";

            var clipFrames = new List<FrameDto>(row.FrameCount);

            for (var i = 0; i < row.FrameCount; i++)
            {
                var regionName = $"{clipName}_{i}";

                frames.Add(new LoadedFrame(
                    regionName,
                    Crop(sheet, i * cellSize.Width, y, cellSize.Width, cellSize.Height)));

                clipFrames.Add(new FrameDto(regionName, frameDuration));
            }

            // Cycles loop, one-shots do not. A swing that looped would restart
            // itself halfway through the recovery.
            animations.Add(new AnimationDto(clipName, Loop: !noLoop.Contains(baseName), clipFrames));
        }

        if (frames.Count == 0)
            throw new InvalidOperationException($"No rows produced frames from '{jsonPath}'.");

        WriteAtlas(name, outputDir, frames, animations, GetColumns(args), jsonPath);
        return 0;
    }

    private static Image<Rgba32> Crop(Image<Rgba32> sheet, int x, int y, int width, int height)
        => sheet.Clone(ctx => ctx.Crop(new Rectangle(x, y, width, height)));

    /// Generator animation names come from a prompt, so they carry spaces and
    /// trailing whitespace. Clip names are looked up by string in game code.
    private static string Sanitize(string value)
    {
        var chars = value.Trim().Select(c => char.IsLetterOrDigit(c) ? c : '_').ToArray();
        return new string(chars).Trim('_');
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

    /// <summary>
    /// Parses repeated <c>--rename from=to</c> pairs. The generator names an
    /// animation after the prompt that produced it, so the names are unstable and
    /// unfit for game code to look up by string.
    /// </summary>
    private static Dictionary<string, string> ParseRenames(string[] args)
    {
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var pair in GetOptions(args, "--rename"))
        {
            var separator = pair.IndexOf('=');

            if (separator <= 0 || separator == pair.Length - 1)
                throw new InvalidOperationException($"--rename expects <from>=<to>, got '{pair}'.");

            map[Sanitize(pair[..separator])] = Sanitize(pair[(separator + 1)..]);
        }

        return map;
    }

    private static string Rename(string name, Dictionary<string, string> renames)
        => renames.TryGetValue(name, out var renamed) ? renamed : name;

    private static IEnumerable<string> GetOptions(string[] args, string key)
    {
        for (var i = 0; i + 1 < args.Length; i++)
        {
            if (string.Equals(args[i], key, StringComparison.Ordinal))
                yield return args[i + 1];
        }
    }

    private static int? GetColumns(string[] args)
        => int.TryParse(GetOption(args, "--columns"), out var c) && c > 0 ? c : null;

    private static string? GetOption(string[] args, string key)
    {
        var idx = Array.IndexOf(args, key);
        return idx >= 0 && idx + 1 < args.Length ? args[idx + 1] : null;
    }

    private static readonly JsonSerializerOptions SheetJsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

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

// ----- The character generator's sidecar descriptor ------------------------

internal sealed class SheetDto
{
    [JsonPropertyName("spritesheet")] public SheetInfoDto? Spritesheet { get; set; }
}

internal sealed class SheetInfoDto
{
    [JsonPropertyName("path")] public string? Path { get; set; }
    [JsonPropertyName("cell_size")] public CellSizeDto? CellSize { get; set; }
    [JsonPropertyName("columns")] public int Columns { get; set; }
    [JsonPropertyName("rows")] public List<SheetRowDto>? Rows { get; set; }
}

internal sealed class CellSizeDto
{
    [JsonPropertyName("width")] public int Width { get; set; }
    [JsonPropertyName("height")] public int Height { get; set; }
}

internal sealed class SheetRowDto
{
    [JsonPropertyName("row")] public int Row { get; set; }
    [JsonPropertyName("type")] public string? Type { get; set; }
    [JsonPropertyName("frame_count")] public int FrameCount { get; set; }
    [JsonPropertyName("directions")] public List<string>? Directions { get; set; }
    [JsonPropertyName("animation")] public string? Animation { get; set; }
    [JsonPropertyName("direction")] public string? Direction { get; set; }
}
