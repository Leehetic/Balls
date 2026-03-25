using UnityEngine;
using System.Collections.Generic;

namespace Game.Registries
{
	public class PlayersRegistry
	{
		private MovRegistry MR;
		
		private Dictionary<int, Controller> controllers = new();
		
		public Controller Register()
		{
			int id = controllers.Count;
			var tController = new HumanController(MR);
			controllers.Add(id, tController); //Тоже возможна коллизия.
			
			return tController;
		}
		
		public Controller Get(int num) => controllers[num];
		
		public PlayersRegistry(MovRegistry MR_) => MR = MR_;
	}
	
	public class Controller
	{
		private MovRegistry MR;
		private int ControlledID;
		
		public void Bind(int num) => ControlledID = num;
		
		public void SetIntent(Vector2 dir)
		{
			var intent = MR.GetIntent(ControlledID);
			
			float ForceValue = 5f; //test
			intent.Force = dir * ForceValue;
		}
		
		public Controller(MovRegistry MR_)
		{
			MR = MR_;
		}
	}
	
	public class HumanController : Controller
	{
		public HumanController(MovRegistry MR_) : base(MR_) {}
	}

	public class AIController : Controller
	{
		public AIController(MovRegistry MR_) : base(MR_) {}
	}
}