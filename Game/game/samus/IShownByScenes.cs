namespace Game;

/// <summary>One whom a scene may show, played from a recording and not played.</summary>
public interface IShownByScenes
{
    /// <summary>Whether a scene is showing them.</summary>
    bool IsShownByScene { get; set; }

    /// <summary>Has them appear, as a game begun or taken up shows them.</summary>
    void Appear();
}
