using Game.GUI.Controls;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class TradeItemUI : Panel
{
	private Label mQuantity;

	private Label mItemName;

	private Label mValue;

	public TradeItemUI(Manager manager, int width, AvailableGood good, MerchantGoods tradeGoods, bool merchantStock)
		: base(manager)
	{
		Init();
		Height = 16;
		Width = width;
		Anchor = Anchors.Horizontal | Anchors.Top;
		Color = Color.Transparent;
		mQuantity = new Label(Manager);
		mQuantity.Init();
		mQuantity.Height = Height;
		mQuantity.Width = 50;
		mQuantity.Left = 0;
		mQuantity.Top = 0;
		mQuantity.Text = $"{good.mQuantity}x";
		Add(mQuantity);
		mItemName = new Label(Manager);
		mItemName.Init();
		mItemName.Anchor = Anchors.Horizontal | Anchors.Top;
		mItemName.Height = Height;
		mItemName.Width = ClientWidth - 100;
		mItemName.Left = mQuantity.Left + mQuantity.Width;
		mItemName.Top = 0;
		mItemName.Text = good.Name();
		Add(mItemName);
		mValue = new Label(Manager);
		mValue.Init();
		mValue.Anchor = Anchors.Top | Anchors.Right;
		mValue.Height = Height;
		mValue.Width = 50;
		mValue.Left = mItemName.Left + mItemName.Width;
		mValue.Top = 0;
		float num = good.Value();
		num = ((!merchantStock) ? (num * tradeGoods.BuyRate(good.ItemID)) : (num * tradeGoods.SellRate(good.ItemID)));
		mValue.Text = $"{num}";
		Add(mValue);
	}

	public void Select()
	{
		Color = Color.DarkRed;
	}

	public void Unselect()
	{
		Color = Color.Transparent;
	}

	public void Quantity(int qty)
	{
		mQuantity.Text = $"{qty}x";
	}

	protected override void OnMouseWheel(MouseEventArgs e)
	{
		base.OnMouseWheel(e);
		if (Parent != null)
		{
			Parent.SendMessage(Message.MouseWheel, e);
		}
	}
}
