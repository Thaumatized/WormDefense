using System.Collections.Generic;
using Godot;

public partial class Tunnel : Area3D
{
    private static List<Tunnel> tunnels = new List<Tunnel>();
    [Export]
    public Vector3I exitDirection;

    public override void _EnterTree() {
        tunnels.Add(this);
        base._EnterTree();
        BodyEntered += seeSomething;
    }

    public Tunnel getNextTunnel()
    {
        return tunnels[(tunnels.IndexOf(this)+1) % tunnels.Count];
    }
    public void seeSomething(Node3D body){
        if(body.Name == "HeadSegment")
        {
            body.GetParent<Player>().goToTunnel(this);
        }
    }
}