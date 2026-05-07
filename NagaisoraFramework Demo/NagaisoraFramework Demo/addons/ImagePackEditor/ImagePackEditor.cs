#if TOOLS
using Godot;
using static Godot.EditorDock;

[Tool]
public partial class ImagePackEditor : EditorPlugin
{
	public EditorDock Dock { get; set; }

	public override void _EnterTree()
	{
		var DockScene = GD.Load<PackedScene>("res://addons/ImagePackEditor/Dock.tscn").Instantiate<Control>();

		Dock = new EditorDock();
		Dock.AddChild(DockScene);

		Dock.Title = "My Dock";
		Dock.Size = new Vector2(1440, 1080);

		Dock.DefaultSlot = EditorDock.DockSlot.None;

		Dock.AvailableLayouts = DockLayout.Horizontal | DockLayout.Floating;

		AddDock(Dock);
	}

	public override void _ExitTree()
	{
		RemoveDock(Dock);
		Dock.QueueFree();
	}
}
#endif
