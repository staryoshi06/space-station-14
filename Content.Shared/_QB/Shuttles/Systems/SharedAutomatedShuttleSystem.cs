using Content.Shared.Shuttles.Components;
using Content.Shared._QB.Shuttles.Components;

namespace Content.Shared._QB.Shuttles.Systems;

public abstract partial class SharedAutomatedShuttleSystem : EntitySystem
{
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<AutomatedShuttleComponent, ComponentStartup>(OnShuttleStartup);
    }
    private void OnShuttleStartup(EntityUid uid, AutomatedShuttleComponent component, ComponentStartup args)
    {
        EnsureComp<PreventPilotComponent>(uid);
    }
}
