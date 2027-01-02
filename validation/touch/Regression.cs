using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Game;
using Game.Common;
using Game.GUI;
using Game.GUI.Mobile;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Input.Touch;
using XnaInput;

class Regression : IServiceProvider
{
	static GnomanEmpire game;
	static TileSelectionManager selection;
	static MobileUI ui;
	static int passed, failed;
	static T Bare<T>() => (T)RuntimeHelpers.GetUninitializedObject(typeof(T));
	static FieldInfo Field(Type type, string name)
	{
		for (; type != null; type = type.BaseType)
		{
			FieldInfo field = type.GetField(name, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static);
			if (field != null) return field;
		}
		throw new Exception("Missing field " + name);
	}
	static void Set(object obj, string name, object value) => Field(obj is Type t ? t : obj.GetType(), name).SetValue(obj is Type ? null : obj, value);
	static object Get(object obj, string name) => Field(obj.GetType(), name).GetValue(obj);
	static object Call(object obj, string name, params object[] args) => obj.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(obj, args);
	public object GetService(Type type) => null;
	static void Check(bool condition, string reason = "assertion failed") { if (!condition) throw new Exception(reason); }
	static void Test(string name, Action action)
	{
		try { Reset(); action(); Console.WriteLine("PASS " + name); passed++; }
		catch (Exception ex) { Console.WriteLine("FAIL " + name + ": " + ex); failed++; }
	}

	static void Setup(string content)
	{
		game = Bare<GnomanEmpire>();
		Set(typeof(GnomanEmpire), "mInstance", game);
		game.Content = new ContentManager(new Regression(), content);
		var device = Bare<GraphicsDevice>();
		Set(device, "<PresentationParameters>k__BackingField", new PresentationParameters { BackBufferWidth = 1080, BackBufferHeight = 2400 });
		Set(game, "_graphicsDeviceService", new MappingGraphicsService(device));
		Set(game, "mState", Enum.Parse(typeof(GnomanEmpire).GetNestedType("GameState", BindingFlags.Public | BindingFlags.NonPublic), "SinglePlayerGame"));
		Set(game, "mSettings", Bare<GameSettings>());
		Set(game.Settings, "mUIScale", 3f);
		game.Settings.ScreenWidth = 1080; game.Settings.ScreenHeight = 2400;
		Set(game, "mGlobalRand", new Random(10));
		Set(game, "mAudioManager", Bare<AudioManager>());
		Set(game, "mGameDefs", new GameDefs());
		Set(game.GameDefs, "mOrderedModFolders", new List<ModFolder>());
		foreach (string method in new[] { "ReadItemDefs", "ReadMaterialDefs", "ReadWorkshopDefs", "ReadConstructionDefs", "ReadPlantDefs", "ReadMechanismDefs", "ReadRaceDefs", "ReadItemSettings", "ReadConstructionSettings", "ReadWorkshopSettings", "ReadDesignationSettings", "ReadTerrainSettings", "ReadJobSettings", "ReadMechanismSettings", "ReadStockMenuSettings" }) Call(game.GameDefs, method);
		World world = Bare<World>();
		Set(world, "mPaused", new GameProperty<bool>(false));
		Set(game, "mWorld", world);
		game.Region = Bare<Region>();
		Set(game, "mInputManager", new Game.InputManager());
		game.Camera = new Camera();
		Set(game, "mGuiManager", Bare<GuiManager>());
		ui = (MobileUI)Activator.CreateInstance(typeof(MobileUI), BindingFlags.NonPublic | BindingFlags.Instance, null, new object[] { game }, null);
		Set(typeof(MobileUI), "sInstance", ui);
		Type mode = typeof(MobileUI).GetNestedType("Mode", BindingFlags.NonPublic);
		Set(ui, "mMode", Enum.Parse(mode, "InGame"));
		game.EntityManager = Bare<GameEntityManager>();
		Set(game.EntityManager, "mActiveList", new Dictionary<uint, GameEntity>());
		selection = Bare<TileSelectionManager>();
		Set(selection, "mWaypoints", new List<Vector3>());
		Set(game.Region, "mTileSelectionManager", selection);
	}

