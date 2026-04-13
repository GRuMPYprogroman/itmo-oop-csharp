namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;

public class UnixPath
{
    public UnixPath(bool isAbsolute, IReadOnlyList<string> segments)
    {
        IsAbsolute = isAbsolute;
        Segments = segments;
    }

    public IReadOnlyList<string> Segments { get; }

    public bool IsAbsolute { get; }

    public UnixPath Parse(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return new UnixPath(true, new List<string>());

        bool isAbsolute = value.StartsWith('/');

        string[] rawSegments = value.Split('/', StringSplitOptions.RemoveEmptyEntries);

        var segments = new List<string>();
        foreach (string raw in rawSegments)
        {
            if (raw == ".")
                continue;

            if (raw == "..")
            {
                if (segments.Count > 0)
                {
                    segments.RemoveAt(segments.Count - 1);
                }

                // В случае, когда передаём первым ".." -> далее обрабатываем и переходим на папку выше
                else if (segments.Count == 0)
                {
                    segments.Add(raw);
                }

                continue;
            }

            segments.Add(raw);
        }

        return new UnixPath(isAbsolute, segments);
    }

    public UnixPath Combine(UnixPath relativePath)
    {
        if (relativePath.IsAbsolute)
            return relativePath;

        var combined = new List<string>(Segments);

        foreach (string seg in relativePath.Segments)
        {
            if (seg == ".")
                continue;

            if (seg == "..")
            {
                if (combined.Count > 0)
                    combined.RemoveAt(combined.Count - 1);
                continue;
            }

            combined.Add(seg);
        }

        return new UnixPath(IsAbsolute, combined);
    }

    public override string ToString()
    {
        string path = string.Join('/', Segments);

        return IsAbsolute ? "/" + path : path;
    }
}