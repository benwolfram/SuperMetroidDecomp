using Engine.Actors;
using Engine.Content;
using Engine.Shared;
using Engine.World;

namespace Game.Enemies;

/// <summary>
/// Ridley's death, which both his fights may come to: he roars, blasts break out over him, and he breaks into pieces
/// that fall and go off. When it comes, and what follows it, is each fight's own.
/// </summary>
/// <remarks>
/// He plays "death_roar_left" and "death_roar_right". His data lists "death_explosions", the places from his middle his
/// death's blasts go off in turn, and "breakup", the pieces he breaks into: each an "effect", where it starts ("x", "y",
/// for when he faces left) or the link of his "tail" it was, and how many "updates" it lasts; in an effect's name
/// "{side}" stands for the way he faces and "{tip}" for which of his tail tip's pictures shows. A piece that has lasted
/// its time goes off as "piece_end_effect" and may leave one of "piece_drops".
/// </remarks>
public partial class Ridley
{
    /// <summary>How long his death roar lasts, and how long the blasts break out over him before he breaks up.</summary>
    private const int DeathRoarUpdates = 33, DeathExplosionsUpdates = 161;

    private sealed record Piece(string Effect, int X, int Y, int TailLink, int Updates);

    private readonly List<PixelOffset> _deathExplosions = [];
    private readonly List<Piece> _breakup = [];
    private readonly List<(Effect Sprite, PixelVelocity Speed, int Left, int Moved)> _pieces = [];
    private DropTable _pieceDrops = DropTable.Nothing;
    private int _explosionWait;
    private int _nextExplosion;

    /// <summary>Reads what he is given for his death.</summary>
    private void ReadDeathValues()
    {
        _deathExplosions.Clear();
        _deathExplosions.AddRange((Values.DeathExplosions ?? throw new InvalidDataException("Ridley must be given the places of his death's explosions.")).Select(at => PixelOffset.FromWhole(at.X, at.Y)));
        _breakup.Clear();
        _breakup.AddRange((Values.Breakup ?? throw new InvalidDataException("Ridley must be given the pieces of his breakup.")).Select(piece => new Piece(
            piece.Effect, piece.X ?? 0, piece.Y ?? 0, piece.Tail ?? -1, piece.Updates)));
        _pieceDrops = Values.PieceDrops is { } pieceDrops ? DropTable.From(pieceDrops) : DropTable.Nothing;
    }

    /// <summary>Has the blasts of his death begin, the first on this update.</summary>
    private void BeginExploding() => (_explosionWait, _nextExplosion) = (1, 0);

    /// <summary>Sets off the blasts of its death, one every few updates, at places that come round in turn.</summary>
    private void Explode()
    {
        if (_explosionWait > 0 && --_explosionWait > 0)
            return;
        _explosionWait = 5;
        if (_deathExplosions.Count == 0)
            return;
        PixelOffset at = _deathExplosions[_nextExplosion];
        _nextExplosion = (_nextExplosion + 1) % _deathExplosions.Count;
        if (Values.ExplosionEffect.Length > 0)
            LeaveHoldingPlace(Values.ExplosionEffect, Position + at);
        Sound(Values.ExplosionSound);
    }

    /// <summary>
    /// Breaks it into its pieces, each flung a little to one side. Caught turning to face out of the screen, it breaks
    /// up as though it faced right, as on the cartridge.
    /// </summary>
    private void BreakUp()
    {
        bool right = Facing == Facing.Right || IsTurning;
        foreach (Piece piece in _breakup)
        {
            // From the number drawn: none up to three sixteenths of a pixel from its fifth and sixth places, a whole
            // pixel or none from its ninth, and left or right from its highest.
            RandomDraw draw = Random.Draw();
            Pixels across = Pixels.FromNumber(draw.Part(4, 2) / 16.0 + draw.Part(8, 1));
            PixelPosition at = piece.TailLink >= 0
                ? Tail.Links[piece.TailLink].Position
                : Position + PixelOffset.FromWhole(right ? -piece.X : piece.X, piece.Y);
            // A piece starts on the whole pixel it is made at.
            Effect sprite = LeaveEffect(
                piece.Effect.Replace("{side}", right ? "right" : "left", StringComparison.Ordinal)
                    .Replace("{tip}", TailTipPicture.ToString(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal),
                PixelPosition.FromWhole(at.X.Whole, at.Y.Whole));
            // It is not seen until its first move, on the next update.
            sprite.Visible = false;
            _pieces.Add((sprite, new PixelVelocity(draw.Part(15, 1) == 1 ? -across : across, Pixels.Zero), piece.Updates, 0));
        }
    }

    /// <summary>
    /// Moves its pieces: they slow across, fall, show on their first move and every other one after, and each goes
    /// off as it makes its last.
    /// </summary>
    private void StepPieces()
    {
        Pixels drag = Pixels.FromNumber(0.015625);
        for (int index = _pieces.Count - 1; index >= 0; index--)
        {
            (Effect sprite, PixelVelocity speed, int left, int moved) = _pieces[index];
            sprite.Visible = moved % 2 == 0;
            Pixels across = speed.X.Abs() <= drag ? Pixels.Zero : speed.X.IsNegative ? speed.X + drag : speed.X - drag;
            speed = new PixelVelocity(across, speed.Y + drag);
            sprite.Position += speed.OverOneUpdate;
            if (--left > 0)
            {
                _pieces[index] = (sprite, speed, left, moved + 1);
                continue;
            }

            // It goes off as a small enemy does, and may leave something.
            Room.Spawn(Remains.Of(FrameTimeline.Read(Room.Content, Values.PieceEndEffect), sprite.Position, _pieceDrops));
            Room.Remove(sprite);
            _pieces.RemoveAt(index);
        }
    }
}
