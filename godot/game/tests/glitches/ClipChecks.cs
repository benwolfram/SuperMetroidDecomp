using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;

namespace Game.Tests.Glitches;

/// <summary>
/// Clips through the room by way of enemies, as the cartridge allows them: Classic's technique verifications, each
/// against the original CPU's records its fixture keeps.
/// </summary>
public sealed class ClipChecks
{
    /// <summary>Classic's fixtures of the original CPU's records, from the repository's root.</summary>
    private static string Fixture(string name) =>
        Path.Combine(Godot.ProjectSettings.GlobalizePath("res://"), "..", "csharp", "test-fixtures", "movement-release", name);

    /// <summary>
    /// Crouched beside a frozen Mochtroid in Botwoon Hallway, she jumps onto it, crouches, stands up into the pipe
    /// above and jumps again: from the Mochtroid where the original CPU had it she passes up through the pipe's
    /// ceiling, and from a pixel lower she does not. Her landing on it, her height and her body's half height as she
    /// stands, and her lowest and last heights match the original CPU's: Classic's Mochtroid Botwoon pipe clip
    /// (#440, <c>--mochtroid-botwoon-clip</c>). The cartridge's pose numbers have no counterpart here.
    /// </summary>
    [Check]
    public void TheFrozenMochtroidPipeClipPassesOnlyWhereTheCartridgeDoes()
    {
        // case,enemyNativeIndex,samusX,samusY,enemyX,enemyY,firstDownFrame,standFrame,finalJumpFrame,landingFrame,
        // landingY,(frame30Pose),frame30Radius,frame30Y,frame31Radius,(frame40Pose),minimumY,finalY,(finalPose)
        string[][] records = [.. File.ReadLines(Fixture("mochtroid-botwoon-440-native.csv")).Skip(1).Select(line => line.Split(','))];
        Expect.Equal(2, records.Length);
        foreach (string[] fields in records)
        {
            int Value(int column) => int.Parse(fields[column], System.Globalization.CultureInfo.InvariantCulture);
            (int samusX, int samusY, int enemyX, int enemyY) = (Value(2), Value(3), Value(4), Value(5));
            (int firstDown, int stand, int finalJump, int landing) = (Value(6), Value(7), Value(8), Value(9));

            // She arrives standing with her feet where the crouch she is put in keeps them, its middle where the
            // cartridge's was.
            int crouchingHalf = 16, standingHalf = 21;
            using var play = new GlitchPlay("rooms/maridia/botwoon_hallway.room",
                PixelPosition.FromWhole(samusX, samusY + crouchingHalf - standingHalf), Facing.Right);
            Samus samus = play.Samus;
            foreach (string equipment in new[] { Equipment.MorphBall, Equipment.HiJumpBoots, Equipment.IceBeam })
                samus.Inventory.Grant(equipment);
            samus.Inventory.SetCapacity(Amounts.Energy, 1499);
            samus.Inventory.Fill(Amounts.Energy);
            samus.BeInvincibleFor(120);
            samus.ChangeState(new CrouchingState());
            samus.Aim = Aim.Up;
            Expect.Equal(samusY, samus.Position.Y.Whole);

            // The Mochtroid of the cartridge's slot three, frozen where the record has it; every other enemy is gone.
            Enemy mochtroid = play.Room.Enemies.Single(enemy => enemy.Name == "Mochtroid4");
            foreach (Enemy other in play.Room.Enemies.Where(enemy => enemy != mochtroid).ToList())
                play.Room.Remove(other);
            mochtroid.Position = PixelPosition.FromWhole(enemyX, enemyY);
            mochtroid.BeginStatus(Enemy.Frozen, 1000);

            int minimumY = samus.Position.Y.Whole;
            var seen = new List<string>();
            for (int frame = 0; frame < 120; frame++)
            {
                var held = new List<GameAction>();
                if (frame < 12 || (frame >= finalJump && frame < finalJump + 12))
                    held.Add(GameAction.Jump);
                if (frame == firstDown)
                    held.Add(GameAction.Down);
                if (frame == stand)
                    held.Add(GameAction.Up);
                play.Step([.. held]);
                minimumY = Math.Min(minimumY, samus.Position.Y.Whole);
                if (frame == landing)
                    seen.Add($"landingY {samus.Position.Y.Whole}");
                // The cartridge refreshes the body's radius as the next update begins, the game as this one ends:
                // the radius in force through the stand update is the one before it, and through the next the one
                // after it.
                if (frame == stand - 1)
                    seen.Add($"frame30Radius {samus.HalfHeight}");
                if (frame == stand)
                    seen.Add($"frame30Y {samus.Position.Y.Whole}; frame31Radius {samus.HalfHeight}");
            }

            seen.Add($"minimumY {minimumY}, finalY {samus.Position.Y.Whole}");
            string expected = string.Join("; ",
                $"landingY {Value(10)}", $"frame30Radius {Value(12)}", $"frame30Y {Value(13)}", $"frame31Radius {Value(14)}",
                $"minimumY {Value(16)}, finalY {Value(17)}");
            Expect.Equal($"{fields[0]}: {expected}", $"{fields[0]}: {string.Join("; ", seen)}");
        }
    }
}
