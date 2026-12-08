using Godot;
using System;
using System.Collections.Generic;

public partial class PatrolComponent : Node
{
	//Waypoints mit Zielkoordinate und Wartezeit
	public struct Wp{
		public Vector2 Destination;
		public double Waittime;

		public Wp(Vector2 destination, double waittime){
			this.Destination = destination;
			this.Waittime = waittime;
		}
	}

	[Export] private float moveSpeed = 60.0f;
	[Export] private double refreshTime = 0.2;
	[Export] private double defaultWaittime = 2.0;
	[Export] private bool loopPatrol = true;
	[Export] private bool useRelativeOffsets = true;
	[Export] private Vector3[] patrolPointsConfig = Array.Empty<Vector3>();

	private Queue<Wp> patrolPoints = new Queue<Wp>();
	private Npc _parent;
	private Wp currentWp;
	private Vector2 direction;
	private AnimatedSprite2D npcSprite;
	private String animationSuffix = "d";
	private double _timeSinceLastUpdate;
	private double _timeSinceWpReached;
	private bool _wpReached = false;
	private bool _hasActiveWP = false;

	public override void _Ready()
	{
		_parent = GetParent<Npc>();
		npcSprite = _parent.GetNode<AnimatedSprite2D>("sprite");

		Vector2 origin = _parent.GlobalPosition;

		foreach (Vector3 point in patrolPointsConfig){
			Vector2 target = useRelativeOffsets 
				? new Vector2(origin.X + point.X, origin.Y + point.Y)
				: new Vector2(point.X, point.Y);
			
			float pointWaittime = point.Z;
			patrolPoints.Enqueue(new Wp(target, pointWaittime));
		}

		if (patrolPoints.Count > 0){
			ProcessNextWp();
		}
		else{
			_parent.Velocity = Vector2.Zero;
			UpdateAnimation();
		}

	}

	private void addWp(float x, float y, double time){
		patrolPoints.Enqueue(new Wp(new Vector2(x, y), time));
	}

	private void ProcessNextWp(){
		if(patrolPoints.Count == 0){
			_hasActiveWP = false;
			_parent.Velocity = Vector2.Zero;
			UpdateAnimation();
			return;
		}

		if(loopPatrol) patrolPoints.Enqueue(patrolPoints.Peek());

		currentWp = patrolPoints.Dequeue();
		Vector2 toTarget = currentWp.Destination - _parent.GlobalPosition;

		if (toTarget.Length() < 5.0f)
		{
			_wpReached = true;
			_hasActiveWP = true;
			_parent.Velocity = Vector2.Zero;
			return;
		}

		direction = toTarget.Normalized();
		_parent.Velocity = direction * moveSpeed;
		_hasActiveWP = true;
		UpdateAnimation();
	}

public override void _PhysicsProcess(double delta)
	{
		if (!_hasActiveWP)
		{
			return;
		}

		if (!_wpReached)
		{
			if (_parent.GlobalPosition.DistanceTo(currentWp.Destination) < 5.0f)
			{
				_wpReached = true;
				_parent.Velocity = Vector2.Zero;
				UpdateAnimation();
			}
			else
			{
				Vector2 toTarget = currentWp.Destination - _parent.GlobalPosition;
				direction = toTarget.Normalized();
				_parent.Velocity = direction * moveSpeed;
				_parent.MoveAndSlide();
			}
		}

		_timeSinceLastUpdate += delta;
		if (_timeSinceLastUpdate > refreshTime)
		{
			UpdateAnimation();
			_timeSinceLastUpdate = 0;
		}

		if (_wpReached)
		{
			_parent.Velocity = Vector2.Zero;
			_timeSinceWpReached += delta;
			if (_timeSinceWpReached > currentWp.Waittime)
			{
				_wpReached = false;
				_timeSinceWpReached = 0.0;
				ProcessNextWp();
			}
		}
	}

	public void UpdateAnimation()
	{
		if (npcSprite == null || string.IsNullOrEmpty(animationSuffix)) return;

		if (_parent.Velocity == Vector2.Zero)
		{
			npcSprite.Play($"idle_{animationSuffix}");
			return;
		}

		if (Mathf.Abs(direction.X) > 0.5f)
		{
			animationSuffix = "s";
			npcSprite.FlipH = direction.X < 0;
		}
		else
		{
			animationSuffix = direction.Y > 0 ? "d" : "u";
		}

		npcSprite.Play($"walk_{animationSuffix}");
	}
}

