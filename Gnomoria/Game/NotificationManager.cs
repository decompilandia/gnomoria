using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;

namespace Game;

public class NotificationManager
{
	private LinkedList<Notification> mRecentNotifications;

	private Dictionary<uint, List<Notification>> mNotifications;

	private Dictionary<uint, List<CombatReport>> mCombatLog;

	private List<ActiveCombatReport> mActiveCombatLog;

	public LinkedList<Notification> RecentNotifications => mRecentNotifications;

	public Dictionary<uint, List<Notification>> Notifications => mNotifications;

	public Dictionary<uint, List<CombatReport>> CombatLog => mCombatLog;

	public List<ActiveCombatReport> ActiveCombatLog => mActiveCombatLog;

	public NotificationManager()
	{
		mRecentNotifications = new LinkedList<Notification>();
		mNotifications = new Dictionary<uint, List<Notification>>();
		mCombatLog = new Dictionary<uint, List<CombatReport>>();
		mActiveCombatLog = new List<ActiveCombatReport>();
	}

	public NotificationManager(BinaryReader reader)
	{
		mRecentNotifications = new LinkedList<Notification>();
		int num = reader.ReadInt32();
		mNotifications = new Dictionary<uint, List<Notification>>(num);
		for (int i = 0; i < num; i++)
		{
			uint key = reader.ReadUInt32();
			int num2 = reader.ReadInt32();
			List<Notification> list = new List<Notification>(num2);
			for (int j = 0; j < num2; j++)
			{
				Notification notification = new Notification(reader);
				list.Add(notification);
				mRecentNotifications.AddLast(notification);
				if (mRecentNotifications.Count > 50)
				{
					mRecentNotifications.RemoveFirst();
				}
			}
			mNotifications[key] = list;
		}
		HistoryManager historyManager = GnomanEmpire.Instance.World.Region.Fortress.HistoryManager;
		uint day = GnomanEmpire.Instance.Region.Day;
		num = reader.ReadInt32();
		mCombatLog = new Dictionary<uint, List<CombatReport>>(num);
		for (int i = 0; i < num; i++)
		{
			uint key = reader.ReadUInt32();
			int num3 = reader.ReadInt32();
			List<CombatReport> list2 = new List<CombatReport>(num3);
			for (int j = 0; j < num3; j++)
			{
				CombatReport item = new CombatReport(reader, historyManager);
				list2.Add(item);
			}
			if (key >= day - 12)
			{
				mCombatLog[key] = list2;
			}
		}
		num = reader.ReadInt32();
		mActiveCombatLog = new List<ActiveCombatReport>(num);
		for (int i = 0; i < num; i++)
		{
			ActiveCombatReport activeCombatReport = new ActiveCombatReport(reader, historyManager);
			if (activeCombatReport.ActiveCombatants.Count > 0)
			{
				mActiveCombatLog.Add(activeCombatReport);
			}
			else if (activeCombatReport.Report.Messages.Count > 0)
			{
				AddCombatReport(activeCombatReport.Report);
			}
		}
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mNotifications.Count);
		foreach (KeyValuePair<uint, List<Notification>> mNotification in mNotifications)
		{
			writer.Write(mNotification.Key);
			writer.Write(mNotification.Value.Count);
			foreach (Notification item in mNotification.Value)
			{
				item.Serialize(writer);
			}
		}
		writer.Write(mCombatLog.Count);
		foreach (KeyValuePair<uint, List<CombatReport>> item2 in mCombatLog)
		{
			writer.Write(item2.Key);
			writer.Write(item2.Value.Count);
			foreach (CombatReport item3 in item2.Value)
			{
				item3.Serialize(writer);
			}
		}
		writer.Write(mActiveCombatLog.Count);
		foreach (ActiveCombatReport item4 in mActiveCombatLog)
		{
			item4.Serialize(writer);
		}
	}

	public void AddNotification(string message, bool log = true)
	{
		AddNotification(new Notification(message), log);
	}

	public void AddNotification(string message, Vector3 position, bool log = true)
	{
		AddNotification(new Notification(message, position), log);
	}

	private void AddNotification(Notification notification, bool log = true)
	{
		if (log)
		{
			uint day = GnomanEmpire.Instance.Region.Day;
			if (mNotifications.TryGetValue(day, out var value))
			{
				value.Add(notification);
			}
			else
			{
				value = new List<Notification>();
				value.Add(notification);
				mNotifications[day] = value;
			}
			mRecentNotifications.AddLast(notification);
			if (mRecentNotifications.Count > 50)
			{
				mRecentNotifications.RemoveFirst();
			}
		}
		if (GnomanEmpire.Instance.GuiManager.HUD != null)
		{
			GnomanEmpire.Instance.GuiManager.HUD.AddNotification(notification);
		}
	}

	public List<CombatMessage> GetCombatLog(CharacterHistory first, CharacterHistory second = null)
	{
		if (second != null)
		{
			foreach (ActiveCombatReport item in mActiveCombatLog)
			{
				if (item.ActiveCombatants.Contains(second))
				{
					if (!item.ActiveCombatants.Contains(first))
					{
						LeaveCombat(first);
						item.AddCombatant(first);
					}
					return item.Report.Messages;
				}
			}
		}
		foreach (ActiveCombatReport item2 in mActiveCombatLog)
		{
			if (item2.ActiveCombatants.Contains(first))
			{
				if (second != null)
				{
					item2.AddCombatant(second);
				}
				return item2.Report.Messages;
			}
		}
		ActiveCombatReport activeCombatReport = new ActiveCombatReport(first);
		if (second != null)
		{
			activeCombatReport.AddCombatant(second);
		}
		mActiveCombatLog.Add(activeCombatReport);
		return activeCombatReport.Report.Messages;
	}

	public void LeaveCombat(CharacterHistory history)
	{
		foreach (ActiveCombatReport item in mActiveCombatLog)
		{
			if (!item.ActiveCombatants.Contains(history))
			{
				continue;
			}
			if (item.RemoveCombatant(history))
			{
				if (item.Report.Messages.Count > 0)
				{
					AddCombatReport(item.Report);
				}
				mActiveCombatLog.Remove(item);
			}
			break;
		}
	}

	public List<CombatMessage> GetLastlog(CharacterHistory history)
	{
		foreach (ActiveCombatReport item in mActiveCombatLog)
		{
			if (item.ActiveCombatants.Contains(history))
			{
				return item.Report.Messages;
			}
		}
		for (int num = (int)GnomanEmpire.Instance.Region.Day; num >= 0; num--)
		{
			if (mCombatLog.TryGetValue((uint)num, out var value))
			{
				foreach (CombatReport item2 in value)
				{
					if (item2.Combatants.Contains(history))
					{
						return item2.Messages;
					}
				}
			}
		}
		return null;
	}

	private void AddCombatReport(CombatReport report)
	{
		uint day = GnomanEmpire.Instance.Region.Day;
		if (mCombatLog.TryGetValue(day, out var value))
		{
			value.Add(report);
			return;
		}
		value = new List<CombatReport>();
		value.Add(report);
		mCombatLog[day] = value;
	}

	public bool RemoveCombatReport(CombatReport report, uint day)
	{
		if (mCombatLog.TryGetValue(day, out var value) && value.Remove(report) && value.Count == 0)
		{
			mCombatLog.Remove(day);
			return true;
		}
		return false;
	}

	public void UpdateHistoryReferences(CharacterHistory original, CharacterHistory newHistory)
	{
		foreach (ActiveCombatReport item in mActiveCombatLog)
		{
			if (item.ActiveCombatants.Remove(original))
			{
				item.ActiveCombatants.Add(newHistory);
			}
			if (item.Report.Combatants.Remove(original))
			{
				item.Report.Combatants.Add(newHistory);
			}
		}
		foreach (KeyValuePair<uint, List<CombatReport>> item2 in mCombatLog)
		{
			foreach (CombatReport item3 in item2.Value)
			{
				if (item3.Combatants.Remove(original))
				{
					item3.Combatants.Add(newHistory);
				}
			}
		}
	}
}
