using Content.Shared._QB.Shuttles.Systems;

namespace Content.Shared._QB.Shuttles.Components;

[RegisterComponent, Access(typeof(SharedAutomatedShuttleSystem))]
public sealed partial class AutomatedShuttleDestinationComponent : Component
{
    [DataField(required: true)]
    public string StationName;
}