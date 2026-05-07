using Godot;

using Melanchall.DryWetMidi.Multimedia;

using NagaisoraFramework.MediaSystem;

public partial class Main : Node2D
{
	[Export]
	public BGMControler BGMControler;

	[Export]
	public string DeviceName;
	[Export]
	public string path;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		OutputDevice[] devices = MidiControler.ListMidiOutDevices();

		GD.Print("Midi Out Device List:");
		foreach (OutputDevice device in devices)
		{
			GD.Print(device.Name);
		}

		BGMControler.MidiControler.SetOutputDevice(DeviceName);
		BGMControler.MidiControler.SetMidiFile(path);
		BGMControler.MidiControler.Play();
	}
}
