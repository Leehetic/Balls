using UnityEngine;
using System.Collections.Generic;
using Game.Primitives;

namespace Game.Registries
{
	public class ObjectsRegistry
	{
		private Dictionary<int, Shape> shapes = new();
		
		public Shape Get(int num) => shapes[num];
		
		public IEnumerable<KeyValuePair<int, Shape>> All() => shapes;
		
		public int Register(Shape shape)
		{
			int id = shapes.Count; //Очевидные потенциальные проблемы с коллизией. Жизненно необходимо это исправить позднее!
			shapes.Add(id, shape);
			return id;
		}
	}
}


