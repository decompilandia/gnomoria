using System;
using System.Collections.Generic;
using System.Linq;
using Game;
using Game.GUI.Mobile;
using GameLibrary;
using Microsoft.Xna.Framework;

partial class Regression
{
	static MobileCanvas canvas;
	static List<MobilePage> Pages => (List<MobilePage>)Get(ui, "mPages");
	static MobilePage Page => Pages.Last();
	static float scroll;
	static Workshop Shop(string workshopID=null)
	{
		game.Fortress.HistoryManager = new HistoryManager();
		Set(game.Fortress, "mEntsWithEffects", new Dictionary<ItemEffectType, List<GameEntity>>());
		Set(game.EntityManager, "mSpawnList", new List<GameEntity>());
		Set(game.EntityManager, "mUpdateAddList", new List<GameEntity>());
		Set(game.EntityManager, "mUpdateRemoveList", new List<GameEntity>());
		Set(game.EntityManager, "mDeleteList", new List<GameEntity>());
		foreach (string method in new[] { "ReadSkillDefs", "ReadStorageDefs", "ReadBlueprintDefs", "ReadAutomatonSettings" }) Call(game.GameDefs, method);
		game.Fortress.BlueprintManager = new BlueprintManager();
		for(int z=0;z<4;z++)for(int y=0;y<24;y++)for(int x=0;x<24;x++) game.Map.GetCell(z,y,x).NavGraphNode = Bare<NavGraphNode>();
		var def = workshopID == null ? game.GameDefs.WorkshopDefs.Values.First(d => d.Name.IndexOf("Workbench", StringComparison.OrdinalIgnoreCase)>=0) : game.GameDefs.WorkshopDef(workshopID);
		var workshop = new Workshop(new Vector3(8,8,0), def.ID, new List<Item>()) { ID = 100 };
		game.EntityManager.Entities[workshop.ID] = workshop;
		for(int y=def.Bounds.Left;y<=def.Bounds.Right;y++)for(int x=def.Bounds.Top;x<=def.Bounds.Bottom;x++) game.Map.GetCell(0,8+y,8+x).EmbeddedWall=workshop;
		canvas = Bare<MobileCanvas>();
		Set(canvas, "<U>k__BackingField", 1f); Set(canvas, "<Width>k__BackingField", 1080); Set(canvas, "<Height>k__BackingField", 2400);
		Set(canvas, "Hits", new List<MobileCanvas.HitRegion>()); Set(canvas, "mClips", new Stack<Rectangle>());
		scroll=0;
		return workshop;
	}
	static void Draw(float offset=0)
	{
		scroll=offset; canvas.Hits.Clear(); MobileCanvas.RecordedText.Clear();
		Page.Draw(canvas, new Rectangle(36,180,1008,2100), scroll);
	}
	static bool TextHas(string text) => MobileCanvas.RecordedText.Any(t => t.Text != null && t.Text.Contains(text));
	static void TapLabel(string label, bool exact=true)
	{
		var text = MobileCanvas.RecordedText.FirstOrDefault(t => exact ? t.Text == label : t.Text != null && t.Text.Contains(label));
		Check(text.Text != null, "missing visible label: " + label);
		var p = new Vector2(text.X + 4, text.Y + 8);
		Check(canvas.HitTest(p, out Action action), "no hit target: " + label + " @ " + p);
		action();
	}
	static CraftableItem Recipe(Workshop workshop) => game.GameDefs.WorkshopDef(workshop.WorkshopID).CraftableItems.First(c => c.BlueprintID == "BLUEPRINTID_NONE");
	static WorkshopProductionPage SelectRecipe(Workshop w, CraftableItem recipe=null)
	{
		ui.OpenWorkshopDetail(w); Draw(); TapLabel("Add production order");
		var page=(WorkshopProductionPage)Page;
		Call(page,"Select",recipe??Recipe(w));
		return page;
	}
	static List<string> Materials(WorkshopProductionPage page) => (List<string>)Get(page,"mMaterials");
	static void Seed(CraftableItem recipe, List<string> materials, Vector3 pos)
	{
		for(int i=0;i<recipe.Components.Length;i++)
		{
			var component=recipe.Components[i];
			string material=materials[i];
			if(material=="MATERIALID_NONE") material=game.GameDefs.Materials.Keys.First(m=>m!="MATERIALID_NONE" && game.GameDefs.MaterialDef(m).Name.Length>0);
			for(int k=0;k<component.Quantity;k++) { var item=new Item(pos,component.ItemID,material); game.Map.GetCell(pos).AddObject(item); game.Fortress.StockManager.AddItem(item); }
		}
	}
	static Character Worker(CraftableItem recipe)
	{
		var worker=Bare<Character>(); var history=Bare<CharacterHistory>();
		var skills=new Dictionary<string,CharacterSkill>(); var skill=new CharacterSkill(); skill.SetSkillLevel(10); skills[recipe.SkillUsed]=skill;
		Set(history,"mSkills",skills); Set(history,"mAttributes",Enumerable.Range(0,5).Select(_=>new CharacterAttribute()).ToArray()); Set(worker,"mHistory",history); var body=Bare<Body>(); Set(body,"mHeldItems",new List<Item>()); Set(body,"mEquippedItems",new List<Item>()); Set(worker,"mBody",body);
		return worker;
	}
	static object MaterialCall(string method, params object[] args) => typeof(WorkshopPage).Assembly.GetType("Game.GUI.Mobile.ProductionMaterials").GetMethod(method,System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic).Invoke(null,args);

