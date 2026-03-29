using UnityEngine;
using Game.Registries;
using Game.Systems;

namespace Game.Factories
{
public class PlayersFactory
{
    private PlayersRegistry PR;
	private MovRegistry MR;
	private InputSystemsRegistry IR;
	private ObjectsFactory OF;
	
	public int CreateHumanPlayer(Vector2 pos, float scale = 1.5f)
	{
		HumanController tController = new(MR);
		int id = PR.Register(tController);
		
		PlayerInputSystem PIS = new(PR);
		IR.Register(PIS);
		
		int ObjId = OF.AddCircle(pos, scale);
		
		tController.Bind(ObjId);
		PIS.Bind(id);
		
		return id;
	}
	
	public int CreateAIPlayer(Vector2 pos, float scale = 1.5f)
	{
		AIController tController = new(MR);
		int id = PR.Register(tController);
		
		ArtificialInputSystem AIS = new(PR);
		IR.Register(AIS);
		
		int ObjId = OF.AddCircle(pos, scale);
		
		tController.Bind(ObjId);
		AIS.Bind(id);
		
		return id;
	}
	
	public PlayersFactory(PlayersRegistry PR_, MovRegistry MR_, InputSystemsRegistry IR_, ObjectsFactory OF_)
	{
		PR = PR_;
		MR = MR_;
		IR = IR_;
		OF = OF_;
	}
}
}
