using Content.Shared._QB.Shuttles.Systems;

namespace Content.Shared._QB.Shuttles.Components;

/// <summary>
/// Added to a shuttle which automatically moves between stops at regular intervals. Once it reaches the end, it loops back to the first.
/// </summary>
[RegisterComponent, Access(typeof(SharedAutomatedShuttleSystem)), AutoGenerateComponentPause] // No networking. Client only needs to know this exists, nothing else.
public sealed partial class AutomatedShuttleComponent : Component
{
    /// <summary>
    /// List of stops that the shuttle is travelling to.
    /// </summary>
    [DataField]
    public List<AutomatedShuttleStopInfo> Stops = new();

    /// <summary>
    /// Stop that the shuttle currently believes it is at. If it is negative, then it will go to the first stop.
    /// </summary>
    [DataField]
    public int CurrentStop = -1;

    /// <summary>
    /// When the shuttle will next take off. This does not include the DefaultStartupTime
    /// </summary>
    [DataField]
    public TimeSpan NextDeparture;
}

[DataDefinition]
public sealed partial record AutomatedShuttleStopInfo
{
    /// <summary>
    /// Name of the destination station for this stop (set in the AutomatedShuttleDestinationComponent)
    /// </summary>
    [DataField(required: true)]
    public string DestinationStation;

    /// <summary>
    /// Docking priority tag of the dock to land at.
    /// </summary>
    [DataField]
    public string? DestinationDock;

    /// <summary>
    /// If true, and DestinationDock is specified, the shuttle will skip this stop if it cannot dock at a priority dock.
    /// </summary>
    [DataField]
    public bool PriorityRequired = false;

    /// <summary>
    /// How long it will take the shuttle to reach this stop from the previous stop.
    /// </summary>
    [DataField]
    public float TravelTime = 0f;

    /// <summary>
    /// How long the shuttle will wait at this stop before departing.
    /// </summary>
    [DataField]
    public float WaitTime = 0f;
}

/// <summary>
/// Function that determines what entities are allowed to travel to a stop.
/// </summary>
[ImplicitDataDefinitionForInheritors]
public abstract partial class AutomatedShuttleStopWhitelist
{
    
}