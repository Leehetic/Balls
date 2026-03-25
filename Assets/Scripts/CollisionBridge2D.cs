using UnityEngine;
using Game.Systems;
using Game.Registries;

public class CollisionBridge2D : MonoBehaviour
{
	private CollisionBuffer CB;
	private CollidersRegistry CR;
	private int Self;
	
	public void Init(int id, CollisionBuffer CB_, CollidersRegistry CR_)
	{
		CB = CB_;
		CR = CR_;
		Self = id;
	}
	
	private void OnCollisionEnter2D(Collision2D collision)
	{
		Collider2D other = collision.collider;
		int otherID = CR.GetID(other);
		if (otherID < Self) return;
		Vector2 relativeVelocity = collision.relativeVelocity;
		ContactPoint2D contact = collision.GetContact(0);
		Vector2 normal = contact.normal;
		
		CB.Register(new CollisionInfo(Self, otherID, normal, relativeVelocity));
	}


}