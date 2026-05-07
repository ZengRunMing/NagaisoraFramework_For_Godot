using Godot;
using Godot.Collections;

using NagaisoraFramework;
using NagaisoraFramework.DataSystem;

using System.IO;

[Tool, GlobalClass]
public partial class Test2 : Node
{
	[Export]
	public Array<Texture2D> Images = [];

	[Export]
	public string DataName = "Bullet";

	[Export]
	public Array<Texture2D> ReadImages = [];

	[ExportToolButton("Test")]
	public Callable TestButton => Callable.From(Test);

	public ImagePackData ImagePackData;

	public void Test()
	{
		ImagePackData = new(DataName);

		int i = 0;

		foreach (var item in Images)
		{
			ImagePackData.Add(i.ToString(), item.GetImage());
			i++;
		}

		byte[] binary = ImagePackData.ToBinary();

		File.WriteAllBytes(Path.Combine(DataPathHelper.LocalPath, "test.ipd"), binary);

		ImagePackData readPackData = ImagePackData.FromBinary(binary);

		ReadImages.Clear();

		foreach (var item in readPackData.ImageDatas)
		{
			ReadImages.Add(item.Value.Texture);
		}
	}
}
