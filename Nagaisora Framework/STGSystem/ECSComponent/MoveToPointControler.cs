using Godot;
using Godot.Collections;

using System;

namespace NagaisoraFramework.STGSystem.ECSComponent
{
	[GlobalClass, Tool]
	public partial class MoveToPointControler : STGComponent
	{
		public Transform Transform;
		public MoveControler MoveControler;
		public MoveVectorCalculater MoveVectorCalculater;

		public Vector2 DestPoint;

		public float Accelerate;

		public override Variant _Get(StringName property)
		{
			throw new NotImplementedException();
		}

		public override Array<Dictionary> _GetPropertyList()
		{
			throw new NotImplementedException();
		}

		public override bool _Set(StringName property, Variant value)
		{
			throw new NotImplementedException();
		}
	}
}
