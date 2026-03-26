namespace PropertyGridSelectedTabRegression;

using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Reflection;
using System.Windows.Forms;

public partial class Form1 : Form
{
	private DesignSurface _designSurface;
	private IDesignerHost _designerHost;

	public Form1()
	{
		InitializeComponent();


		propertyGrid.PropertyTabs.RemoveTabType(typeof(System.Windows.Forms.PropertyGridInternal.PropertiesTab));
		propertyGrid.PropertyTabs.AddTabType(typeof(FilterdPropertyTab), PropertyTabScope.Static);

		InitializeDesigner();

		// This workaround manually sets the correct tab
		// WorkaroundForDotNet10();
	}

	private void WorkaroundForDotNet10()
	{
		if (propertyGrid.PropertyTabs.Count > 0)
		{
			var tabsField = typeof(PropertyGrid).GetField("_tabs", BindingFlags.NonPublic | BindingFlags.Instance);
			if (tabsField!.GetValue(propertyGrid) is IEnumerable tabs)
			{
				foreach (var item in tabs)
				{
					var selectedTabField = typeof(PropertyGrid).GetField("_selectedTab", BindingFlags.NonPublic | BindingFlags.Instance);
					selectedTabField!.SetValue(propertyGrid, item);
					break;
				}
			}
		}
	}

	private void InitializeDesigner()
	{
		_designSurface = new DesignSurface();
		_designSurface.BeginLoad(typeof(Form));

		_designerHost = (IDesignerHost)_designSurface.GetService(typeof(IDesignerHost));

		var rootComponent = (Form)_designerHost.RootComponent;
		rootComponent.Text = "Design Form";
		rootComponent.BackColor = System.Drawing.Color.White;

		var view = (Control)_designSurface.View;
		view.Dock = DockStyle.Fill;

		panelDesigner.Controls.Add(view);

		// in .NET8, the SelectedTab changes after assignment; in .NET10, it does not
		propertyGrid.SelectedObject = rootComponent;
	}
}