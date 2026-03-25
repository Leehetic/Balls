using UnityEngine;
using Game.Registries;

namespace Game.Systems
{
	public class MovementSystem
	{
		private MovRegistry MR;
		
		public void Tick(float dt)
		{
			foreach (Movable m in MR.All())
			{
				var t = m.MI.Force;
				m.AddForce(t);
				
				Vector2 Acceleration = m.DrainForce() * m.InvMass;
				
				m.linearVelocity += Acceleration * dt;
				
				m.MI.Clear();
			}
		}
		
		public MovementSystem(MovRegistry MR_)
		{
			MR = MR_;
		}
	}
}
