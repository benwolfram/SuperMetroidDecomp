using System.Globalization;
using System.Text;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Enemies;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction;

/// <summary>
/// The spelling of an extracted document that tells it from others: two documents spelled alike say the same, and the
/// names of sheets and variants are digests of their spellings (#2556). A spelling is one line of JSON, each value
/// under its name, in the order the document lists them; a value a document leaves out where it is empty, absent or
/// nothing is left out. Text is written with every character outside plain ASCII, the quote, the backslash and
/// <c>&amp;'+&lt;&gt;`</c> escaped.
/// </summary>
internal sealed class DocumentSpelling
{
    private readonly StringBuilder _text = new();
    private bool _follows;

    /// <summary>The spelling of a sheet, its values named in camel case, each frame's picture by its digest (<see cref="ConvertedPicture.Digest"/>).</summary>
    internal static string Of(ConvertedSheetDocument sheet)
    {
        var spelling = new DocumentSpelling();
        spelling.Begin();
        if (sheet.Backdrop is { } backdrop)
        {
            spelling.Name("backdrop").Begin();
            spelling.Name("colour").Text(backdrop.Colour);
            spelling.Name("region").Number(backdrop.Region);
            spelling.End();
        }

        if (sheet.Shades is { } shades)
        {
            spelling.Name("shades").Begin();
            foreach ((string name, ConvertedSheetShadeDocument shade) in shades)
            {
                spelling.Name(name).Begin();
                spelling.Name("substitutions").BeginList();
                foreach (ColourSubstitutionDocument substitution in shade.Substitutions)
                {
                    spelling.Begin();
                    spelling.Name("colour").Text(substitution.Colour);
                    if (substitution.Region != 0)
                        spelling.Name("region").Number(substitution.Region);
                    spelling.Name("shows").Text(substitution.Shows);
                    spelling.End();
                }

                spelling.EndList();
                if (shade.Blends)
                    spelling.Name("blends").Truth(true);
                spelling.End();
            }

            spelling.End();
        }

        spelling.Name("frames").Begin();
        var digests = new Dictionary<ConvertedPicture, string>(ReferenceEqualityComparer.Instance);
        foreach ((string name, ConvertedSheetFrameDocument frame) in sheet.Frames)
        {
            if (!digests.TryGetValue(frame.Picture, out string? digest))
                digests.Add(frame.Picture, digest = frame.Picture.Digest());
            spelling.Name(name).Begin();
            spelling.Name("picture").Text(digest);
            spelling.Name("origin").Place(frame.Origin.X, frame.Origin.Y);
            if (frame.Depth is { } depth)
                spelling.Name("depth").Text(ActorDepthKeys.Written.Of(depth));
            spelling.End();
        }

        spelling.End();
        if (sheet.Blank is { } blank)
            spelling.Name("blank").Texts(blank);
        spelling.End();
        return spelling._text.ToString();
    }

    /// <summary>The spelling of an enemy's variant, its values named as the document names them.</summary>
    internal static string Of(EnemyVariantDocument variant)
    {
        var spelling = new DocumentSpelling();
        spelling.Begin();
        spelling.Name("Enemy").Text(variant.Enemy);
        spelling.Name("Sheet").Text(variant.Sheet);
        spelling.Looks(variant.LookChanges, variant.CorpsePictures);
        spelling.End();
        return spelling._text.ToString();
    }

    /// <summary>The spelling of a sheet of spawned objects' pictures, its values named as the document names them.</summary>
    internal static string Of(SpawnedObjectSheetDocument sheet)
    {
        var spelling = new DocumentSpelling();
        spelling.Begin();
        spelling.Name("Sheet").Text(sheet.Sheet);
        spelling.Name("CommonPictures").Begin();
        foreach ((string name, List<string> pictures) in sheet.CommonPictures)
            spelling.Name(name).Texts(pictures);
        spelling.End();
        spelling.Name("Spawners").Texts(sheet.Spawners);
        spelling.Name("Owner").Text(sheet.Owner);
        spelling.Name("SharedSpawners").Texts(sheet.SharedSpawners);
        spelling.Name("Common").Texts(sheet.Common);
        spelling.Name("Empty").Texts(sheet.Empty);
        spelling.Looks(sheet.LookChanges, sheet.CorpsePictures);
        spelling.End();
        return spelling._text.ToString();
    }

    /// <summary>The changes of colours a variant shows its looks in, and where its corpse's pictures lie, where it has them.</summary>
    private void Looks(Dictionary<string, Dictionary<string, string[]>>? lookChanges, Dictionary<string, CorpsePictureDocument>? corpsePictures)
    {
        if (lookChanges is not null)
        {
            Name("LookChanges").Begin();
            foreach ((string look, Dictionary<string, string[]> changes) in lookChanges)
            {
                Name(look).Begin();
                foreach ((string name, string[] changed) in changes)
                    Name(name).Texts(changed);
                End();
            }

            End();
        }

        if (corpsePictures is not null)
        {
            Name("CorpsePictures").Begin();
            foreach ((string name, CorpsePictureDocument corpse) in corpsePictures)
            {
                Name(name).Begin();
                Name("Top").Number(corpse.Top);
                End();
            }

            End();
        }
    }

    private void Place(int x, int y)
    {
        Begin();
        Name("x").Number(x);
        Name("y").Number(y);
        End();
    }

    private void Texts(IEnumerable<string> texts)
    {
        BeginList();
        foreach (string text in texts)
            Text(text);
        EndList();
    }

    private void Begin()
    {
        Next();
        _text.Append('{');
        _follows = false;
    }

    private void End()
    {
        _text.Append('}');
        _follows = true;
    }

    private void BeginList()
    {
        Next();
        _text.Append('[');
        _follows = false;
    }

    private void EndList()
    {
        _text.Append(']');
        _follows = true;
    }

    private DocumentSpelling Name(string name)
    {
        Next();
        Quoted(name);
        _text.Append(':');
        _follows = false;
        return this;
    }

    private void Number(int number)
    {
        Next();
        _text.Append(number.ToString(CultureInfo.InvariantCulture));
        _follows = true;
    }

    private void Truth(bool truth)
    {
        Next();
        _text.Append(truth ? "true" : "false");
        _follows = true;
    }

    private void Text(string? text)
    {
        Next();
        if (text is null)
            _text.Append("null");
        else
            Quoted(text);
        _follows = true;
    }

    /// <summary>A comma before a value or name that follows another in the same object or list.</summary>
    private void Next()
    {
        if (_follows)
            _text.Append(',');
    }

    private void Quoted(string text)
    {
        _text.Append('"');
        foreach (char character in text)
        {
            switch (character)
            {
                case '\\':
                    _text.Append(@"\\");
                    break;
                case '\b':
                    _text.Append(@"\b");
                    break;
                case '\f':
                    _text.Append(@"\f");
                    break;
                case '\n':
                    _text.Append(@"\n");
                    break;
                case '\r':
                    _text.Append(@"\r");
                    break;
                case '\t':
                    _text.Append(@"\t");
                    break;
                case < ' ' or > '~' or '"' or '&' or '\'' or '+' or '<' or '>' or '`':
                    _text.Append(@"\u").Append(((int)character).ToString("X4", CultureInfo.InvariantCulture));
                    break;
                default:
                    _text.Append(character);
                    break;
            }
        }

        _text.Append('"');
    }
}
