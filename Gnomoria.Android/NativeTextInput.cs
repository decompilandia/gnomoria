using System;
using Android.App;
using Android.Content;
using Android.Views;
using Android.Views.InputMethods;
using Android.Widget;

namespace Gnomoria.Android
{
	/// <summary>Native Android soft-keyboard prompt used by the mobile UI text rows.</summary>
	public static class NativeTextInput
	{
		private static AlertDialog sDialog;

		public static void Show(Activity activity, string title, string initial, Action<string> done)
		{
			activity.RunOnUiThread(delegate
			{
				try
				{
					if (sDialog != null)
					{
						sDialog.Dismiss();
						sDialog = null;
					}
					EditText edit = new EditText(activity);
					edit.SetSingleLine(true);
					edit.SetText(initial ?? "", TextView.BufferType.Editable);
					edit.SelectAll();
					edit.ImeOptions = ImeAction.Done;
					LinearLayout wrapper = new LinearLayout(activity);
					wrapper.SetPadding(36, 12, 36, 0);
					wrapper.AddView(edit, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent));
					AlertDialog.Builder builder = new AlertDialog.Builder(activity);
					builder.SetTitle(title);
					builder.SetView(wrapper);
					builder.SetPositiveButton("OK", delegate
					{
						string value = edit.Text ?? "";
						sDialog = null;
						if (done != null)
						{
							done(value);
						}
					});
					builder.SetNegativeButton("Cancel", delegate
					{
						sDialog = null;
					});
					sDialog = builder.Create();
					sDialog.Window?.SetSoftInputMode(SoftInput.AdjustResize | SoftInput.StateVisible);
					sDialog.Show();
					edit.RequestFocus();
					InputMethodManager imm = activity.GetSystemService(Context.InputMethodService) as InputMethodManager;
					imm?.ShowSoftInput(edit, ShowFlags.Implicit);
				}
				catch (Exception ex)
				{
					global::Android.Util.Log.Error("Gnomoria", "NativeTextInput failed: " + ex);
				}
			});
		}
	}
}
