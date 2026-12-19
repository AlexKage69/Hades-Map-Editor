using Hades_Map_Editor.Data.Asset;
using Hades_Map_Editor.Managers;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Hades_Map_Editor.AssetsSection
{
    public class AssetTable : Panel, IComponent, IPaging
    {
        private List<TilesetAsset> assets;
        private int currentPage, maxPage;
        private int maxRow, maxColumn, wsize = 100, hsize = 118;
        private AssetItem[] assetsPanel;
        private AssetItem currentAsset;
        private Panel tablePanel;
        private EmptyAssetPanel emptyAssetPanel;
        private PagingComponent paging;

        public AssetTable(AssetsPanel assetsPanel, int maxRow = 5, int maxColumn = 7)
        {
            Parent = assetsPanel;
            this.maxRow = maxRow;
            this.maxColumn = maxColumn;
            Initialize();
            Populate();
            //properties = new ThingTextProperties(this, panel);
        }
        public void Initialize()
        {
            currentPage = -1;
            AutoSize = true;
            Dock = DockStyle.Fill;
            emptyAssetPanel = new EmptyAssetPanel(this);
            Controls.Add(emptyAssetPanel);
            BackColor = Color.Aquamarine;
            assetsPanel = new AssetItem[maxRow * maxColumn];
            assets = new List<TilesetAsset>();
            tablePanel = new Panel();
            tablePanel.AutoSize = true;
            tablePanel.BackColor = Color.Black;
            for (int i = 0; i < assetsPanel.Length; i++)
            {
                AssetItem panel = new AssetItem((AssetsPanel)Parent);
                assetsPanel[i] = panel;
                //panel.AutoSize = true;
                panel.Size = new System.Drawing.Size(wsize, hsize);
                panel.Location = new System.Drawing.Point((i % maxRow) * wsize, (i / maxRow) * hsize);
                panel.BackColor = (i % 2 == 0) ? System.Drawing.Color.CadetBlue : System.Drawing.Color.Cornsilk;
                tablePanel.Controls.Add(panel);
            }
            Controls.Add(tablePanel);

        }
        public void Populate()
        {
            EmptySwitch();
        }
        private void EmptySwitch()
        {
            if (assets.Count == 0)
            {
                emptyAssetPanel.Visible = true;
                tablePanel.Visible = true;
            }
            else
            {
                emptyAssetPanel.Visible = false;
                tablePanel.Visible = true;
            }
        }
        public int GetMaxPage()
        {
            return maxPage;
        }
        public void GoToPage(int pageNumber)
        {
            
            var pageCapacity = maxRow * maxColumn;
            for (int i = 0; i < assetsPanel.Length; i++) {
                var index = pageNumber * pageCapacity + i;
                if (index< assets.Count-1)
                {
                    assetsPanel[i].Visible = true;
                    assetsPanel[i].SetAsset(assets[index], new Size(wsize, wsize));
                }
                else
                {
                    assetsPanel[i].Visible = false;
                }
            }            
            paging.GoToPage(pageNumber);
        }

        public int GetCurrentPage()
        {
            return currentPage;
        }
        public void SelectAsset(AssetItem selected)
        {
            if(currentAsset != null)
            {
                currentAsset.Unselect();
            }
            foreach (var panel in assetsPanel)
            {
                if(panel == selected){
                    currentAsset = panel;
                    break;
                }
            }
        }

        public void LoadAssetItems(List<TilesetAsset> assets)
        {
            this.assets = assets;
            EmptySwitch();
            //maxContent = (assetsPanel.Length / (maxRow * maxColumn));
            paging.SetupPaging((int)Math.Ceiling((double)this.assets.Count / (maxRow * maxColumn)));
            GoToPage(0);
        }

        public void SetupPaging(PagingComponent paging)
        {
            this.paging = paging;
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
