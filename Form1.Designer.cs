using System.ComponentModel.Design;

namespace PropertyGridSelectedTabRegression
{
	partial class Form1
	{
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Panel panelDesigner;
		private System.Windows.Forms.PropertyGrid propertyGrid;

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
				components.Dispose();
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			panelDesigner = new Panel();
			propertyGrid = new PropertyGrid();
			SuspendLayout();
			// 
			// panelDesigner
			// 
			panelDesigner.BorderStyle = BorderStyle.FixedSingle;
			panelDesigner.Dock = DockStyle.Fill;
			panelDesigner.Location = new Point(0, 0);
			panelDesigner.Name = "panelDesigner";
			panelDesigner.Size = new Size(807, 645);
			panelDesigner.TabIndex = 0;
			// 
			// propertyGrid
			// 
			propertyGrid.BackColor = SystemColors.Control;
			propertyGrid.Dock = DockStyle.Right;
			propertyGrid.Location = new Point(807, 0);
			propertyGrid.Name = "propertyGrid";
			propertyGrid.Size = new Size(250, 645);
			propertyGrid.TabIndex = 1;
			// 
			// Form1
			// 
			ClientSize = new Size(1057, 645);
			Controls.Add(panelDesigner);
			Controls.Add(propertyGrid);
			Name = "Form1";
			Text = "WinForms Designer Host";
			ResumeLayout(false);
		}
	}
}