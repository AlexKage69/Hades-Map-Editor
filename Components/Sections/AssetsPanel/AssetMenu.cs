using Hades_Map_Editor.Data;
using Hades_Map_Editor.Data.Asset;
using Hades_Map_Editor.Managers;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hades_Map_Editor.AssetsSection
{
    public class AssetMenu : Panel, IComponent
    {
        public ComboBox selectBiomeDropdown;
        Label selectBiomeLabel;
        Button addButton;
        AssetTable assetTable;
        public AssetMenu(Control parent, AssetTable assetTable)
        {
            Parent = parent;
            this.assetTable = assetTable;
            Initialize();
            Populate();
            //properties = new ThingTextProperties(this, panel);
        }
        public void Initialize()
        {
            Height = 32;
            Dock = DockStyle.Top;

            selectBiomeLabel = new Label();
            selectBiomeLabel.Text = "Group:";
            selectBiomeLabel.Dock = DockStyle.Left;
            selectBiomeLabel.AutoSize = true;

            selectBiomeDropdown = new ComboBox();
            selectBiomeDropdown.Size = new System.Drawing.Size(120, 32);
            selectBiomeDropdown.DropDownStyle = ComboBoxStyle.DropDownList;
            selectBiomeDropdown.TabIndex = 0;
            selectBiomeDropdown.Dock = DockStyle.Left;

            addButton = new FlatButton();
            addButton.Image = Configuration.GetIcon("add_button");
            addButton.Size = new Size(32, 32);
            addButton.Dock = DockStyle.Left;


            Controls.Add(addButton);
            Controls.Add(selectBiomeDropdown);
            Controls.Add(selectBiomeLabel);
        }
        public void Populate()
        { 
            selectBiomeDropdown.Enabled = false;
            addButton.Enabled = true;
            addButton.Enabled = true;
            selectBiomeDropdown.SelectedIndexChanged += new System.EventHandler(SelectBiome_SelectedIndexChanged);
        }

        public void LoadDropdown(List<string> groups)
        {
            selectBiomeDropdown.Items.Clear();
            if (groups.Count > 0)
            {
                selectBiomeDropdown.Enabled = true;
                selectBiomeDropdown.Items.AddRange(groups.ToArray());
                selectBiomeDropdown.SelectedItem = selectBiomeDropdown.Items[0];
                //ChangeGroup(selectBiomeDropdown.SelectedItem.ToString());
            }
            else
            {
                selectBiomeDropdown.Enabled = false;
                DisableTable();
            }
        }

        private void SelectBiome_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            string group = selectBiomeDropdown.SelectedItem.ToString();
            ChangeGroup(group);
        }
        private void ChangeGroup(string group)
        {
            AssetsManager am = AssetsManager.GetInstance();
            List<TilesetAsset> list = am.GetTilesetAssetsByGroup(group);
            assetTable.LoadAssetItems(list);
        }
        private void DisableTable()
        {
            assetTable.LoadAssetItems(new List<TilesetAsset>());
        }
    }
}