	static int Main(string[] args)
	{
		Setup(args[0]);
		Test("tap any workbench footprint opens production page",()=>{
			var w=Shop(); var def=game.GameDefs.WorkshopDef(w.WorkshopID);
			for(int y=def.Bounds.Left;y<=def.Bounds.Right;y++)for(int x=def.Bounds.Top;x<=def.Bounds.Bottom;x++) { ui.OpenCellSheet(w.Position+new Vector3(x,y,0)); Check(Page is WorkshopPage); ui.ReturnToMap(); }
			Touch(w.Position,true); Touch(w.Position,false); Check(Page is WorkshopPage);
		});
		Test("first screen shows add action and empty production queue before settings",()=>{
			var w=Shop(); ui.OpenWorkshopDetail(w); Draw();
			Check(TextHas("Add production order") && TextHas("No orders yet"));
			Check(MobileCanvas.RecordedText.First(t=>t.Text=="Add production order").Y<500);
			TapLabel("Add production order"); Check(Page is WorkshopProductionPage && w.JobQueue.Count==0); Draw(); Check(TextHas("CHOOSE ITEM"));
		});
		Test("recipe tap opens material and quantity form without queuing",()=>{
			var w=Shop(); ui.OpenWorkshopDetail(w); Draw(); TapLabel("Add production order"); Draw();
			var recipe=Recipe(w); TapLabel(Item.GroupName(recipe.ItemID)); Check(w.JobQueue.Count==0); Draw();
			Check(TextHas("Batches") && TextHas("Total output") && TextHas("MATERIALS"));
		});
		Test("quantity and per-component material selection append exact independent orders",()=>{
			var w=Shop(); var page=SelectRecipe(w); var recipe=(CraftableItem)Get(page,"mRecipe");
			Set(page,"mBatches",3); Call(page,"AddOrder"); Check(Page is WorkshopPage && w.JobQueue.Count==3);
			Check(w.JobQueue.All(j=>j.CraftableItem==recipe && j.MaterialIDs.Count==recipe.Components.Length));
			Check(!ReferenceEquals(w.JobQueue[0].MaterialIDs,w.JobQueue[1].MaterialIDs));
			Check(w.JobQueue.All(j=>!j.Repeat && j.CraftTo==0));
		});
		Test("multi-component recipe preserves each selected material and existing head",()=>{
			var initial=Shop(); var def=game.GameDefs.WorkshopDefs.Values.First(d=>d.CraftableItems.Any(c=>c.Components.Length>1 && c.BlueprintID=="BLUEPRINTID_NONE")); var w=Shop(def.ID); var recipe=def.CraftableItems.First(c=>c.Components.Length>1 && c.BlueprintID=="BLUEPRINTID_NONE");
			var page=SelectRecipe(w,recipe); var materials=Materials(page); Check(materials.Count==recipe.Components.Length);
			w.CraftItem(recipe,new List<string>(materials)); var head=w.JobQueue[0];
			Call(page,"AddOrder"); Check(w.JobQueue.Count==2 && w.JobQueue[0]==head && w.JobQueue[1].MaterialIDs.SequenceEqual(materials));
		});
		Test("material picker callback updates selected component",()=>{
			var w=Shop(); var page=SelectRecipe(w); Draw();
			var recipe=(CraftableItem)Get(page,"mRecipe");
			TapLabel(recipe.Components[0].Quantity+" × "+Item.GroupName(recipe.Components[0].ItemID));
			var options=(string[])Get(ui,"mPickerOptions"); Check(options.Length>0);
			((Action<int>)Get(ui,"mPickerPick"))(options.Length-1); Call(ui,"CloseSheet");
			Check(Materials(page)[0]==((List<string>)MaterialCall("Options",recipe.Components[0])).Last());
		});
		Test("allowed and restricted materials never leak through Any wildcard",()=>{
			var w=Shop(); var c=new ItemComponent{ItemID=Recipe(w).Components[0].ItemID}; c.AllowedMaterials.AddRange(new[]{"A","B"}); c.RestrictedMaterials.Add("A");
			Check(((List<string>)MaterialCall("Options",c)).SequenceEqual(new[]{"B"}));
			c.AllowedMaterials.Clear(); Check(!((List<string>)MaterialCall("Options",c)).Contains("MATERIALID_NONE"));
		});
		Test("missing materials still permit a waiting order and show actionable reason",()=>{
			var w=Shop(); var page=SelectRecipe(w); Draw(500); Check(TextHas("Waiting for available")); Call(page,"AddOrder"); Draw(); Check(TextHas("Waiting for"));
		});
		Test("Back from recipe form cancels without creating orders",()=>{
			var w=Shop(); SelectRecipe(w); Call(ui,"BackFromPage"); Check(Page is WorkshopPage && w.JobQueue.Count==0);
		});
		Test("Run production closes pages resumes suspended workshop and unpauses game",()=>{
			var w=Shop(); var page=SelectRecipe(w); Call(page,"AddOrder"); w.Suspended=true;
			Draw(); TapLabel("Resume workshop & run"); Check(Pages.Count==0 && !ui.MapInputBlocked && !game.World.Paused.Value && !w.Suspended);
		});
		Test("Return to map preserves prior pause state",()=>{
			var w=Shop(); game.World.Paused.Value=true; ui.OpenWorkshopDetail(w); ui.ReturnToMap(); Check(game.World.Paused.Value);
			game.World.Paused.Value=false; ui.OpenWorkshopDetail(w); ui.ReturnToMap(); Check(!game.World.Paused.Value);
		});
		Test("gnome can claim progress and complete a job from mobile production queue",()=>{
			var w=Shop(); var page=SelectRecipe(w); var recipe=(CraftableItem)Get(page,"mRecipe"); var materials=new List<string>(Materials(page));
			Seed(recipe,materials,w.ComponentsPos()); Call(page,"AddOrder"); ui.ReturnToMap();
			var worker=Worker(recipe); var job=w.GetJob(worker) as CraftItemJob; Check(job!=null && job.RequiredComponents.Count==recipe.Components.Sum(c=>(int)c.Quantity));
			game.Fortress.JobBoard.AddJob(job); Check(game.Fortress.JobBoard.ClaimJob(job,worker));
			Check(job.ClaimedComponents.Count==job.RequiredComponents.Count && job.AreComponentsGathered());
			Check(job.Progress(worker,100)); game.Fortress.JobBoard.CompleteJob(job,worker);
			Check(w.JobQueue.Count==0 && w.CurrentOrder==null && game.Fortress.StockManager.QuantityInStock(recipe.ItemID,"MATERIALID_NONE")==recipe.Quantity);
		});
		Test("new mobile order does not cancel active production",()=>{
			var w=Shop(); var page=SelectRecipe(w); var recipe=(CraftableItem)Get(page,"mRecipe"); Seed(recipe,Materials(page),w.ComponentsPos()); Call(page,"AddOrder");
			var job=w.GetJob(Worker(recipe)); Check(job!=null); var current=w.CurrentOrder;
			ui.PushPage(page); Call(page,"AddOrder"); Check(w.JobQueue.Count==2 && w.CurrentOrder==current && w.Cell()!=null && game.Map.GetCell(w.CraftPos()).ProposedJob==job);
		});
		Test("queue details support repeat move to front and cancellation",()=>{
			var w=Shop(); var page=SelectRecipe(w); Set(page,"mBatches",2); Call(page,"AddOrder");
			var second=w.JobQueue[1]; ui.PushPage(new WorkshopOrderPage(ui,w,second)); Draw(); TapLabel("Repeat"); Check(second.Repeat);
			Draw(); TapLabel("Move to front"); Check(w.JobQueue[0]==second); ui.PushPage(new WorkshopOrderPage(ui,w,second)); Draw(); TapLabel("Cancel this order"); Check(w.JobQueue.Count==1 && !w.JobQueue.Contains(second));
		});
		Test("blocked output and suspension are visible without entering settings",()=>{
			var w=Shop(); w.Suspended=true; ui.OpenWorkshopDetail(w); Draw(); Check(TextHas("Workshop suspended"));
			var def=game.GameDefs.WorkshopDef(w.WorkshopID); for(int i=0;i<def.MaxCapacity;i++) game.Map.GetCell(w.NewItemPos()).Objects.Add(new GameEntity(w.NewItemPos()));
			Draw(); Check(TextHas("Output is full"));
		});
		Test("tile with overlap places production action before terrain and loose items",()=>{
			var w=Shop(); game.Map.GetCell(w.Position).Objects.Add(new GameEntity(w.Position)); ui.OpenCellSheet(w.Position); Check(Pages.Count==0);
			canvas.Hits.Clear(); MobileCanvas.RecordedText.Clear(); Call(ui,"DrawTileSheet",canvas,new Rectangle(36,180,1008,2100),180f);
			Check(TextHas("Production queue")); TapLabel(w.Name()); Check(Page is WorkshopPage);
		});
		Test("embedded floor wall axle and loose lists deduplicate same entity",()=>{
			var w=Shop(); var cell=game.Map.GetCell(w.Position); cell.EmbeddedFloor=w; cell.Objects.Add(w);
			Check(MobileUI.CellObjects(cell).Count==1 && MobileUI.CellObjects(null).Count==0);
		});
		Test("built container opens contents and contained item remains navigable",()=>{
			Shop(); var construction=((Dictionary<string,ConstructionDef>)Get(game.GameDefs,"mConstructionDefs")).Values.First(d=>game.GameDefs.ConstructionSettings.IsConstructedContainer(d.ID));
			var component=construction.Components[0]; string material=component.AllowedMaterials.FirstOrDefault()??game.GameDefs.Materials.Keys.First();
			var storage=new StorageContainer(new Vector3(4,4,0),component.ItemID,material); var item=new Item(storage.Position,Recipe(game.EntityManager.Entities[100] as Workshop).Components[0].ItemID,material); storage.ContainedResources.Add(item);
			var built=new ConstructedContainer(storage.Position,construction.ID,new List<Item>{storage}){ID=200}; game.Map.GetCell(built.Position).EmbeddedWall=built;
			ui.OpenCellSheet(built.Position); Check(Page is ObjectPage); Draw(); Check(TextHas("CONTENTS (1)")); TapLabel(item.Name()); Check(Get(ui,"mSheet").ToString()=="Item");
		});
		Test("mechanism controls open on embedded floor and create real lever job",()=>{
			Shop(); var def=((Dictionary<string,MechanismDef>)Get(game.GameDefs,"mMechanismDefs")).Values.First(d=>game.GameDefs.MechanismSettings.IsSwitch(d.MechanismID) && !d.PressureSwitch);
			var lever=new ToggleSwitch(new Vector3(4,4,0),def.MechanismID,new List<Item>()){ID=201}; game.Map.GetCell(lever.Position).EmbeddedFloor=lever;
			ui.OpenCellSheet(lever.Position); Check(Page is ObjectPage); Draw(); TapLabel("Pull lever"); Check(lever.Job is FlipLeverJob && game.Fortress.JobBoard.Jobs.Contains(lever.Job)); Draw(); TapLabel("Cancel pending change"); Check(lever.Job==null);
		});
		Test("existing details entrypoints avoid suppressed desktop windows",()=>{
			var w=Shop(); w.ShowBuildMenu(); Check(Page is WorkshopPage); ui.ReturnToMap();
			var d=((Dictionary<string,ConstructionDef>)Get(game.GameDefs,"mConstructionDefs")).Values.First(); var construction=new Construction(new Vector3(4,4,0),d.ID,new List<Item>()); construction.ShowDetailsUI(); Check(Page is ObjectPage);
		});
		Test("long recipe list resets scroll before opening form and after page reentry",()=>{
			var w=Shop(); ui.OpenWorkshopDetail(w); Draw(); TapLabel("Add production order");
			var pagesScroll=(Dictionary<string,float>)Get(ui,"mPageScroll");
			pagesScroll["page:"+Page.Key]=900;
			Draw(); TapLabel(Item.GroupName(Recipe(w).ItemID));
			Check(pagesScroll["page:"+Page.Key]==0); Draw(); Check(TextHas("Batches"));
			pagesScroll["page:"+Page.Key]=1200; string key=Page.Key; ui.PopPage();
			Check(!pagesScroll.ContainsKey("page:"+key)); Draw(); TapLabel("Add production order"); Check(pagesScroll["page:"+Page.Key]==0);
		});
		Test("quantity plus and confirmation hit targets work through scrolled form",()=>{
			var w=Shop(); var page=SelectRecipe(w); Draw(); TapLabel("+"); Draw(); Check(TextHas("2"));
			bool queued=false;
			for(int offset=0;offset<4000 && !queued;offset+=400) {
				Draw(offset);
				var text=MobileCanvas.RecordedText.FirstOrDefault(t=>t.Text=="Add to production queue" && t.Y>=0 && t.Y<2300);
				if(text.Text!=null) { TapLabel("Add to production queue"); queued=true; }
			}
			Check(queued && w.JobQueue.Count==2);
		});
		Test("claimed active order reports progress instead of missing reserved materials",()=>{
			var w=Shop(); var page=SelectRecipe(w); var recipe=(CraftableItem)Get(page,"mRecipe"); Seed(recipe,Materials(page),w.ComponentsPos()); Call(page,"AddOrder");
			var worker=Worker(recipe); var job=w.GetJob(worker); job.Claim(worker);
			Check((string)MaterialCall("Status",w,w.JobQueue[0])=="In progress");
		});
		Test("worker standing inside workshop keeps production reachable on character sheet",()=>{
			var w=Shop(); var worker=Bare<TouchCharacter>(); worker.Position=w.Position; Set(worker,"mHistory",Get(Worker(Recipe(w)),"mHistory")); var mind=Bare<Mind>(); var profession=Bare<Profession>(); profession.Title="Worker"; Set(mind,"mProfession",profession); Set(worker,"mMind",mind);
			game.Map.GetCell(w.Position).Characters.Add(worker); ui.OpenCellSheet(w.Position); Check(Pages.Count==0);
			canvas.Hits.Clear(); MobileCanvas.RecordedText.Clear(); Call(ui,"DrawCharacterSheet",canvas,new Rectangle(36,180,1008,2100),180f);
			TapLabel("Production: "+w.Name()); Check(Page is WorkshopPage);
		});
		Test("desktop details for prospector and every mechanism specialization route to mobile",()=>{
			Shop(); var prospector=new Prospector(new Vector3(4,4,0),new List<Item>()); prospector.ShowBuildMenu(); Check(Page is WorkshopPage); ui.ReturnToMap();
			var defs=((Dictionary<string,MechanismDef>)Get(game.GameDefs,"mMechanismDefs")).Values;
			foreach(var def in defs) {
				Mechanism mechanism;
				if(game.GameDefs.MechanismSettings.IsSwitch(def.MechanismID)) mechanism=new ToggleSwitch(new Vector3(4,4,0),def.MechanismID,new List<Item>());
				else mechanism=new Mechanism(new Vector3(4,4,0),def.MechanismID,new List<Item>());
				mechanism.ShowDetailsUI(); Check(Page is ObjectPage); ui.ReturnToMap();
			}
		});

		Test("pressure plate mobile control queues and cancels change setting",()=>{
			Shop(); var def=((Dictionary<string,MechanismDef>)Get(game.GameDefs,"mMechanismDefs")).Values.First(d=>d.PressureSwitch);
			var plate=new ToggleSwitch(new Vector3(4,4,0),def.MechanismID,new List<Item>()); ui.OpenObjectDetail(plate); Draw(); TapLabel("Change pressure setting"); Check(plate.Job is ReversePressurePlateJob); Draw(); TapLabel("Cancel pending change"); Check(plate.Job==null);
		});
		Test("handcrank and engine mobile controls use existing job APIs",()=>{
			Shop(); var defs=((Dictionary<string,MechanismDef>)Get(game.GameDefs,"mMechanismDefs")).Values;
			var crankDef=defs.First(d=>game.GameDefs.MechanismSettings.IsHandcrank(d.MechanismID));
			var crank=new Handcrank(new Vector3(4,4,0),crankDef.MechanismID,new List<Item>()); ui.OpenObjectDetail(crank); Draw(); TapLabel("Turn crank"); Check(crank.Job is TurnCrankJob); Draw(); TapLabel("Stop turning crank"); Check(crank.Job==null); ui.ReturnToMap();
			var engineDef=defs.First(d=>game.GameDefs.MechanismSettings.IsSteamEngine(d.MechanismID));
			var engine=new SteamEngine(new Vector3(5,5,0),engineDef.MechanismID,new List<Item>()); ui.OpenObjectDetail(engine); Draw(); TapLabel("Turn on"); Check(engine.Job is ToggleEngineJob); Draw(); TapLabel("Cancel pending change"); Check(engine.Job==null);
		});
		Test("multiple-output recipe quantity is batches not stock target",()=>{
			Shop(); var def=game.GameDefs.WorkshopDefs.Values.First(d=>d.CraftableItems.Any(c=>c.Quantity>1 && c.BlueprintID=="BLUEPRINTID_NONE")); var w=Shop(def.ID);
			var recipe=def.CraftableItems.First(c=>c.Quantity>1 && c.BlueprintID=="BLUEPRINTID_NONE"); var page=SelectRecipe(w,recipe); Set(page,"mBatches",3); Draw(); Check(TextHas((3*recipe.Quantity)+" ("+recipe.Quantity+" per batch)")); Call(page,"AddOrder"); Check(w.JobQueue.Count==3 && w.JobQueue.All(j=>j.CraftTo==0));
		});

		Console.WriteLine($"RESULT {passed} passed, {failed} failed; actual layout/hits and simulation, GPU primitives replaced.");
		return failed==0?0:1;
	}
}
