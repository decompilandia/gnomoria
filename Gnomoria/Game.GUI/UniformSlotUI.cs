using Game.GUI.Controls;

namespace Game.GUI;

public class UniformSlotUI
{
	public int PositionIndex;

	public ComboBox mUniformBox;

	public UniformSlotUI(Manager manager)
	{
		PositionIndex = -1;
		mUniformBox = new ComboBox(manager);
		mUniformBox.Init();
		mUniformBox.Width = 300;
		ComboBox comboBox = mUniformBox;
		EventHandler value = delegate
		{
			if (mUniformBox.ItemIndex != -1)
			{
				SquadPosition squadPosition = GnomanEmpire.Instance.Fortress.Military.Positions[PositionIndex];
				if (mUniformBox.ItemIndex == 0)
				{
					squadPosition.RemoveUniform();
				}
				else
				{
					squadPosition.SetUniform(GnomanEmpire.Instance.Fortress.Military.Uniforms[mUniformBox.ItemIndex - 1]);
				}
			}
		};
		comboBox.ItemIndexChanged += value;
		PopulateUniforms();
	}

	public void SelectUniform(int positionIndex)
	{
		PositionIndex = positionIndex;
		if (mUniformBox.Items.Count == 0)
		{
			PopulateUniforms();
		}
		SquadPosition squadPosition = GnomanEmpire.Instance.Fortress.Military.Positions[PositionIndex];
		SetUniform(squadPosition.Uniform);
	}

	public void SetUniform(Uniform uniform)
	{
		if (uniform == null)
		{
			mUniformBox.ItemIndex = 0;
			return;
		}
		Military military = GnomanEmpire.Instance.Fortress.Military;
		for (int i = 0; i < military.Uniforms.Count; i++)
		{
			if (uniform == military.Uniforms[i])
			{
				mUniformBox.ItemIndex = i + 1;
				break;
			}
		}
	}

	public void PopulateUniforms()
	{
		mUniformBox.Items.Clear();
		mUniformBox.Items.Add("NONE");
		foreach (Uniform uniform in GnomanEmpire.Instance.Fortress.Military.Uniforms)
		{
			mUniformBox.Items.Add(uniform.Name);
		}
	}
}