	static void Reset()
	{
		selection.CancelTouchTool();
		game.Fortress = Bare<Fortress>();
		game.Fortress.JobBoard = new JobBoard();
		game.Fortress.StockManager = new StockManager();
		game.Fortress.FarmManager = new FarmManager();
		game.Fortress.GroveManager = new GroveManager();
		game.Fortress.PastureManager = new PastureManager();
		game.Fortress.RoomManager = new RoomManager();
		Set(game.Fortress, "mMilitary", Bare<Military>());
		Set(game.Fortress.Military,"mSquads",new List<Squad>());
		Set(game.Fortress.Military,"mGuardStations",new List<GuardStation>());
		Set(game.Fortress.Military,"mPatrolRoutes",new List<PatrolRoute>());
		game.EntityManager.Entities.Clear();
		Set(typeof(MouseHelper), "<WorldTouchCanceled>k__BackingField", false);
		Set(typeof(MouseHelper), "<MultiTouchActive>k__BackingField", false);
		Set(typeof(MouseHelper), "_displayWidth", 1080);
		Set(typeof(MouseHelper), "_displayHeight", 2400);
		Set((XnaInput.InputManager)Get(game.InputManager,"mXnaInput"),"_mouse",new MouseHelper());
		MouseHelper.TouchFilter = null;
		game.Camera = new Camera();
		Set(ui, "mLastTappedCharacter", null);
		Set(ui, "mEntityCycleUntil", 0f);
		Call(ui, "CloseSheet");
		((List<MobilePage>)Get(ui, "mPages")).Clear();
		game.World.Paused.Value = false;
		game.Map = Bare<Map>();
		game.Map.mMapWidth = 24; game.Map.mMapHeight = 24; game.Map.mMapDepth = 4;
		Set(game.Map, "mTileSet", new TileSet(null, new Vector2(32, 16)));
		var cells = new MapCell[4][][];
		string air = game.GameDefs.TerrainSettings.AirMaterialID;
		int floor = game.GameDefs.IndexOfMaterial(game.GameDefs.DesignationSettings.FarmMaterialID);
		for (int z = 0; z < 4; z++)
		{
			cells[z] = new MapCell[24][];
			for (int y = 0; y < 24; y++)
			{
				cells[z][y] = new MapCell[24];
				for (int x = 0; x < 24; x++) cells[z][y][x] = new MapCell(air) { Floor = floor, Outside = true, IsVisible = true };
			}
		}
		Set(game.Map, "mMap", cells);
		Set(game.Camera, "mPosition", new Vector2(0, 160));
		Set(game.Camera, "mOrientation", CameraOrientation.FrontLeft);
		game.Camera.Level.Value = 0;
		Call(game.Camera, "UpdatePosition", 0f);
		Frame(new Vector3(4, 4, 0), false);
	}

	static Vector2 Screen(Vector3 cell)
	{
		// PickCell uses tile tops with the historical +4 px camera correction.
		Vector2 p = game.Camera.MapIndexToScreenCoords(cell);
		p.Y -= 4;
		return Vector2.Transform(p, game.Camera.Transform);
	}
	static void Frame(Vector3 pos, bool down)
	{
		Vector2 screen = Screen(pos);
		var input = game.InputManager;
		var xna = (XnaInput.InputManager)Get(input, "mXnaInput");
		Set(xna.Mouse, "_previousState", xna.Mouse.State);
		Set(xna.Mouse, "_state", new MouseState((int)screen.X, (int)screen.Y, 0, down ? ButtonState.Pressed : ButtonState.Released, ButtonState.Released, ButtonState.Released, ButtonState.Released, ButtonState.Released));
		Set(input, "mMousePosition", screen);
	}
	static void Touch(Vector3 pos, bool down) { Frame(pos, down); selection.HandleInput(0.016f); }
	static void Snapshot(params TouchLocation[] touches)
	{
		MouseHelper mouse = ((XnaInput.InputManager)Get(game.InputManager,"mXnaInput")).Mouse;
		Set(mouse,"_previousState",mouse.State);
		Call(mouse,"ProcessTouches",new TouchCollection(touches));
	}
	static TouchLocation Finger(int id, float x, float y, TouchLocationState state=TouchLocationState.Moved) => new TouchLocation(id,state,new Vector2(x,y));
	static void Near(float actual, float expected, string why = "", float epsilon = .001f) => Check(Math.Abs(actual-expected) < epsilon, $"{why}: {actual} != {expected}");
	static void Near(Vector2 actual, Vector2 expected, string why = "") => Check(Vector2.Distance(actual,expected) < .002f, $"{why}: {actual} != {expected}");
	static void GestureFrame(params TouchLocation[] touches)
	{
		Snapshot(touches);
		Set(game.InputManager, "mMousePosition", new Vector2(MouseHelper.AndroidState.X, MouseHelper.AndroidState.Y));
		selection.HandleInput(.016f);
		Call(game.Camera, "HandleTouchGestures");
		Call(game.Camera, "UpdatePosition", .016f);
	}
	static Vector2 WorldAt(Vector2 screen) => Vector2.Transform(screen, Matrix.Invert(game.Camera.Transform));
	static void StartPair(float x1=300, float y1=1200, float x2=500, float y2=1200) =>
		GestureFrame(Finger(1,x1,y1,TouchLocationState.Pressed),Finger(2,x2,y2,TouchLocationState.Pressed));
	static void Tool(JobType job, bool area = true) => selection.SetMouseAction(job, null, area, false, false, false);
	static void Drag(Vector3 from, Vector3 to) { Touch(from, true); Touch(to, true); Touch(to, false); }
	static void ChooseConstruction(string id)
	{
		var page = (ConstructionPickerPage)((List<MobilePage>)Get(ui, "mPages")).Last();
		Call(page, "Select", id);
		page.PositionOnMap();
	}

