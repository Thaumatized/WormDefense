using Godot;

public partial class SnakeSegment : RigidBody3D
{
	
	[Export]
	public Node3D visualRoot;

	public Player player;

	public SnakeLocomotionState locomotionState;
	[Export]
	public Turret turret;
}
