using UnityEngine;
using System.Collections.Generic;



namespace Game.Systems
{
	public class CollisionBuffer
	{
		private List<CollisionInfo> collisions = new();
		
		public void Register(CollisionInfo CI) => collisions.Add(CI);
		
		public IEnumerable<CollisionInfo> All() => collisions;
		
		public void Clear() => collisions.Clear();
	}
	
	public readonly struct CollisionInfo
	{
		public readonly int Self;
		public readonly int Other;
		public readonly Vector2 Normal;
		public readonly Vector2 RelativeVelocity;
		
		public CollisionInfo(int self, int other, Vector2 normal, Vector2 relativeSpeed)
		{
			Self = self;
			Other = other;
			Normal = normal;
			RelativeVelocity = relativeSpeed;
		}
	}
}
