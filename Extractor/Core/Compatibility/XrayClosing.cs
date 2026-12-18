namespace SuperMetroid.Core.Compatibility;

/// <summary>
/// X-ray's closing (#1793): once the beam's step reads Run released, the beam spends two more updates of frozen time
/// closing, and only the update after them gives Samus back her controls and the room its time. The beam's window and
/// the X-ray backdrop still show after the release and close once the first closing update is spent. The game spent the
/// two updates putting back the room pictures the X-ray had covered, work this simulation does not need, but the count
/// is gameplay-observable: each closing update is a whole update of frozen gameplay with its own random draw, and Samus
/// is released only once it is over.
/// </summary>
/// <remarks>
/// Started when the beam's step reads Run released, spent once by each of the beam's updates until it is over, after
/// which the beam's last step releases Samus; read by the frame's display for whether the beam's window and the X-ray
/// backdrop still show. A beam that is not closing holds the closing that is over. Evidence: the X-ray's beam states three
/// and four each put back half of what the X-ray covered and advance to the next state, one update apiece (each would
/// wait for room to send its half, which there always is then); state five releases Samus on the update after them.
/// </remarks>
public readonly partial record struct XrayClosing
{
    /// <summary>The updates the closing lasts.</summary>
    internal const int Updates = 2;

    /// <summary>The closing's updates still to spend, from <see cref="Updates"/> down to zero.</summary>
    internal int UpdatesLeft { get; }
}
