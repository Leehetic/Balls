using UnityEngine;
using Game.Registries;

namespace Game.Systems
{
	public class BounceSystem
	{
		CollidersRegistry CR;
		MovRegistry MR;
		CollisionBuffer CB;
		
		public void Tick()
		{
			
			foreach(var t in CB.All())
			{
				//отсюда
				Movable SelfBody = MR.Get(t.Self);
				Movable OtherBody = MR.Get(t.Other);
				Vector2 Normal = t.Normal;
				Vector2 RelativeVelocity = t.RelativeVelocity;
				float SelfBounciness = CR.Get(t.Self).bounciness;
				float OtherBounciness = CR.Get(t.Other).bounciness;
				
				float NormalVelocity = Vector2.Dot(RelativeVelocity, Normal);
				
				float VMax = 3f; //test
				
				
				float Bounciness = 0f; 
				if (SelfBounciness * OtherBounciness != 0) Bounciness = Mathf.Min(SelfBounciness, OtherBounciness);
				else Bounciness = NormalVelocity >= VMax ? 0 : SelfBounciness;
				
				//до сюда. Это всё вычисление упругости столкновения
				
				//отсюда
				
				float j = - (1 + Bounciness) * NormalVelocity / (SelfBody.InvMass + OtherBody.InvMass);
				
				SelfBody.linearVelocity -= j * SelfBody.InvMass * Normal;
				OtherBody.linearVelocity += j * OtherBody.InvMass * Normal;
				
				//до сюда. Это всё вычисление итоговых скоростей после столкновения с учётом новой упругости столкновения.
			}
			
			CB.Clear();
		}
		
		public BounceSystem(CollidersRegistry CR_, MovRegistry MR_, CollisionBuffer CB_)
		{
			CR = CR_;
			MR = MR_;
			CB = CB_;
		}
	}
}
