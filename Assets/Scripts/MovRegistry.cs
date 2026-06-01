using System.Collections.Generic;
using UnityEngine;

namespace Game.Registries
{
	
	public class MovRegistry
	{
		private Dictionary<int, Movable> regMov = new();
		
		public Movable Register(Rigidbody2D rb, int id, float mass = 1f)
		{
			rb.gravityScale = 0;
			Movable m = new Movable(rb, new MoveIntent(), mass);
			rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
			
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
	public float InelasticSpeed = 6f;
	public float Mass {get; private set;}
	public float InvMass {get; private set;}
	public Rigidbody2D Rb {get; private set;}
	public MoveIntent MI {get; private set;}
	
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
		get => Rb.linearVelocity;
		set => Rb.linearVelocity = value;
	}
	
	public void SetIntent(Vector2 Dir) => MI.SetIntent(Dir);
	
	public Vector2 DrainForce() => MI.DrainForce();
	
	public void AddForce(Vector2 Force) => Rb.AddForce(Force);
	
	public Vector2 position
	{
		get => Rb.transform.position;
		set => Rb.transform.position = value;
	}
	
	public Movable(Rigidbody2D Rb_, MoveIntent MI_, float Mass_ = 1f, float InelasticSpeed_ = 6f)
	{
		InelasticSpeed = InelasticSpeed_;
		Mass = Mass_;
		if (Mass != 0f) InvMass = 1f / Mass;
		else InvMass = 0f;
		Rb = Rb_;
		MI = MI_;
	}
}

public class MoveIntent
{
	public Vector2 IntentDirection {get; private set;}
	public float DefaultForce = 5f;
	
	public MoveIntent(Vector2 dir = default)
	{
		IntentDirection = dir;
	}
	
	public void SetIntent(Vector2 Dir) => IntentDirection = Dir;
	
	public Vector2 DrainForce()
	{
		Vector2 t = IntentDirection * DefaultForce;
		Clear();
		
		return t;
	}
	
	public void Clear()
	{
		IntentDirection = Vector2.zero;
	}
}
	
}
