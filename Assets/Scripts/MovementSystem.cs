using UnityEngine;
using Game.Registries;
using Box2D.Adapter;

namespace Game.Systems
{
	public class MovementSystem
	{
		private Box2DAdapter adapter;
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
			
			adapter.Step(dt);
		}
		
		public MovementSystem(MovRegistry MR_, Box2DAdapter Adapter)
		{
			MR = MR_;
			adapter = Adapter;
		}
	}
}
