using Godot;

public partial class Global : Node
{
	public static Global Instance { get; private set; }
	
	public bool isSinglePlayer { get; set; } = true;

	public override void _Ready()
	{
		Instance = this;
	}
}
