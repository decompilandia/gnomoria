using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using Game;
using GameLibrary;
using IrrKlang;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;

static class Regression
{
	static int failures;
	static string root;
	static readonly BindingFlags Fields = BindingFlags.Instance | BindingFlags.NonPublic;
	static object Get(object target, string name) => target.GetType().GetField(name, Fields).GetValue(target);
	static void Set(object target, string name, object value) => target.GetType().GetField(name, Fields).SetValue(target, value);
	static void Assert(bool condition, string message) { if (!condition) throw new Exception(message); }
	static void Check(string name, Action test)
	{
		try { test(); Console.WriteLine("PASS " + name); }
		catch (Exception ex) { failures++; Console.WriteLine("FAIL " + name + ": " + ex.GetType().Name + ": " + ex.Message); }
	}
	static AudioManager Setup(params SFXEventDef[] definitions)
	{
		SoundEffect.Failure = null;
		SoundEffectInstance.Instances.Clear();
		SoundEffectInstance.VoiceLimit = 32;
		FreezeWatchdog.Messages.Clear();
		GnomanEmpire.Instance = new GnomanEmpire();
		var manager = new AudioManager();
		GnomanEmpire.Instance.AudioManager = manager;
		GnomanEmpire.Instance.Content.Definitions = definitions;
		manager.LoadContent();
		return manager;
	}
	static void Touch(string relative)
	{
		string path = Path.Combine(root, relative);
		Directory.CreateDirectory(Path.GetDirectoryName(path));
		File.WriteAllBytes(path, new byte[1]); // Playback doubles never decode these files.
	}
	static ISound Current(AudioManager manager) => (ISound)Get(manager, "mCurrentSong");
	static void NearEnd(AudioManager manager)
	{
		Set(Current(manager), "arbitraryStart", TimeSpan.FromMilliseconds(8000));
	}
	static SFXEventDef Shuffle(string id, string sound) => new() { ID = id, ShuffeList = { sound } };
	static SFXEvent StartEvent(string id)
	{
		var effect = new SFXEvent(id, Vector3.Zero);
		effect.Paused = false;
		return effect;
	}
	static int Main(string[] args)
	{
		root = args[0];
		Directory.CreateDirectory(root);
		GamePaths.ContentRoot = root;
		Environment.SetEnvironmentVariable("GNOMORIA_NO_AUDIO", null);
		Touch("Audio/SFX/present.wav");
		Touch("Audio/SFX/other.wav");
		Touch("Audio/Music/Classic/World-building.ogg");
		Touch("Audio/Music/Classic/Village Groove.ogg");

		foreach (bool visible in new[] { true, false })
		Check("next sound missing, camera visible=" + visible, () =>
		{
			var definition = Shuffle("test", "present");
			Setup(definition);
			var effect = StartEvent("test");
			((ISound)Get(effect, "mSFX")).Stop();
			definition.ShuffeList[0] = "missing";
			GnomanEmpire.Instance.Camera.Visible = visible;
			effect.Update(); effect.Update(); effect.Paused = false; effect.Stop();
			Assert(Get(effect, "mSFX") == null, "missing sound must leave null handle");
		});
		Check("next sound unavailable after backend disabled", () =>
		{
			var manager = Setup(Shuffle("test", "present"));
			var effect = StartEvent("test");
			((ISound)Get(effect, "mSFX")).Stop();
			Set(manager, "mAudioState", 2);
			Set(manager, "mAudioEngine", null);
			effect.Update();
			Assert(Get(effect, "mSFX") == null, "disabled backend must leave null handle");
		});
		Check("intro-only event completes without empty shuffle", () =>
		{
			Setup(new SFXEventDef { ID = "test", IntroList = { "present" } });
			var effect = StartEvent("test");
			((ISound)Get(effect, "mSFX")).Stop();
			effect.Update(); effect.Update();
			Assert(Get(effect, "mSFX") == null, "intro-only event should finish");
		});
		Check("empty event is silent", () =>
		{
			Setup(new SFXEventDef { ID = "test" });
			StartEvent("test").Update();
		});
		Check("empty loop falls through to shuffle", () =>
		{
			var definition = Shuffle("test", "present"); definition.Loop = "";
			Setup(definition);
			Assert(Get(StartEvent("test"), "mSFX") != null, "empty loop hid valid shuffle");
		});
		Check("intro transitions to playing loop", () =>
		{
			Setup(new SFXEventDef { ID = "test", IntroList = { "present" }, Loop = "other" });
			var effect = StartEvent("test");
			var first = Get(effect, "mSFX"); ((ISound)first).Stop();
			effect.Update();
			var next = (ISound)Get(effect, "mSFX");
			Assert(next != first && next.Looped && !next.Paused, "intro->loop state");
			effect.Paused = false;
			Assert(!next.Paused && !next.Finished, "job resume should play");
		});
		Check("engine cleanup before event update", () =>
		{
			var manager = Setup(Shuffle("test", "present"));
			var effect = StartEvent("test");
			((ISound)Get(effect, "mSFX")).Stop();
			manager.Update(0.1f);
			effect.Update();
			Assert(Get(effect, "mSFX") != null, "event did not advance after disposal");
		});
		Check("missing and null event IDs are silent", () =>
		{
			Setup(); StartEvent("unknown").Update();
			StartEvent(null).Update();
		});
		Check("catalog exceptions propagate", () =>
		{
			var manager = Setup();
			var failure = new InvalidDataException("bad catalog");
			GnomanEmpire.Instance.Content.Failure = failure;
			try { manager.LoadContent(); } catch (InvalidDataException ex) { Assert(ex == failure, "wrong exception"); return; }
			throw new Exception("catalog error was swallowed");
		});
		Check("missing file reason persisted once, late file retried", () =>
		{
			var manager = Setup();
			File.Delete(Path.Combine(root, "Audio/SFX/late.wav"));
			Assert(manager.CreateSFX("late", Vector3.Zero) == null, "expected missing file");
			manager.CreateSFX("late", Vector3.Zero);
			Assert(FreezeWatchdog.Messages.Count(m => m.Contains("late.wav")) == 1, "missing path diagnostic absent or repeated");
			Touch("Audio/SFX/late.wav");
			Assert(manager.CreateSFX("late", Vector3.Zero) != null, "late extraction negatively cached");
		});
		Check("backend exception persists stack and disables audio", () =>
		{
			var manager = Setup();
			SoundEffect.Failure = new InvalidOperationException("backend failure");
			try
			{
				Assert(manager.CreateSFX("present", Vector3.Zero) == null, "expected optional-backend fallback");
				Assert(FreezeWatchdog.Messages.Any(m => m.Contains("backend failure") && m.Contains("FromStream")), "full backend exception not persisted");
				Assert((int)Get(manager, "mAudioState") == 2, "audio not disabled");
			}
			finally { SoundEffect.Failure = null; }
		});
		Check("unavailable backend reason deduplicated", () =>
		{
			var manager = Setup(); Set(manager, "mAudioState", 0);
			manager.CreateSFX("present", Vector3.Zero); manager.CreateSFX("present", Vector3.Zero);
			Assert(FreezeWatchdog.Messages.Count(m => m.Contains("state=0")) == 1, "initialization diagnostic absent or repeated");
		});

		foreach (float fade in new[] { 0f, 0.25f, 5f })
		Check("end-of-song fade uses 2.5s after initial fade=" + fade, () =>
		{
			var manager = Setup(); manager.PlaySong("title", fade);
			if (fade > 0f) manager.Update(fade);
			NearEnd(manager); manager.Update(0f); manager.Update(0.1f);
			Assert(Math.Abs(Current(manager).Volume - 0.96f) < 0.001f, "fade used stale duration");
		});
		Check("fade stops at exact zero", () =>
		{
			var manager = Setup(); manager.PlaySong("title"); NearEnd(manager);
			manager.Update(0f); manager.Update(2.5f);
			Assert(Current(manager).Finished, "exact fade boundary did not stop");
		});
		Check("new song clears old fade", () =>
		{
			var manager = Setup(); manager.PlaySong("title"); manager.FadeOutSong("title", 5f);
			Current(manager).Stop(); manager.PlaySong("day0"); manager.Update(0.5f);
			Assert(Current(manager).Volume == 1f, "old fade leaked into next song");
		});
		Check("zero fade-out stops immediately", () =>
		{
			var manager = Setup(); manager.PlaySong("title"); manager.FadeOutSong("title", 0f);
			Assert(Current(manager).Finished, "zero fade did not stop");
		});
		Check("missing next song leaves null safely", () =>
		{
			var manager = Setup(); manager.PlaySong("title"); manager.PlaySong("missing");
			Current(manager).Stop(); manager.Update(0f);
			Assert(Current(manager) == null, "expected null song");
		});
		Check("missing replacement song on style change", () =>
		{
			var manager = Setup(); manager.PlaySong("title");
			GnomanEmpire.Instance.Settings.MusicStyle = 1;
			manager.MusicStyle = 1;
			Assert(Current(manager) == null, "expected null replacement song");
		});

		Check("ISound clamps invalid volumes", () =>
		{
			var instance = new SoundEffectInstance();
			var sound = new ISound(instance, Stopwatch.StartNew(), 1000);
			foreach (float input in new[] { -1f, 2f, float.PositiveInfinity, float.NegativeInfinity, float.NaN, 0.5f })
			{
				sound.Volume = input;
				Assert(float.IsFinite(instance.Volume) && instance.Volume >= 0 && instance.Volume <= 1, "invalid backend volume");
			}
			Assert(sound.Volume == 0.5f, "valid volume changed");
		});
		Check("volume configuration normalized", () =>
		{
			var manager = Setup(); manager.MusicVolume = 2; manager.SFXVolume = -1;
			Assert(manager.MusicVolume == 1 && manager.SFXVolume == 0, "configuration outside range");
			manager.MusicVolume = float.NaN; manager.SFXVolume = float.NaN;
			Assert(manager.MusicVolume == 0 && manager.SFXVolume == 0, "NaN configuration");
		});
		Check("Dispose and public sound access after cleanup", () =>
		{
			var sound = new ISound(new SoundEffectInstance(), Stopwatch.StartNew(), 1000);
			sound.Dispose(); sound.Dispose(); sound.Stop(); sound.Volume = 0.5f; sound.Paused = false; sound.Looped = true;
			Assert(sound.Finished && sound.Paused && sound.PlayPosition == 0 && sound.Volume == 0, "disposed handle access");
		});
		Check("stream Dispose idempotent", () =>
		{
			var sound = new ISound("unused.ogg"); sound.Dispose(); sound.Dispose();
		});
		Check("zero duration position is zero", () =>
		{
			var sound = new ISound(new SoundEffectInstance(), Stopwatch.StartNew(), 0);
			Assert(sound.PlayPosition == 0, "zero duration position");
		});
		Check("WAV duration includes whole seconds", () =>
		{
			var manager = Setup();
			Assert(manager.CreateSFX("present", Vector3.Zero).PlayLength == 1234, "WAV duration truncated to component");
		});
		Check("161 queued jobs reserve no voices; only two active", () =>
		{
			var manager = Setup(Shuffle("test", "present"));
			var events = Enumerable.Range(0, 161).Select(_ => new SFXEvent("test", Vector3.Zero)).ToArray();
			Assert(SoundEffectInstance.ActiveVoices == 0, "queued jobs reserve native voices");
			events[0].Paused = false; events[1].Paused = false;
			Assert(SoundEffectInstance.ActiveVoices == 2 && (int)Get(manager, "mAudioState") == 1, "active jobs not playing");
		});
		Check("pause and stop release voice, resume works after engine cleanup", () =>
		{
			var manager = Setup(Shuffle("test", "present"));
			var effect = StartEvent("test");
			effect.Paused = true;
			Assert(SoundEffectInstance.ActiveVoices == 0, "paused event holds a voice");
			((ISoundEngine)Get(manager, "mAudioEngine")).Update();
			effect.Paused = false;
			Assert(SoundEffectInstance.ActiveVoices == 1 && !effect.Paused, "resume did not recreate sound");
			effect.Stop(); effect.Update();
			Assert(SoundEffectInstance.ActiveVoices == 0 && effect.Paused, "stopped event restarted");
		});
		Check("400 job pause resume cycles stay below voice limit", () =>
		{
			var manager = Setup(Shuffle("test", "present"));
			var events = Enumerable.Range(0, 161).Select(_ => new SFXEvent("test", Vector3.Zero)).ToArray();
			var engine = (ISoundEngine)Get(manager, "mAudioEngine");
			for (int i = 0; i < 400; i++)
			{
				var effect = events[i % events.Length];
				effect.Paused = false; effect.Update(); effect.Paused = true; engine.Update();
				Assert(SoundEffectInstance.ActiveVoices == 0 && (int)Get(manager, "mAudioState") == 1, "voice leak at cycle " + i);
			}
		});
		Check("WAV handles do not allocate streaming decoder buffer", () =>
		{
			var manager = Setup();
			Assert(Get(manager.CreateSFX("present", Vector3.Zero), "floatBuffer") == null, "192 KB decoder buffer allocated for WAV");
		});
		Console.WriteLine("TOTAL failures=" + failures);
		return failures == 0 ? 0 : 1;
	}
}
