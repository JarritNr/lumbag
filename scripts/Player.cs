using Godot;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public partial class Player : CharacterBody2D
{
    [Export] public int Speed {get;set;} = 100;
    [Export] public AnimatedSprite2D _playerSprite;
    [Export] public Sprite2D TalkPrompt { get; set; }

    private readonly List<Area2D> _nearbyActionables = new(); 
    private bool _isInDialogue = false;
    private Inventory _inventory;

    public override void _Ready()
    {
        _inventory = GetNode<Inventory>("Inventory");
        if (TalkPrompt != null) TalkPrompt.Visible = false;

        var dialogueManager = GetNodeOrNull("/root/DialogueManager");
        if (dialogueManager != null)
        {
            dialogueManager.Connect("dialogue_ended", Callable.From<Resource>(OnDialogueEnded));
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_isInDialogue) {
            Velocity = Vector2.Zero;
            MoveAndSlide();
            update_animation(Vector2.Zero);
            return;
        }
        Vector2 InputDirection = Input.GetVector("left", "right", "up", "down");
        Velocity = InputDirection * Speed;
        MoveAndSlide();
        update_animation(InputDirection);
        
    }

    public void update_animation(Vector2 direction)
    {
        if(direction != Vector2.Zero)
        {
            if(Mathf.Abs(direction.X) > 0)
            {
                _playerSprite.FlipH = direction.X < 0;
                _playerSprite.Play("walk_s");
            }
            else if(direction.Y < 0) _playerSprite.Play("walk_u");
            else if(direction.Y > 0) _playerSprite.Play("walk_d");
        }
        else
        {
            String currentAnimation = _playerSprite.Animation;

            if (!currentAnimation.StartsWith("idle_"))
            {
                String suffix = currentAnimation.Substring(currentAnimation.Length - 1);
                _playerSprite.Play("idle_" + suffix);
            }
        }
    }

    private void _on_yoink_area_entered(Area2D area)
    {
        if (area is ItemWorld loot)
        {
            ItemData data = loot.data;
            bool success = _inventory.AddItem(data);

            if (success) loot.Collect();
        }
    }

    public override void _Input(InputEvent @event){
        if (@event.IsActionPressed("interact") && !_isInDialogue && _nearbyActionables.Count > 0)
        {
            GD.Print("Interaktion gestartet");
            _isInDialogue = true;
            if (TalkPrompt != null) TalkPrompt.Visible = false;

            Area2D target = GetClosestActionable();
            target.Call("action");
            GetViewport().SetInputAsHandled();
        }
    }

    public void RegisterActionable(Area2D actionable, bool entered)
    {
        if (entered) {
            if (!_nearbyActionables.Contains(actionable)){
                _nearbyActionables.Add(actionable);
            }
        }
        else _nearbyActionables.Remove(actionable);


        UpdatePromptVisibility();
    }

    private void OnDialogueEnded(Resource _resource)
    {
        _isInDialogue = false;
        UpdatePromptVisibility();
    }

    private void UpdatePromptVisibility(){
        if (TalkPrompt != null) TalkPrompt.Visible = !_isInDialogue && _nearbyActionables.Count > 0;
    }

    private Area2D GetClosestActionable()
    {
        Area2D closest = _nearbyActionables[0];
        float minDist = GlobalPosition.DistanceSquaredTo(closest.GlobalPosition);

        foreach (var area in _nearbyActionables)
        {
            float dist = GlobalPosition.DistanceSquaredTo(area.GlobalPosition);
            if (dist < minDist)
            {
                minDist = dist;
                closest = area;
            }
        }

        return closest;
    }
}
