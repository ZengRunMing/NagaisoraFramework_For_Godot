using Godot;

namespace NagaisoraFramework.STGSystem.ECSystem
{
	using ECSComponent;
	using EntityComponentSystem;

	public class CollisionCheckSystem : ISystem<CollisionCheck>
	{
		public void Execute(CollisionCheck component)
		{
			STGEntity baseSTGEntity = component.BaseSTGEntity;
			STGEntity targetSTGEntity = component.TargetSTGEntity;

			Vector2 baseDetermineOffset = component.BaseEntityDetermineData.DetermineOffset;
			Vector2 targetDetermineOffset = component.TargetEntityDetermineData.DetermineOffset;

			float baseDetermineRadius = component.BaseEntityDetermineData.DetermineRadius;
			float targetDetermineRadius = component.TargetEntityDetermineData.DetermineRadius;

			component.IsCollision = CollisionCheck(baseSTGEntity, targetSTGEntity, baseDetermineOffset, targetDetermineOffset, baseDetermineRadius, targetDetermineRadius);
		}

		/// <summary>
		/// 检查是否与指定的STGComponment产生碰撞，指定判定半径，以及是否加入缩放影响，加入缩放影响即将判定半径乘以组件的缩放值，适用于需要根据组件的缩放来调整碰撞范围的情况，例如当组件被放大时碰撞范围也应该相应增大
		/// </summary>
		/// <param name="baseSTGEntity">自身实体</param>
		/// <param name="targetSTGEntity">目标实体</param>
		/// <param name="baseDetermineRadius">自身判定半径</param>
		/// <param name="targetDetermineRadius">目标判定半径</param>
		/// <param name="scale">是否加入缩放影响, 默认为True</param>
		/// <returns>返回一个Boolean值, 为True则满足碰撞条件</returns>
		public static bool CollisionCheck(STGEntity baseSTGEntity, STGEntity targetSTGEntity, Vector2 baseDetermineOffset, Vector2 targetDetermineOffset, float baseDetermineRadius, float targetDetermineRadius, bool scale = true)
		{
			if (baseSTGEntity is null || baseSTGEntity.Disabled || targetSTGEntity is null || targetSTGEntity.Disabled)
			{
				return false;
			}

			if (baseDetermineRadius <= 0f || targetDetermineRadius <= 0f)
			{
				return false;
			}

			float f = baseDetermineRadius + targetDetermineRadius * (scale ? baseSTGEntity.Scale + targetSTGEntity.Scale : 1f);

			float baseRotation = FrameworkMath.EulerAnglesADS(baseSTGEntity.RotationZ);
			Vector2 baseOffset = baseDetermineOffset * new Vector2(FrameworkMath.Sin(baseRotation), FrameworkMath.Cos(baseRotation));

			float targetRotation = FrameworkMath.EulerAnglesADS(targetSTGEntity.RotationZ);
			Vector2 targetOffset = targetDetermineOffset * new Vector2(FrameworkMath.Sin(targetRotation), FrameworkMath.Cos(targetRotation));

			Vector2 cacule = (baseSTGEntity.Position - targetSTGEntity.Position) - (baseOffset - targetOffset);
			Vector2 AbsCacule = new(Mathf.Abs(cacule.X), Mathf.Abs(cacule.Y));

			if (baseSTGEntity.OriginalScale.X != baseSTGEntity.OriginalScale.Y)
			{
				float angle = Mathf.Atan2(cacule.Y, cacule.X) * 57.29578f - baseSTGEntity.RotationZ - 90f;
				float adsAngle = FrameworkMath.EulerAnglesADS(angle);

				float num1 = Mathf.Pow(cacule.X * cacule.X + cacule.Y * cacule.Y, 0.5f) * FrameworkMath.Cos(adsAngle);
				float num2 = Mathf.Pow(cacule.X * cacule.X + cacule.Y * cacule.Y, 0.5f) * FrameworkMath.Sin(adsAngle);
				if (num1 / f * (num1 / f) + num2 / f * (num2 / f) < 1f)
				{
					return true;
				}
			}
			else
			{
				if (AbsCacule.Y < f && AbsCacule.X < f && f * f > cacule.Y * cacule.Y + cacule.X * cacule.X)
				{
					return true;
				}
			}

			return false;
		}
	}
}
