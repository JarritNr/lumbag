using Godot;
using System;
using DialogueManagerRuntime;

public partial class DialogueInteractable : Area2D
{
	[Export] public Resource DialogueResource { get; set; }
	[Export] public string StartTitle { get; set; }

	private bool _playerNearby = false;
	private bool _dialogueActive = false;
	private Node2D _player;
	private CanvasItem _talkPrompt;

	public override void _Ready()
	{
		ProcessMode = ProcessModeEnum.Always;

		BodyEntered += OnBodyEntered;
		BodyExited += OnBodyExited;

		DialogueManager.DialogueStarted += OnDialogueEntered;
		DialogueManager.DialogueEnded += OnDialogueEnded;
	}

	public override void _ExitTree()
	{
		DialogueManager.DialogueStarted -= OnDialogueEntered;
		DialogueManager.DialogueEnded -= OnDialogueEnded;
	}

	private void OnBodyEntered(Node2D body)
	{
		if (body.Name == "player")
		{
			_player = body;
			_playerNearby = true;

			_talkPrompt = _player.GetNodeOrNull<CanvasItem>("talkPrompt");
			if (_talkPrompt != null && !_dialogueActive)
			{
				_talkPrompt.Visible = true;
			}
		}
	}

	public override void _Process(double delta)
	{
		if (_dialogueActive || !_playerNearby) return;

		if (Input.IsActionJustPressed("interact"))
		{
			if (DialogueResource == null)
			{
				GD.PrintErr("Kein DialogueResource zugewiesen!");
				return;
			}
			DialogueManager.ShowDialogueBalloon(DialogueResource, StartTitle);
		}
	}

	private void OnBodyExited(Node2D body)
	{
		if (body == _player)
		{
			HidePrompt();
			_playerNearby = false;
			_player = null;
		}
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (_dialogueActive || !_playerNearby) return;

		if (@event.IsActionPressed("interact") && !@event.IsEcho())
		{
			if (DialogueResource == null)
			{
				GD.PrintErr("Kein DialogueResource zugewiesen!");
				return;
			}

			HidePrompt();
			GetViewport().SetInputAsHandled();
			DialogueManager.ShowDialogueBalloon(DialogueResource, StartTitle);
		}
	}

	private void OnDialogueEntered(Resource dialogueResource)
	{
		if (DialogueResource != null && dialogueResource != DialogueResource) return;

		_dialogueActive = true;
		HidePrompt();
		GD.Print(ProcessMode);
		if(_player is Player playerScript) playerScript._playerMovementEnabled = false;
	}

	private void OnDialogueEnded(Resource dialogueResource)
	{
		if (DialogueResource != null && dialogueResource != DialogueResource) return;

		_dialogueActive = false;
		if(_player is Player playerScript) playerScript._playerMovementEnabled = true;
		if (_playerNearby && _talkPrompt != null)
		{
			_talkPrompt.Visible = true;
		}
	}

	private void HidePrompt()
	{
		if (_talkPrompt != null)
		{
			_talkPrompt.Visible = false;
		}
	}
}
