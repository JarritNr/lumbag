using Godot;

public partial class InteractZone : Node2D
{
    [Export] public Resource DialogueResource { get; set; }
    [Export] public string DialogueCue { get; set; } = "start";

    private Area2D _actionable;

    public override void _Ready()
    {
        _actionable = GetNode<Area2D>("DialogueActionable2D");

        _actionable.Set("dialogue_resource", DialogueResource);
        _actionable.Set("dialogue_cue", DialogueCue);

        _actionable.BodyEntered += OnBodyEntered;
        _actionable.BodyExited += OnBodyExited;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is Player player)
            player.RegisterActionable(_actionable, true);
    }

    private void OnBodyExited(Node2D body)
    {
        if (body is Player player)
            player.RegisterActionable(_actionable, false);
    }
}