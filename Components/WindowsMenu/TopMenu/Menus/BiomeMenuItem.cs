using Hades_Map_Editor.Managers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hades_Map_Editor.TopMenu
{
    public class BiomeMenuItem : ToolStripMenuItem, IComponent
    {
        public ToolStripMenuItem
            newSection, newBiome, newBiomeFromPackage,
            fetchBiomesFromHades, fetchBiomesFromHades2,
            compileAssets;
        public BiomeMenuItem() : base("Biomes")
        {
            Initialize();
            Populate();
            Dock = DockStyle.Top;
        }
        public void Initialize()
        {
            ConfigManager configManager = ConfigManager.GetInstance();
            ((ToolStripDropDownMenu)(DropDown)).ShowImageMargin = true;
            ((ToolStripDropDownMenu)(DropDown)).ShowCheckMargin = false;

            newSection = new ToolStripMenuItem("New");
            newBiome = new ToolStripMenuItem("New Custom Biome");
            newBiomeFromPackage = new ToolStripMenuItem("New Biome from Package");

            fetchBiomesFromHades = new ToolStripMenuItem("Fetch From Hades");
            fetchBiomesFromHades2 = new ToolStripMenuItem("Fetch From Hades II");

            compileAssets = new ToolStripMenuItem("Compile Assets For Map");


            DropDownItems.Add(newSection);
            newSection.DropDownItems.Add(newBiome);
            newSection.DropDownItems.Add(newBiomeFromPackage);
            DropDownItems.Add(new ToolStripSeparator());
            DropDownItems.Add(fetchBiomesFromHades);
            DropDownItems.Add(fetchBiomesFromHades2);
            DropDownItems.Add(new ToolStripSeparator());
            DropDownItems.Add(compileAssets);

            /*foreach (string biome in AssetsManager.GetInstance().Biomes())
            {
                biomes.DropDownItems.Add(new ToolStripMenuItem(biome));
            }*/
        }

        public void Populate()
        {
            DropDownOpening += Self_Open;
            newBiome.Click += (s, e) => NewBiome_Action(s, e);
            newBiome.Enabled = false;
            newBiomeFromPackage.Click += (s, e) => NewBiomeFromPackage_Action(s, e);
            newBiomeFromPackage.Enabled = false;
            fetchBiomesFromHades.Click += (s, e) => FetchHadesAssets_Action(s, e);
            fetchBiomesFromHades2.Click += (s, e) => FetchHades2Assets_Action(s, e);
            compileAssets.Click += (s, e) => CompileAssets_Action(s, e);
        }

        private void NewBiome_Action(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }
        private void NewBiomeFromPackage_Action(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }
        private void FetchHadesAssets_Action(object sender, EventArgs e)
        {
            var am = AssetsManager.GetInstance();
            am.FetchHadesAssets();
        }
        private void FetchHades2Assets_Action(object sender, EventArgs e)
        {
            var am = AssetsManager.GetInstance();
            am.FetchHades2Assets();
        }
        private void CompileAssets_Action(object sender, EventArgs e)
        {
            var am = AssetsManager.GetInstance();
            am.CompileAssets();
        }
        private void Self_Open(object sender, EventArgs e)
        {
            //Console.WriteLine("Map Clicked");
            //FormManager formManager = FormManager.GetInstance();
            //bool hasMapOpen = formManager.HasTabOpen();
            //createElement.Enabled = hasMapOpen
            //createEmptyElement.Enabled = hasMapOpen;
        }
    }
}
