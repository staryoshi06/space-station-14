using System.Runtime.CompilerServices;
using Content.Server.Shuttles.Components;
using Content.Shared._QB.Shuttles.Components;
using Content.Shared._QB.Shuttles.Systems;

namespace Content.Server._QB.Shuttles.Systems;

public sealed partial class AutomatedShuttleSystem : SharedAutomatedShuttleSystem
{
    [Dependency] public readonly ISawmill _logging = default!;

    public override void Initialize()
    {
        base.Initialize();

    }
    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        var query = EntityQueryEnumerator<AutomatedShuttleComponent, ShuttleComponent, TransformComponent>();
    }
}
