using UnityEngine;
using System.Collections.Generic;

namespace Game.Registries
{
	public class CollidersRegistry
	{
		private Dictionary<int, Collider2D> cols = new();
		private Dictionary<Collider2D, int> ids = new();
		
		public Collider2D Register(Collider2D col, float bounciness, int id)
		{
			PhysicsMaterial2D mat = new();
			mat.bounciness = bounciness;
			mat.friction = 0f;
	
			col.sharedMaterial = mat;
			
			cols.Add(id, col);
			ids.Add(col, id);
			return col;
		}
		
		public IEnumerable<KeyValuePair<int, Collider2D>> All() => cols;
		
		public Collider2D Get(int num) => cols[num];
		
		public int GetID(Collider2D col) => ids[col];
	}
}