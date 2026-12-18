using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Game.Enemies;

namespace Game.Tests.Glitches;

/// <summary>An Sbug is harmless: every one the cartridge places ignores Samus, and passes through her and her shots.</summary>
public sealed class SbugChecks
{
    /// <summary>An Sbug lying on Samus takes none of her energy and leaves her where she stands, and no shot of hers can hit it.</summary>
    [Check]
    public void AnSbugNeitherHurtsSamusNorMeetsHerShots()
    {
        Sbug? made = null;
        GlitchRoom room = GlitchRoom.Open("sbug", 32, 16, (_, row) => row == 14) with
        {
            Furnishing = () =>
            {
                made = Godot.ResourceLoader.Load<Godot.PackedScene>("res://game/enemies/sbug/sbug.tscn").Instantiate<Sbug>();
                made.Look = "climb_default";
                // It is never set off, so that it stays on her.
                made.ActivationDistance = 0;
                made.Position = PixelPosition.FromWhole(256, 203);
                return [made];
            },
        };
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(256, 203), Facing.Right);
        Sbug sbug = made ?? throw new CheckFailedException("The Sbug was not made.");
        int energy = play.Samus.Inventory.Amount(Amounts.Energy);
        for (int update = 0; update < 30; update++)
        {
            play.Step();
            Expect.True(sbug.BodyHalfWidth > 0 && play.Samus.BodyRect.Overlaps(sbug.OwnRect!.Value), $"update {update}: the Sbug lies on her");
            Expect.Equal(energy, play.Samus.Inventory.Amount(Amounts.Energy), $"update {update}: her energy");
            Expect.False(play.Samus.IsInvincible, $"update {update}: she was not hurt");
        }

        Expect.Equal(256, play.Samus.Position.X.Whole, "she was not knocked back");
        Expect.False(sbug.IsHitBy(HitSide.Player), "her shots pass it by");
    }
}
