using Hades_Map_Editor.AssetsSection;
using Hades_Map_Editor.Data.Asset;
using Hades_Map_Editor.Managers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hades_Map_Editor.AssetsSection
{
    public class AssetsPanel : SubPanel, IDataFeed, IComponent
    {
        AssetMenu assetMenu;
        AssetTable assetTable;
        PagingComponent paging;
        private int maxRow = 5, maxColumn = 7, wsize = 100, hsize = 120;

        public AssetsPanel(ProjectPage projectPage):base(projectPage,"Hades Assets")
        {
            Initialize();
            Populate();
        }
        public new void Initialize()
        {
            assetTable = new AssetTable(this);
            assetMenu = new AssetMenu(this, assetTable);
            paging = new PagingComponent(this, assetTable);

            BottomPanel.Controls.Add(paging);
            TopPanel.Controls.Add(assetMenu);
            ContentPanel.Controls.Add(assetTable);
        }
        public new void Populate()
        {
            RefreshData();
            closeButton.Click += CloseButton_Click;
        }

        public void RefreshData()
        {
            AssetsManager am = AssetsManager.GetInstance();
            assetMenu.LoadDropdown(am.GetGroups());
        }
        private void CloseButton_Click(object sender, EventArgs e)
        {
            parent.ToggleAssetsPanel();
        }
        public void ShowAssetTable(string group)
        {
        }
        /*public void Select(int selectedId)
{
   properties.Load(elementManager.GetElement(selectedId).info);
   this.selectedId = selectedId;
}*/
        /*public void CheckActive(bool value)
        {
            if(selectedId != 0)
            {
                elementManager.GetElement(selectedId).info.Active = value;
            }
        }*/
    }
}
