using System;

/// <summary>Jeden punkt misji z licznikiem, np. "Wood in base storage 12 / 95".</summary>
public class MissionObjective
{
    /// <summary>Stan punktu. Extra to dopisek obok licznika, np. ile ludzie maja teraz w plecakach.</summary>
    public readonly struct Progress
    {
        public readonly int Current;
        public readonly int Total;
        public readonly string Extra;

        public Progress(int current, int total, string extra = null)
        {
            Current = current;
            Total = total;
            Extra = extra;
        }

        public bool IsDone => Current >= Total;
    }

    private readonly Func<Progress> measure;

    public string Text { get; }
    public Progress State { get; private set; }

    public MissionObjective(string text, Func<Progress> measure)
    {
        Text = text;
        this.measure = measure;
    }

    public void Refresh() => State = measure();
}
