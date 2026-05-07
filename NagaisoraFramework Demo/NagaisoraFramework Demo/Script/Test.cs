using Godot;
using ImGuiNET;
using NagaisoraFramework;
using NagaisoraFramework.DataSystem;
using NagaisoraFramework.MediaSystem;
using NagaisoraFramework.STGSystem;
using NagaisoraFramework.STGSystem.ECSComponent;
using System;
using System.Drawing;
using System.IO;

[GlobalClass]
public partial class Test : Node
{
	[Export]
	public AudioStreamWav AudioStreamWav;

	[Export]
	public BGMControler BGMControler;

	[Export]
	public MidiPianoFormViewer MidiPianoFormViewer;

	[Export]
	public string DeviceName;

	[Export]
	public string path;

	[Export]
	public TextureRect TextureRect;

	[Export]
	public STGControler STGControler;

	[Export]
	public InputSystem InputSystem;
	[Export]
	public ClockSystem ClockSystem;

	[Export]
	public STGEntity STGEntity;

	[Export]
	public Texture2D Texture;

	[Export]
	public PackedScene PackedScene;

	public override void _Ready()
	{
		//MidiPianoFormViewer.MidiControler = BGMControler.MidiControler;

		//InputSystem.SetGUIKeyConfig(KeyConfig.Default);

		////MainSystem.ConfigData = ConfigData.Default;
		////MainSystem.ConfigData.ResolutionX = 1660;
		////MainSystem.ConfigData.ResolutionY = 1200;
		////MainSystem.ConfigData.DrawMode = 3;

		////MainSystem.SetResolution();

		////File.WriteAllBytes(Path.Combine(MainSystem.DataPath, $"output.dat"), AudioStreamWav.Data);

		////byte[] bytes = File.ReadAllBytes(Path.Combine(MainSystem.DataPath, $"output.dat"));

		////AudioStreamWav wav = new()
		////{
		////	Format = AudioStreamWav.FormatEnum.Qoa,
		////	MixRate = 44100,
		////	Stereo = true,
		////	Data = bytes,
		////};

		////WaveBGMData waveBGMData = new(wav, TimeSpan.Zero, new TimeSpan(0, 0, 0, 14, 285), new TimeSpan(0, 0, 2, 20, 0));

		////BGMControler.AudioControler.SetAudioData(waveBGMData);
		////BGMControler.AudioControler.Play();

		////ConfigData configData = ConfigData.Default;

		////byte[] bytes = configData.ToBinary();
		////File.WriteAllBytes(Path.Combine(MainSystem.DataPath, "Config.cfg"), bytes);

		////Image image = new();
		////image.LoadPngFromBuffer(File.ReadAllBytes(Path.Combine(MainSystem.DataPath, "test.png")));
		////ImageTexture imageTexture = ImageTexture.CreateFromImage(image);

		//BGMControler.MidiControler.SetOutputDevice(DeviceName);
		//BGMControler.MidiControler.SetMidiFile(path);
		//BGMControler.MidiControler.Play();

		//ImGui.CreateContext();

		//InputSystem = new(KeyConfig.Default);
		//ClockSystem = new();

		//AddChild(InputSystem);
		//AddChild(ClockSystem);

		//STGControler = new("default", InputSystem, ClockSystem, Vector2I.One * 512);

		//STGControler.BackgroundViewport.AddChild(PackedScene.Instantiate());

		//AddChild(STGControler);

		////PackedScene packedScene = new();
		////packedScene.Pack(STGControler);

		//TextureRect = new()
		//{
		//	Texture = STGControler.OutputViewport.GetTexture(),
		//	Size = Vector2.One * 512,
		//	Position = Vector2.One * 50,
		//};

		//AddChild(TextureRect);

		//STGEntity entity = STGControler.NewEntity<STGEntity>("test");

		//SpriteRenderComponent component = new();

		//entity.AddComponent(component);

		//component.Texture = Texture;

		STGEntity = new();

		DetermineData component0 = new();
		DetermineData component1 = new();
		CollisionCheck component2 = new();

		STGEntity.AddComponent(component0);
		STGEntity.AddComponent(component1);
		STGEntity.AddComponent(component2);

		AddChild(STGEntity);
	}

	public override void _Process(double delta)
	{
		//label.Position += (Vector2.One * (float)delta);

		//ImGui.NewFrame();

		//ImGui.Begin("Hello ImGUI");
		
		//ImGui.Text("This is a test window.");
		
		//if (ImGui.Button("Click Me"))
		//{
		//	GD.Print("Button Clicked!");
		//}
		
		//ImGui.End();

		//ImGui.Render();
	}
}
