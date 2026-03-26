namespace PropertyGridSelectedTabRegression;

using System.ComponentModel;
using System.Windows.Forms.Design;

internal class FilterdPropertyTab : PropertyTab
{
	public override PropertyDescriptorCollection? GetProperties(object component, Attribute[]? attributes)
	{
		PropertyDescriptor? pdText = null;
		foreach (PropertyDescriptor pd in TypeDescriptor.GetProperties(component, attributes))
		{
			if (pd.Name == "Text")
			{
				pdText = pd;
				break;
			}
		}
		return pdText != null ? new PropertyDescriptorCollection([pdText]) : new PropertyDescriptorCollection([]); ;
	}

	public override string? TabName => nameof(FilterdPropertyTab);

	public override Bitmap? Bitmap { get; } = new(16, 16);
}