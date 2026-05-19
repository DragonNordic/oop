using System;
using System.Collections.Generic;

interface IIterator<T>
{
    bool MoveNext();
    T Current { get; }
    void Reset();
}

class PlaylistTrack
{
    public PlaylistTrack(string title, int durationSeconds)
    {
        Title = title;
        DurationSeconds = durationSeconds;
    }

    public string Title { get; }
    public int DurationSeconds { get; }

    public override string ToString()
    {
        return $"{Title} ({DurationSeconds} sec)";
    }
}

class Playlist
{
    private readonly List<PlaylistTrack> _tracks = new List<PlaylistTrack>();

    public void AddTrack(PlaylistTrack track)
    {
        _tracks.Add(track);
    }

    public IIterator<PlaylistTrack> CreateIterator()
    {
        return new PlaylistIterator(_tracks);
    }
}

class PlaylistIterator : IIterator<PlaylistTrack>
{
    private readonly IReadOnlyList<PlaylistTrack> _tracks;
    private int _index = -1;

    public PlaylistIterator(IReadOnlyList<PlaylistTrack> tracks)
    {
        _tracks = tracks;
    }

    public PlaylistTrack Current
    {
        get
        {
            if (_index < 0 || _index >= _tracks.Count)
            {
                throw new InvalidOperationException("Iterator is out of range.");
            }

            return _tracks[_index];
        }
    }

    public bool MoveNext()
    {
        if (_index + 1 >= _tracks.Count)
        {
            return false;
        }

        _index++;
        return true;
    }

    public void Reset()
    {
        _index = -1;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Lab 5: Iterator");

        var playlist = new Playlist();
        playlist.AddTrack(new PlaylistTrack("Focus Session", 210));
        playlist.AddTrack(new PlaylistTrack("Deep Work", 180));
        playlist.AddTrack(new PlaylistTrack("Wrap-up", 120));

        IIterator<PlaylistTrack> iterator = playlist.CreateIterator();

        Console.WriteLine("Tracks:");
        while (iterator.MoveNext())
        {
            Console.WriteLine(iterator.Current);
        }
    }
}
