using Engine.Mods;

namespace Engine.Actors;

/// <content>What mods' code is offered of a shot that is no member as it stands.</content>
public partial class Projectile
{
    /// <summary>Ends it where it is, leaving what its data says it leaves.</summary>
    [ForMods("end_now")]
    private void EndNow() => End(Room);
}
