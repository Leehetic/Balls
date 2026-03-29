using UnityEngine;
using Game.Systems;
using System.Collections.Generic;

namespace Game.Registries
{
	public class InputSystemsRegistry
	{
		private Dictionary<int, InputBase> InputSystems = new();
		
		public InputBase Get(int num) => InputSystems[num];
		
		public void Register(InputBase IB)
		{
			int id = InputSystems.Count; //Возможна коллизия
			InputSystems.Add(id, IB);
		}
		
		public Dictionary<int, InputBase> All() => InputSystems;
	}
}