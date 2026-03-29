using UnityEngine;
using System.Collections.Generic;
using Game.Registries;
using Game.Factories;
using Game.Systems;
using Testing;

public class BootsTrapper : MonoBehaviour
{
	[SerializeField] private SpritesRegistry regSpr;
	
	private MovRegistry regMov;
	private PlayersRegistry regPl;
	private ObjectsRegistry regObj;
	private CollidersRegistry regCol;
	private InputSystemsRegistry regInpSys;
	
	private CollisionBuffer bufCol;
	
	private ObjectsFactory facObj;
	private PlayersFactory facPl;
	private AdditionalFunctions TestFuncs; //Функции для теста
	
	private MovementSystem sysMov;
	private BounceSystem sysBounce;
	private CameraSystem sysCamera;
	private InputSystem sysInp;
    
	// Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
		regSpr.Init();
		
		regCol = new();
		regMov = new();
		regObj = new();
		regPl = new(regMov);
		regInpSys = new();
		
		bufCol = new();
		
		facObj = new(regMov, regSpr, regObj, regCol, bufCol);
		facPl = new(regPl, regMov, regInpSys, facObj);
		TestFuncs = new(facObj);
		
		sysMov = new(regMov);
		sysInp = new(regInpSys);
		sysBounce = new(regCol, regMov, bufCol);
		sysCamera = new(regObj);
		
		Physics2D.simulationMode = SimulationMode2D.Script;
		
		TestFuncs.CreateRectangleRoom(40, 40);
		
		facPl.CreateHumanPlayer(new Vector2(-10, 0));
		facPl.CreateAIPlayer(new Vector2(10, 0));
		facPl.CreateAIPlayer(new Vector2(0, 10));
		facPl.CreateAIPlayer(new Vector2(0, -10));
		sysCamera.BindCameraTo(4);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
		int Substeps = 8;
		float dt = Time.fixedDeltaTime;
		for(int i = 0; i < Substeps; i++)
		{
			sysInp.Tick(dt);
			sysMov.Tick();
			Physics2D.Simulate(dt / (float)Substeps);
			sysBounce.Tick();
			sysCamera.Tick();
		}
		
    }
}
