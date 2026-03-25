using System.Collections.Generic;
using UnityEngine;
using Box2D.NET;
using Box2D.Adapter;

namespace Game.Registries
{
	
	public class MovRegistry
	{
		private Dictionary<int, Movable> regMov = new();
		
		public Movable Register(B2ShapeId shape, int id, float mass = 1f)
		{
			Movable m = new Movable(shape, new MoveIntent(), mass);
			
			regMov.Add(id, m);
			return m;
		}
		
		public IEnumerable<Movable> All() => regMov.Values;
		
		public void SetV(int num, Vector2 V) => regMov[num].linearVelocity = V;
		
		public MoveIntent GetIntent(int id) => regMov[id].MI;
		
		public Movable Get(int id) => regMov[id];
	}
	
	
public class Movable
{
	public float Mass;
	public float InvMass;
	public B2ShapeId Id;
	public MoveIntent MI;
	
	public Vector2 AccumulatedForce 
	{
		get; 
		private set;
	}
	
	public Vector2 DrainForce()
	{
		Vector2 f = AccumulatedForce;
		AccumulatedForce = Vector2.zero;
		return f;
	}
	
	public void AddForce(Vector2 Force_) => AccumulatedForce += Force_;
	
	public Vector2 linearVelocity
	{
		get => Box2DAdapter.GetVelocity(Id);
		set => Box2DAdapter.SetVelocity(value, Id);
	}
	
	public Vector2 position
	{
		get => Box2DAdapter.GetPosition(Id);
		set => Box2DAdapter.SetPosition(value, Id);
	}
	
	public Movable(B2ShapeId Id_, MoveIntent MI_, float Mass_ = 1f)
	{
		Mass = Mass_;
		if (Mass != 0f) InvMass = 1f / Mass;
		else InvMass = 0f;
		Id = Id_;
		MI = MI_;
	}
}

public class MoveIntent
{
	public Vector2 Force;
	
	public MoveIntent(Vector2 force = default)
	{
		Force = force;
	}
	
	public void Clear()
	{
		Force = Vector2.zero;
	}
}
	
}