	static int Main(string[] args)
	{
		Setup(args[0]);
		Vector3 a = new Vector3(4, 4, 0), b = new Vector3(7, 6, 0);
		Test("drag retains inclusive rectangle; no jobs before Confirm", () => {
			Tool(JobType.FellTree);
			Drag(a, b);
			Check(selection.TouchHasPreview && selection.TouchSelectionStart == a && selection.TouchSelectionEnd == b, selection.TouchStatus);
			Check(game.Fortress.JobBoard.Jobs.Count == 0);
		});
		Test("reverse drag shrinks rectangle", () => {
			Tool(JobType.FellTree); Touch(a, true); Touch(b, true); Touch(a + new Vector3(1, 1, 0), true);
			Check(selection.TouchSelectionEnd == new Vector3(5, 5, 0));
		});
		Test("tap selects one tile without second endpoint", () => {
			Tool(JobType.FellTree); Drag(a, a); Check(selection.TouchHasPreview && selection.TouchSelectionStart == selection.TouchSelectionEnd);
		});
		Test("pinch freezes live rectangle and release creates no jobs", () => {
			Tool(JobType.FellTree); Touch(a, true); Touch(b, true); Set(typeof(MouseHelper), "<MultiTouchActive>k__BackingField", true);
			selection.HandleInput(.016f); Set(typeof(MouseHelper), "<MultiTouchActive>k__BackingField", false); Touch(b, false);
			Check(selection.TouchHasPreview && selection.TouchSelectionStart==a && selection.TouchSelectionEnd==b && game.Fortress.JobBoard.Jobs.Count == 0);
		});
		Test("Cancel clears preview and tool", () => {
			Tool(JobType.FellTree); Drag(a, b); MobileTools.CancelActiveTool(); Check(!selection.TouchHasPreview && selection.NextJob == JobType.Invalid);
		});
		Test("camera cannot edge scroll a frozen preview", () => { Tool(JobType.FellTree); Drag(a,b); Check(!selection.AutoScrollWindow()); });
		Test("tree designation creates actual jobs only on Confirm", () => {
			Tool(JobType.FellTree);
			for(int y=4;y<=6;y++) for(int x=4;x<=7;x++) game.Map.GetCell(0,y,x).EmbeddedWall = Bare<Tree>();
			Drag(a,b); Check(selection.TouchCanConfirm, selection.TouchStatus); selection.ConfirmTouchSelection();
			Check(game.Fortress.JobBoard.Jobs.Count == 12 && game.Fortress.JobBoard.Jobs.All(j=>j.Type==JobType.FellTree));
			selection.ConfirmTouchSelection(); Check(game.Fortress.JobBoard.Jobs.Count == 12);
		});
		Test("mining uses same drag and confirmation path", () => {
			Tool(JobType.Mine); game.Map.GetCell(a).Wall = game.Map.GetCell(a).Floor; Drag(a,a);
			Check(selection.TouchCanConfirm); selection.ConfirmTouchSelection(); Check(game.Fortress.JobBoard.Jobs.Single().Type==JobType.Mine);
		});
		Test("workshop picker survives and transitions to placement", () => {
			selection.SetMouseAction(JobType.BuildWorkshops, null, false, true, true);
			Check(selection.NextJob==JobType.BuildWorkshops && ui.MapInputBlocked);
			string id=game.GameDefs.JobSettings.GetJobSetting(JobType.BuildWorkshops).ConstructionIDs.First(c=>game.GameDefs.ConstructionIDToWorkshopID(c)!=null);
			ChooseConstruction(id); Check(selection.NextJob==JobType.BuildWorkshop && !ui.MapInputBlocked);
			Drag(new Vector3(10,10,0),new Vector3(12,12,0)); Check(game.Fortress.JobBoard.Jobs.Count==0 && selection.TouchCanConfirm, selection.TouchStatus);
			selection.RotateTouchPreview(); selection.ConfirmTouchSelection();
			var job=(BuildWorkshopJob)game.Fortress.JobBoard.Jobs.Single(); Check(job.RequiredComponents.Count>0 && ((BuildWorkshopJobData)job.Data).Orientation==CameraOrientation.FrontRight);
		});
		Test("blocked workshop footprint cannot confirm; reposition succeeds", () => {
			var def=game.GameDefs.WorkshopDefs.Values.First(); selection.SetMouseAction(JobType.BuildWorkshop,new BuildWorkshopJobData(def.ID),false,true,true);
			ChooseConstruction(def.ConstructionID); game.Map.GetCell(0,10,10).Wall=game.Map.GetCell(0,10,10).Floor;
			Drag(new Vector3(10,10,0),new Vector3(10,10,0)); Check(!selection.TouchCanConfirm); selection.ConfirmTouchSelection(); Check(game.Fortress.JobBoard.Jobs.Count==0);
			Drag(new Vector3(15,15,0),new Vector3(15,15,0)); Check(selection.TouchCanConfirm); selection.ConfirmTouchSelection(); Check(game.Fortress.JobBoard.Jobs.Count==1);
		});
		Test("furniture chooser creates actual construction job", () => {
			selection.SetMouseAction(JobType.BuildFurniture,null,false,false,true);
			string id=game.GameDefs.JobSettings.GetJobSetting(JobType.BuildFurniture).ConstructionIDs.First(c=>!game.GameDefs.ConstructionDef(c).RequiresSupportWall && !game.GameDefs.ConstructionSettings.IsDoor(c) && !game.GameDefs.ConstructionSettings.IsTrough(c));
			ChooseConstruction(id); Drag(a,a); Check(selection.TouchCanConfirm, selection.TouchStatus); selection.ConfirmTouchSelection(); Check(game.Fortress.JobBoard.Jobs.Single() is BuildConstructionJob);
		});
		Test("stockpile creates inclusive zone and opens mobile settings", () => {
			Tool(JobType.CreateStockpile); Drag(a,b); Check(game.Fortress.StockManager.Stockpiles.Count==0); selection.ConfirmTouchSelection();
			Check(game.Fortress.StockManager.Stockpiles.Values.Single().Size==12 && ui.MapInputBlocked);
		});
		Test("surface farm and underground farm retain their type", () => {
			Tool(JobType.CreateFarm); Drag(a,b); selection.ConfirmTouchSelection(); Check(game.Fortress.FarmManager.Farms.Single().Underground==false);
			ui.PopPage(); for(int y=12;y<=13;y++)for(int x=12;x<=13;x++) game.Map.GetCell(0,y,x).Outside=false;
			Tool(JobType.CreateUndergroundFarm); Drag(new Vector3(12,12,0),new Vector3(13,13,0)); selection.ConfirmTouchSelection(); Check(game.Fortress.FarmManager.Farms.Count==2 && game.Fortress.FarmManager.Farms.Last().Underground);
		});
		Test("UI page cannot start map selection", () => {
			Tool(JobType.FellTree); ui.PushPage(new HelpPage(ui)); Drag(a,b); Check(!selection.TouchHasPreview);
		});
		Test("pan release cannot open character sheet", () => {
			Set(typeof(MouseHelper),"<WorldTouchCanceled>k__BackingField",true); Touch(a,true); Touch(a,false); Check(!ui.MapInputBlocked);
		});
		Test("deconstruction drag creates jobs only after confirmation", () => {
			Tool(JobType.Deconstruct); game.Map.GetCell(a).EmbeddedWall=Bare<Construction>();
			Drag(a,b); Check(game.Fortress.JobBoard.Jobs.Count==0 && selection.TouchCanConfirm); selection.ConfirmTouchSelection();
			Check(game.Fortress.JobBoard.Jobs.Single() is DeconstructJob);
		});
		Test("storage container creates job inside stockpile", () => {
			Tool(JobType.CreateStockpile); Drag(a,b); selection.ConfirmTouchSelection(); ui.PopPage();
			string id=game.GameDefs.JobSettings.GetJobSetting(JobType.BuildContainers).ConstructionIDs.First();
			selection.SetMouseAction(JobType.BuildContainer,new BuildConstructionJobData(id),true,false,true); ChooseConstruction(id);
			Drag(a,b); Check(selection.TouchCanConfirm); selection.ConfirmTouchSelection(); Check(game.Fortress.JobBoard.Jobs.Count==12);
		});
		Test("mechanism positioning carries materials and rotation to JobBoard", () => {
			var mechanisms=(Dictionary<string,MechanismDef>)Get(game.GameDefs,"mMechanismDefs");
			var mechanism=mechanisms.Values.First(m=>!m.RequiresAir() && m.RequiresFloor);
			selection.SetMouseAction(JobType.BuildMechanism,new BuildMechanismJobData(mechanism.MechanismID),false,true,true);
			ChooseConstruction(mechanism.ConstructionID); Drag(a,a); Check(selection.TouchCanConfirm,selection.TouchStatus);
			selection.RotateTouchPreview(); selection.ConfirmTouchSelection(); Check(game.Fortress.JobBoard.Jobs.Single() is BuildMechanismJob);
		});
		Test("Cancel in construction picker leaves no ghost or job", () => {
			selection.SetMouseAction(JobType.BuildWorkshops,null,false,true,true);
			var page=((List<MobilePage>)Get(ui,"mPages")).Last(); page.OnBack(); ui.PopPage();
			Check(selection.NextJob==JobType.Invalid && !selection.TouchHasPreview && game.Fortress.JobBoard.Jobs.Count==0);
		});
		Test("level change clears stale placement and keeps selected tool", () => {
			Tool(JobType.FellTree); Drag(a,b); Call(ui,"ChangeLevel",1); Check(!selection.TouchHasPreview && selection.NextJob==JobType.FellTree && game.Camera.Level.Value==1);
		});
		Test("removing designation uses inclusive preview before mutation", () => {
			Tool(JobType.CreateStockpile); Drag(a,b); selection.ConfirmTouchSelection(); ui.PopPage();
			Tool(JobType.RemoveDesignation); Drag(a,a); Check(game.Map.GetCell(a).Designation!=null); selection.ConfirmTouchSelection(); Check(game.Map.GetCell(a).Designation==null);
		});
		Test("grove and pasture open touch settings after creation", () => {
			Tool(JobType.CreateGrove); Drag(a,b); selection.ConfirmTouchSelection(); Check(game.Fortress.GroveManager.Groves.Count==1 && ui.MapInputBlocked); ui.PopPage();
			var pos=new Vector3(14,14,0); game.Map.GetCell(pos).EmbeddedFloor=Bare<Grass>();
			Tool(JobType.CreatePasture); Drag(pos,pos); Check(selection.TouchCanConfirm); selection.ConfirmTouchSelection(); Check(game.Fortress.PastureManager.Pastures.Count==1 && ui.MapInputBlocked);
		});
		Test("patrol waypoints and explicit repeated point finish a route", () => {
			Tool(JobType.CreatePatrolRoute,false); Drag(a,a); selection.ConfirmTouchSelection(); Drag(b,b); selection.ConfirmTouchSelection();
			Check(game.Fortress.Military.PatrolRoutes.Count==0); Drag(a,a); selection.ConfirmTouchSelection(); Check(game.Fortress.Military.PatrolRoutes.Count==1 && ui.MapInputBlocked);
		});
		Test("character wins over tile within generous radius and cycles", () => {
			var first=Bare<TouchCharacter>(); first.Position=a; first.ID=1; var second=Bare<TouchCharacter>(); second.Position=a;second.ID=2;
			game.EntityManager.Entities.Add(1,first); game.EntityManager.Entities.Add(2,second);
			Vector2 pos=Vector2.Transform(game.Camera.MapIndexToScreenCoords(a),game.Camera.Transform); pos.Y-=16;
			Check(ui.TrySelectCharacter(pos+new Vector2(30,0))); Check((Character)Get(ui,"mLastTappedCharacter")==first);
			Check(ui.TrySelectCharacter(pos+new Vector2(30,0))); Check((Character)Get(ui,"mLastTappedCharacter")==second);
		});
		Test("actual MouseHelper preserves one finger pan and suppresses its tap", () => {
			Snapshot(Finger(1,100,600,TouchLocationState.Pressed)); Snapshot(Finger(1,180,600)); Snapshot(Finger(1,210,600));
			Check(MouseHelper.SingleTouchPan && MouseHelper.PanDelta.X==30 && MouseHelper.WorldTouchCanceled);
			Snapshot(Finger(1,210,600,TouchLocationState.Released)); Check(MouseHelper.WorldTouchCanceled);
		});
		Test("actual MouseHelper routes one finger drag to active tool", () => {
			Tool(JobType.FellTree); Snapshot(Finger(1,100,600,TouchLocationState.Pressed)); Snapshot(Finger(1,220,600));
			Check(!MouseHelper.SingleTouchPan && MouseHelper.PanDelta==Vector2.Zero && !MouseHelper.WorldTouchCanceled);
		});
		Test("actual MouseHelper keeps two finger pan and pinch with active tool", () => {
			Tool(JobType.FellTree); Snapshot(Finger(1,100,600,TouchLocationState.Pressed));
			Snapshot(Finger(1,100,600),Finger(2,200,600,TouchLocationState.Pressed));
			Snapshot(Finger(1,100,610),Finger(2,250,610));
			Check(MouseHelper.MultiTouchActive && MouseHelper.PanDelta==new Vector2(25,10) && MouseHelper.WorldTouchCanceled);
			Near(MouseHelper.PinchScale,1.5f);
		});
		Test("actual MouseHelper suppresses remaining finger after pinch", () => {
			Snapshot(Finger(1,100,600,TouchLocationState.Pressed)); Snapshot(Finger(1,100,600),Finger(2,200,600,TouchLocationState.Pressed));
			Snapshot(Finger(1,100,600),Finger(2,200,600,TouchLocationState.Released)); Snapshot(Finger(1,120,600));
			Check(MouseHelper.AndroidState.LeftButton==ButtonState.Released && MouseHelper.PanDelta==Vector2.Zero && MouseHelper.WorldTouchCanceled);
		});
		Test("actual MouseHelper blocks chrome touch until lift", () => {
			MouseHelper.TouchFilter=p=>p.Y<300; Snapshot(Finger(1,100,100,TouchLocationState.Pressed)); Snapshot(Finger(1,100,600));
			Check(MouseHelper.AndroidState.LeftButton==ButtonState.Released && MouseHelper.PanDelta==Vector2.Zero);
			Snapshot(Finger(1,100,600,TouchLocationState.Released)); Snapshot(); Snapshot(Finger(2,100,600,TouchLocationState.Pressed));
			Check(MouseHelper.AndroidState.LeftButton==ButtonState.Pressed);
		});
		Test("actual MouseHelper ignores tap jitter and resets cancellation on next press", () => {
			Snapshot(Finger(1,100,600,TouchLocationState.Pressed)); Snapshot(Finger(1,110,600)); Check(!MouseHelper.WorldTouchCanceled && MouseHelper.PanDelta==Vector2.Zero);
			Snapshot(Finger(1,110,600,TouchLocationState.Released)); Snapshot();
			Snapshot(Finger(2,100,600,TouchLocationState.Pressed)); Check(!MouseHelper.WorldTouchCanceled);
		});
		Test("plant trees material chooser creates planting job", () => {
			selection.SetMouseAction(JobType.PlantTree,null,true,false,true);
			string id=game.GameDefs.JobSettings.GetJobSetting(JobType.PlantTree).ConstructionIDs.First(); ChooseConstruction(id);
			Drag(a,a); Check(selection.TouchCanConfirm); selection.ConfirmTouchSelection(); Check(game.Fortress.JobBoard.Jobs.Single() is PlantTreeJob);
		});
		Test("well preview at bottom of map is invalid without throwing", () => {
			selection.SetMouseAction(JobType.BuildWell,null,false,false,false);
			string id=game.GameDefs.JobSettings.GetJobSetting(JobType.BuildWell).ConstructionIDs.First(); ChooseConstruction(id);
			game.Camera.Level.Value=3; Call(game.Camera,"UpdatePosition",0f); var pos=new Vector3(4,4,3);
			game.Map.GetCell(pos).Floor=game.GameDefs.IndexOfMaterial(game.GameDefs.TerrainSettings.AirMaterialID);
			Drag(pos,pos); Check(!selection.TouchCanConfirm); selection.ConfirmTouchSelection(); Check(game.Fortress.JobBoard.Jobs.Count==0);
		});
		Test("air mechanism at bottom is invalid without throwing", () => {
			var mechanisms=(Dictionary<string,MechanismDef>)Get(game.GameDefs,"mMechanismDefs"); var mechanism=mechanisms.Values.First(m=>m.RequiresAir());
			selection.SetMouseAction(JobType.BuildMechanism,new BuildMechanismJobData(mechanism.MechanismID),false,false,false); ChooseConstruction(mechanism.ConstructionID);
			game.Camera.Level.Value=3; Call(game.Camera,"UpdatePosition",0f); var pos=new Vector3(4,4,3);
			game.Map.GetCell(pos).Floor=game.GameDefs.IndexOfMaterial(game.GameDefs.TerrainSettings.AirMaterialID);
			Drag(pos,pos); Check(!selection.TouchCanConfirm); selection.ConfirmTouchSelection(); Check(game.Fortress.JobBoard.Jobs.Count==0);
		});
		Test("two finger entry and shared drag preserve zoom in all directions", () => {
			Vector2 start=game.Camera.Position; float zoom=game.Camera.Zoom;
			StartPair(); Near(game.Camera.Position,start,"entry"); Near(game.Camera.Zoom,zoom);
			Vector2 world=WorldAt(new Vector2(400,1200));
			GestureFrame(Finger(1,320,1210),Finger(2,520,1210));
			Near(MouseHelper.PanDelta,new Vector2(20,10)); Near(game.Camera.Zoom,zoom);
			Near(Vector2.Transform(world,game.Camera.Transform),new Vector2(420,1210));
			GestureFrame(Finger(1,280,1190),Finger(2,480,1190));
			Near(MouseHelper.PanDelta,new Vector2(-40,-20)); Near(game.Camera.Zoom,zoom);
			Near(Vector2.Transform(world,game.Camera.Transform),new Vector2(380,1190));
		});
		Test("small pinch is continuous and anchored away from screen center", () => {
			StartPair(300,1100,500,1100); Vector2 world=WorldAt(new Vector2(400,1100));
			GestureFrame(Finger(1,295,1100),Finger(2,505,1100));
			Near(game.Camera.Zoom,2.1f); Near(Vector2.Transform(world,game.Camera.Transform),new Vector2(400,1100));
			GestureFrame(Finger(1,297.5f,1100),Finger(2,502.5f,1100));
			Near(game.Camera.Zoom,2.05f); Near(Vector2.Transform(world,game.Camera.Transform),new Vector2(400,1100));
		});
		Test("combined pan and pinch tracks the same world point over 80 frames", () => {
			StartPair(300,1100,500,1100); Vector2 world=WorldAt(new Vector2(400,1100));
			for(int i=1;i<=80;i++) {
				float phase=i<=40?i:80-i, half=100+phase*.75f;
				Vector2 center=new Vector2(400+phase*.6f,1100-phase*.4f);
				GestureFrame(Finger(1,center.X-half,center.Y),Finger(2,center.X+half,center.Y));
				Near(game.Camera.Zoom,2f*half/100,"continuous zoom");
				Near(Vector2.Transform(world,game.Camera.Transform),center,"combined anchor");
			}
			Near(game.Camera.Zoom,2); Near(WorldAt(new Vector2(400,1100)),world);
		});
		Test("pinch supports changing angle and touch enumeration order", () => {
			StartPair(); Vector2 world=WorldAt(new Vector2(400,1200));
			GestureFrame(Finger(2,460,1290),Finger(1,460,1090));
			Near(game.Camera.Zoom,2); Near(Vector2.Transform(world,game.Camera.Transform),new Vector2(460,1190));
			GestureFrame(Finger(1,400,1100),Finger(2,520,1260));
			Near(game.Camera.Zoom,2); Near(Vector2.Transform(world,game.Camera.Transform),new Vector2(460,1180));
		});
		Test("zoom limits preserve anchor and pan with immediate reversal", () => {
			StartPair(); Vector2 world=WorldAt(new Vector2(400,1200));
			GestureFrame(Finger(1,100,1200),Finger(2,700,1200)); Near(game.Camera.Zoom,4);
			Near(Vector2.Transform(world,game.Camera.Transform),new Vector2(400,1200));
			GestureFrame(Finger(1,60,1210),Finger(2,760,1210)); Near(game.Camera.Zoom,4);
			Near(Vector2.Transform(world,game.Camera.Transform),new Vector2(410,1210));
			GestureFrame(Finger(1,70,1210),Finger(2,750,1210)); Near(game.Camera.Zoom,4f*680/700);
			GestureFrame(Finger(1,380,1210),Finger(2,440,1210)); Near(game.Camera.Zoom,1);
			Near(Vector2.Transform(world,game.Camera.Transform),new Vector2(410,1210));
			GestureFrame(Finger(1,389.75f,1209.5f),Finger(2,429.75f,1209.5f)); Near(game.Camera.Zoom,1);
			Near(Vector2.Transform(world,game.Camera.Transform),new Vector2(409.75f,1209.5f));
			GestureFrame(Finger(1,388.75f,1209.5f),Finger(2,430.75f,1209.5f)); Near(game.Camera.Zoom,1.05f);
		});
		Test("fractional negative pan uses display to backbuffer scale without truncation", () => {
			Set(typeof(MouseHelper),"_displayWidth",2160); Set(typeof(MouseHelper),"_displayHeight",4800);
			StartPair(600,2400,1000,2400); Vector2 world=WorldAt(new Vector2(400,1200));
			GestureFrame(Finger(1,599.5f,2399),Finger(2,999.5f,2399));
			Near(MouseHelper.PanDelta,new Vector2(-.25f,-.5f)); Near(game.Camera.Zoom,2);
			Near(MouseHelper.TouchCentroid,new Vector2(399.75f,1199.5f));
			Near(Vector2.Transform(world,game.Camera.Transform),new Vector2(399.75f,1199.5f));
		});
		Test("stationary pair and post-release updates keep exact fractional zoom", () => {
			StartPair(); GestureFrame(Finger(1,292,1200),Finger(2,508,1200));
			float zoom=game.Camera.Zoom; Vector2 pos=game.Camera.Position;
			for(int i=0;i<8;i++) GestureFrame(Finger(1,292,1200),Finger(2,508,1200));
			GestureFrame(Finger(1,292,1200,TouchLocationState.Released),Finger(2,508,1200,TouchLocationState.Released)); GestureFrame();
			for(int i=0;i<30;i++) Call(game.Camera,"UpdatePosition",.016f);
			Near(game.Camera.Zoom,zoom); Near(game.Camera.Position,pos); Near(zoom,2.16f);
		});
		Test("continuous zoom survives save load and discrete zoom remains available", () => {
			StartPair(); GestureFrame(Finger(1,285,1200),Finger(2,515,1200));
			using var data=new System.IO.MemoryStream(); using(var writer=new System.IO.BinaryWriter(data,System.Text.Encoding.UTF8,true)) game.Camera.Serialize(writer);
			data.Position=0; game.Camera=new Camera(new System.IO.BinaryReader(data));
			Call(game.Camera,"UpdatePosition",.016f); Near(game.Camera.Zoom,2.3f);
			game.Camera.DesiredZoomIndex=2; for(int i=0;i<60;i++) Call(game.Camera,"UpdatePosition",.016f);
			Near(game.Camera.Zoom,4); game.Camera.DesiredZoomIndex=100; Call(game.Camera,"UpdatePosition",.016f); Near(game.Camera.Zoom,4);
		});
		Test("replacement touch rebases without jumping and resumes next frame", () => {
			StartPair(); GestureFrame(Finger(1,290,1210),Finger(2,530,1210));
			Vector2 pos=game.Camera.Position; float zoom=game.Camera.Zoom;
			GestureFrame(Finger(2,530,1210),Finger(3,900,1400,TouchLocationState.Pressed));
			Near(game.Camera.Position,pos); Near(game.Camera.Zoom,zoom); Near(MouseHelper.PanDelta,Vector2.Zero);
			GestureFrame(Finger(3,880,1390),Finger(2,510,1200));
			Near(MouseHelper.PanDelta,new Vector2(-20,-10)); Near(game.Camera.Zoom,zoom);
		});
		Test("extra third finger cannot change tracked pair or zoom", () => {
			StartPair(); Vector2 pos=game.Camera.Position;
			GestureFrame(Finger(3,900,1400,TouchLocationState.Pressed),Finger(2,500,1200),Finger(1,300,1200));
			Near(game.Camera.Position,pos); Near(game.Camera.Zoom,2); Near(MouseHelper.PinchScale,1);
		});
		Test("coincident fingers rebase to a finite pinch without jumps", () => {
			StartPair(400,1200,400,1200); Vector2 pos=game.Camera.Position;
			GestureFrame(Finger(1,395,1200),Finger(2,405,1200)); Near(game.Camera.Zoom,2);
			GestureFrame(Finger(1,350,1200),Finger(2,450,1200)); Near(game.Camera.Zoom,2);
			GestureFrame(Finger(1,345,1200),Finger(2,455,1200)); Near(game.Camera.Zoom,2.2f);
			Near(game.Camera.Position.Y,pos.Y);
		});
		foreach(int releasedId in new[]{1,2}) Test("lifting finger "+releasedId+" suppresses residual input until all lift", () => {
			StartPair(); GestureFrame(Finger(1,290,1200),Finger(2,510,1200));
			Vector2 pos=game.Camera.Position; float zoom=game.Camera.Zoom;
			GestureFrame(Finger(1,290,1200,releasedId==1?TouchLocationState.Released:TouchLocationState.Moved),Finger(2,510,1200,releasedId==2?TouchLocationState.Released:TouchLocationState.Moved));
			GestureFrame(Finger(releasedId==1?2:1,600,1400));
			Check(!MouseHelper.MultiTouchActive && MouseHelper.WorldTouchCanceled && MouseHelper.AndroidState.LeftButton==ButtonState.Released);
			Near(game.Camera.Position,pos); Near(game.Camera.Zoom,zoom); Check(!(bool)Get(selection,"mTouchTapStarted"));
			GestureFrame(); GestureFrame(Finger(7,400,1200,TouchLocationState.Pressed));
			Check(!MouseHelper.WorldTouchCanceled && MouseHelper.AndroidState.LeftButton==ButtonState.Pressed);
		});
		Test("one finger pan enters two finger navigation without entry jump", () => {
			GestureFrame(Finger(1,100,1200,TouchLocationState.Pressed)); GestureFrame(Finger(1,180,1200)); GestureFrame(Finger(1,210,1200));
			Vector2 pos=game.Camera.Position;
			GestureFrame(Finger(1,210,1200),Finger(2,700,1400,TouchLocationState.Pressed));
			Near(game.Camera.Position,pos); Near(game.Camera.Zoom,2);
		});
		Test("real two finger transition freezes active designation through release", () => {
			Tool(JobType.FellTree); game.Map.GetCell(a).EmbeddedWall=Bare<Tree>();
			Vector2 sa=Screen(a), sb=Screen(b);
			GestureFrame(Finger(1,sa.X,sa.Y,TouchLocationState.Pressed)); GestureFrame(Finger(1,sb.X,sb.Y));
			Vector3 start=selection.TouchSelectionStart,end=selection.TouchSelectionEnd; Check(selection.TouchHasPreview);
			GestureFrame(Finger(1,sb.X,sb.Y),Finger(2,sb.X+100,sb.Y,TouchLocationState.Pressed));
			GestureFrame(Finger(1,sb.X-20,sb.Y+10),Finger(2,sb.X+120,sb.Y+10));
			GestureFrame(Finger(1,sb.X-20,sb.Y+10)); GestureFrame();
			Check(selection.TouchHasPreview && selection.NextJob==JobType.FellTree && selection.TouchSelectionStart==start && selection.TouchSelectionEnd==end);
			Check(selection.TouchCanConfirm && game.Fortress.JobBoard.Jobs.Count==0); selection.ConfirmTouchSelection(); Check(game.Fortress.JobBoard.Jobs.Count==1);
		});
		Test("frozen preview survives navigation and a new drag replaces it", () => {
			Tool(JobType.FellTree); Drag(a,b); Vector3 start=selection.TouchSelectionStart,end=selection.TouchSelectionEnd;
			StartPair(); GestureFrame(Finger(1,310,1190),Finger(2,530,1190)); GestureFrame(); GestureFrame();
			Check(selection.TouchHasPreview && selection.TouchSelectionStart==start && selection.TouchSelectionEnd==end);
			Vector2 sa=Screen(a); GestureFrame(Finger(8,sa.X,sa.Y,TouchLocationState.Pressed)); GestureFrame(Finger(8,sa.X,sa.Y,TouchLocationState.Released));
			Check(selection.TouchHasPreview && selection.TouchSelectionStart==a && selection.TouchSelectionEnd==a);
		});
		Test("construction ghost and materials survive combined navigation", () => {
			var def=game.GameDefs.WorkshopDefs.Values.First();
			selection.SetMouseAction(JobType.BuildWorkshop,new BuildWorkshopJobData(def.ID),false,true,true); ChooseConstruction(def.ConstructionID);
			var pos=new Vector3(10,10,0); Vector2 screen=Screen(pos);
			GestureFrame(Finger(1,screen.X,screen.Y,TouchLocationState.Pressed));
			GestureFrame(Finger(1,screen.X,screen.Y),Finger(2,screen.X+100,screen.Y,TouchLocationState.Pressed));
			GestureFrame(Finger(1,screen.X-10,screen.Y-10),Finger(2,screen.X+130,screen.Y-10)); GestureFrame(); GestureFrame();
			Check(selection.NextJob==JobType.BuildWorkshop && selection.TouchSelectionStart==pos && selection.TouchCanConfirm);
			Check(game.Fortress.JobBoard.Jobs.Count==0); selection.ConfirmTouchSelection();
			Check(game.Fortress.JobBoard.Jobs.Single() is BuildWorkshopJob);
		});
		Test("fresh real tap after pinch still selects gnome with jitter", () => {
			StartPair(); GestureFrame(Finger(1,295,1200),Finger(2,505,1200)); GestureFrame(); GestureFrame();
			var gnome=Bare<TouchCharacter>(); gnome.Position=a; gnome.ID=1; game.EntityManager.Entities.Add(1,gnome);
			Vector2 screen=Screen(a); GestureFrame(Finger(9,screen.X,screen.Y,TouchLocationState.Pressed));
			GestureFrame(Finger(9,screen.X+2,screen.Y+2)); GestureFrame(Finger(9,screen.X+2,screen.Y+2,TouchLocationState.Released));
			Check((Character)Get(ui,"mLastTappedCharacter")==gnome && !MouseHelper.WorldTouchCanceled);
		});
		foreach(bool releaseSnapshot in new[]{false,true}) Test("fresh press immediately after pair ends; Released snapshot="+releaseSnapshot, () => {
			StartPair();
			if (releaseSnapshot) GestureFrame(Finger(1,300,1200,TouchLocationState.Released),Finger(2,500,1200,TouchLocationState.Released));
			else GestureFrame();
			GestureFrame(Finger(9,400,1200,TouchLocationState.Pressed));
			Check(!MouseHelper.WorldTouchCanceled && !MouseHelper.MultiTouchActive && MouseHelper.AndroidState.LeftButton==ButtonState.Pressed);
		});
		Test("fresh press immediately after remaining finger releases", () => {
			StartPair(); GestureFrame(Finger(1,300,1200),Finger(2,500,1200,TouchLocationState.Released));
			GestureFrame(Finger(1,300,1200,TouchLocationState.Released));
			GestureFrame(Finger(9,400,1200,TouchLocationState.Pressed));
			Check(!MouseHelper.WorldTouchCanceled && MouseHelper.AndroidState.LeftButton==ButtonState.Pressed);
		});
		Test("UI finger cannot join map gesture or zoom", () => {
			MouseHelper.TouchFilter=p=>p.Y<300;
			GestureFrame(Finger(1,100,1200,TouchLocationState.Pressed));
			GestureFrame(Finger(1,100,1200),Finger(2,600,100,TouchLocationState.Pressed));
			GestureFrame(Finger(1,100,1200),Finger(2,800,600));
			Check(!MouseHelper.MultiTouchActive); Near(game.Camera.Zoom,2); Near(MouseHelper.PinchScale,1);
		});
		Console.WriteLine($"RESULT {passed} passed, {failed} failed; managed production code, no rendering/device.");
		return failed==0?0:1;
	}
}

class MappingGraphicsService : IGraphicsDeviceService
{
	public GraphicsDevice GraphicsDevice { get; }
	public MappingGraphicsService(GraphicsDevice device) { GraphicsDevice=device; }
	public event EventHandler<EventArgs> DeviceCreated;
	public event EventHandler<EventArgs> DeviceDisposing;
	public event EventHandler<EventArgs> DeviceReset;
	public event EventHandler<EventArgs> DeviceResetting;
}

class TouchCharacter : Character
{
	public TouchCharacter() : base(Vector3.Zero,"",0) { }
	public override string Name() => "Touch test gnome";
}
