using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hades_Map_Editor.Data.Asset
{
    public class BiomeData
    {
        public Dictionary<string, AssetData> assetsData;
        public BiomeData()
        {
            assetsData = new Dictionary<string, AssetData>();
        }
        public List<AssetData> GetAssets()
        {
            return assetsData.Values.ToList();
        }
        public List<AssetData> GetAssetsByType(AssetType type)
        {
            return assetsData.Values.Where(assets => assets.type == type).ToList();
        }
        public AssetData GetAsset(string name)
        {
            return assetsData[name];
        }
    }
}
