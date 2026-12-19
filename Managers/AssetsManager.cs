using Hades_Map_Editor.Data.Asset;
using Hades_Map_Editor.Data.Map;
using Hades_Map_Editor.Data.Raw;
using Hades_Map_Editor.Properties;
using IronPython.Hosting;
using IronPython.Modules;
using Microsoft.Scripting.Hosting;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.IO.Packaging;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Shapes;
using static Hades_Map_Editor.Managers.AssetWorker;

namespace Hades_Map_Editor.Managers
{
    public class AssetsManager
    {
        public CompileData data;
        private static AssetsManager _instance;
        private AssetWorker worker;
        private FormManager form;
        //private bool processOngoing;
        public static AssetsManager GetInstance()
        {
            if (_instance == null)
            {
                _instance = new AssetsManager();
            }
            return _instance;
        }
        private AssetsManager() {
            worker = new AssetWorker();
            form = FormManager.GetInstance();
            IOManager io = IOManager.GetInstance();
            try
            {
                data = io.LoadAssets();
                if (data == null)
                {
                    data = new CompileData();
                }
            }
            catch (Exception e)
            {
                data = new CompileData();
            }
        }
        /*public void LoadImages(string selectedBiome = "all")
        {
            if (selectedBiome == "all")
            {
                foreach (var biome in biomes)
                {
                    foreach (var type in biome.Value.assetsData)
                    {
                        foreach (var asset in type.Value)
                        {
                            asset.Value.LoadImage();
                        }
                    }
                }
            }
            else
            {
                if (biomeData.ContainsKey(selectedBiome))
                {
                    foreach (var type in biomeData[selectedBiome].assetsData)
                    {
                        foreach (var asset in type.Value)
                        {
                            asset.Value.LoadImage();
                        }
                    }
                }
            }
        }*/
        public List<TilesetAsset> GetTilesetAssetsByGroup(string groupName)
        {
            return data.GetTilesetsByGroup(groupName);
        }
        public List<string> GetGroups()
        {
            return data.GetGroups();
        }
        /*public List<string> BiomesFiltered(AssetType type)
        {
            AssetData ad = (gameVersion == GameVersion.Hades) ? hadesAssets : hades2Assets;
            return ad.biomeData.Where(v => { return v.Value.assetsData.ContainsKey(type) && v.Value.assetsData[type].Keys.Count > 0; }).ToDictionary(i => i.Key, i => i.Value).Keys.ToList();
        }*/
        public bool HasLoadedResources()
        {
            ConfigManager configManager = ConfigManager.GetInstance();
            return Directory.GetDirectories(configManager.GetConfigurations().resourcesPath).Any();
        }
        public bool HasGroups()
        {
            return data.GetGroups().Count > 0;
        }
        public void FetchAssets(List<string> paths)
        {
            RunWorkerAsync(new WorkerArgs { paths = paths, job = WorkerType.Fetch });
        }
        public void FetchHadesAssets()
        {
            ConfigManager config = ConfigManager.GetInstance();
            List<string> list = new List<string>();
            string basePath = config.GetConfigurations().hadesPath +"\\Content\\Win\\Packages\\";
            list.Add(basePath + "Chaos.pkg");
            list.Add(basePath + "DeathArea.pkg");
            list.Add(basePath + "Elysium.pkg");
            list.Add(basePath + "Erebus.pkg");
            list.Add(basePath + "Styx.pkg");
            list.Add(basePath + "Surface.pkg");
            list.Add(basePath + "Tartarus.pkg");
            FetchAssets(list);
        }
        public void FetchHades2Assets()
        {
            ConfigManager config = ConfigManager.GetInstance();
            List<string> list = new List<string>();
            string basePath = config.GetConfigurations().hades2Path + "\\Content\\Packages\\1080p\\";
            //list.Add(basePath + "BiomeB.pkg");
            //list.Add(basePath + "BiomeC.pkg");
            //list.Add(basePath + "BiomeChaos.pkg");
            //list.Add(basePath + "BiomeDream.pkg");
            //list.Add(basePath + "BiomeF.pkg");
            //list.Add(basePath + "BiomeG.pkg");
            //list.Add(basePath + "BiomeH.pkg");
            list.Add(basePath + "BiomeHub.pkg");
            //list.Add(basePath + "BiomeI.pkg");
            //list.Add(basePath + "BiomeIHouse.pkg");
            //list.Add(basePath + "BiomeMap.pkg");
            //list.Add(basePath + "BiomeN.pkg");
            //list.Add(basePath + "BiomeO.pkg");
            //list.Add(basePath + "BiomeP.pkg");
            //list.Add(basePath + "BiomeQ.pkg");
            //list.Add(basePath + "BiomeQEnding.pkg");
            FetchAssets(list);
        }
        public string DecodeThingBin(string path)
        {
            //RunWorkerAsync(new WorkerArgs { paths = new List<string> { path }, job = WorkerType.Decode });
            var configManager = ConfigManager.GetInstance();
            string pythonPath = configManager.GetConfigurations().pythonPath + @"\python.exe";
            string filename = System.IO.Path.GetDirectoryName(path)+"\\"+ System.IO.Path.GetFileNameWithoutExtension(path);
            string sourcePath = path;
            string targetPath = System.IO.Path.GetDirectoryName(path) + System.IO.Path.GetFileNameWithoutExtension(path) + ".thing_text";
            string pythonScriptPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetEntryAssembly().Location) + "\\Python\\map_decode.py";

            if (!File.Exists(pythonPath))
            {
                throw (new Exception());
            }
            new Process
            {
                StartInfo = {
                    FileName = pythonPath,
                    Arguments = string.Format("\"{0}\" \"{1}\" \"{2}\"", pythonScriptPath, filename, filename),
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    LoadUserProfile = true,
                    CreateNoWindow = true
                },
                EnableRaisingEvents = true
            }.Start();

            bool runningScripts = true;
            string thingtextpath = System.IO.Path.GetDirectoryName(path) + "\\" + System.IO.Path.GetFileNameWithoutExtension(path)+ ".thing_text";
            while (runningScripts)
            {
                runningScripts = !File.Exists(thingtextpath);
                Thread.Sleep(5000);
            }
            return thingtextpath;
        }
        public void EncodeThingBin(string path)
        {
            RunWorkerAsync(new WorkerArgs { paths = new List<string> { path }, job = WorkerType.Encode });
        }
        public void CompileAssets()
        {
            RunWorkerAsync(new WorkerArgs { paths = null, job = WorkerType.Compile });
        }
        private void RunWorkerAsync(WorkerArgs args)
        {
            worker.RunWorkerAsync(args);
            form.StartLoading();
        }
        /*public void CompileAssets()
        {
            FormManager formManager = FormManager.GetInstance();
            var task = Task.Factory.StartNew(() =>
            {
                AssetData assets = new AssetData();
                ConfigManager configManager = ConfigManager.GetInstance();
                Console.WriteLine("Start Compilation");
                var directories = Directory.GetDirectories(configManager.GetPath(ConfigType.ResourcesPath));
                foreach (var fulldirectory in directories)
                {
                    string manifestPath = fulldirectory + @"\manifest";
                    if (!Directory.Exists(manifestPath))
                    {
                        continue;
                    }
                    string directory = Path.GetFileName(fulldirectory);
                    assets.biomeData.Add(directory, new BiomeAssetData());
                    var assetFiles = Directory.GetFiles(manifestPath);
                    foreach (var assetFile in assetFiles)
                    {
                        using (StreamReader r = new StreamReader(assetFile))
                        {
                            string json = r.ReadToEnd();
                            var asset = JsonConvert.DeserializeObject<RawAtlasJson>(json);
                            asset.AppendAssets(new BiomeAssetData());
                            formManager.GetBottomMenu().SetStatuts(asset.name);
                        }
                    }
                }
                IOManager saveManager = IOManager.GetInstance();
                saveManager.SaveAssets(assets);
                this.assets = assets;
                formManager.EndLoading();
                formManager.GetBottomMenu().SetStatuts("Compiling - done");
            });
        }*/
        /*public void LoadImages()
        {
            assets.LoadImages();
        }*/
        public TilesetAsset GetTileset(string name)
        {
            return data.GetTilesetByName(name);
        }
        
        /*public List<string> GetAllNames()
        {
            return assets.Where((v)=> { return v.Value.GetAssetType() == MapAssetType.Tileset; }).ToDictionary(i => i.Key, i => i.Value).Keys.ToList().GetRange(0,5);
        }
        public Image GetImage(string subAssetName)
        {
            return assets[subAssetName].GetImage();
        }*/
        /*public Image CreateImage()
        {
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(@"C:\SomeFolder\Images\image.png");
            bitmap.DecodePixelWidth = 100;
            bitmap.EndInit();
            return new Image { Source = bitmap, Margin = new Thickness(0), Stretch = Stretch.None, ClipToBounds = false };
        }*/
    }
    public class AssetWorker : BackgroundWorker
    {
        public struct WorkerArgs
        {
            public WorkerType job { get; set; }
            public List<string> paths { get; set; }
        }
        public enum WorkerType
        {
            Fetch, // use path & multiple
            Compile, // none
            Export, // use path
            Decode, // use path
            Encode // use path
        }
        int doneProcess, maxProcess;
        
        ConfigManager configManager;
        FormManager form;
        public AssetWorker() : base()
        {
            form = FormManager.GetInstance();
            WorkerReportsProgress = true;
            configManager = ConfigManager.GetInstance();
            DoWork += _DoWork;
            ProgressChanged += _ProgressChanged;
            RunWorkerCompleted += _RunWorkerCompleted;
        }
        private void _DoWork(object sender, DoWorkEventArgs e)
        {
            if (e.Argument is WorkerArgs args)
            {
                var job = args.job;
                var paths = args.paths;

                switch (job)
                {
                    case WorkerType.Fetch:
                        FetchAssetsFromGameAsync(paths);
                        break;
                    case WorkerType.Compile:
                        CompileAsset();
                        break;
                    case WorkerType.Decode:
                        ExtractThingBin(paths[0]);
                        break;
                    case WorkerType.Encode:
                        throw new NotImplementedException();
                    case WorkerType.Export:
                        throw new NotImplementedException();
                    default: break;

                }
            }
        }
        private void _ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            form.ChangeLoadingStatus(e.ProgressPercentage, e.UserState.ToString());
        }
        private void _RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            form.EndLoading();
        }
        // Compile all images in Resources to Assets to be seen
        private void CompileAsset()
        {
            AssetsManager am = AssetsManager.GetInstance();
            var doneProcess = 0;
            //FormManager formManager = FormManager.GetInstance();
            ConfigManager configManager = ConfigManager.GetInstance();
            string resourcesPath = configManager.GetConfigurations().resourcesPath;
            var packagesDirectory = Directory.GetDirectories(resourcesPath);
            CompileData data = new CompileData();
            foreach (var packageDirectory in packagesDirectory)
            {
                double percent = ((double)doneProcess / (double)packagesDirectory.Length);
                ReportProgress((int)(percent * 100), "Processed:" + doneProcess + "/" + packagesDirectory.Length);
                string texturePath = packageDirectory + @"\textures";
                if (!Directory.Exists(texturePath))
                {
                    continue;
                }
                string tilesetPath = texturePath + @"\Tilesets";
                if (Directory.Exists(tilesetPath))
                {
                    var groups = Directory.GetDirectories(tilesetPath);
                    List<TilesetAsset> list = new List<TilesetAsset>();
                    foreach (var group in groups)
                    {
                        var groupName = new DirectoryInfo(group).Name;
                        foreach (var tilesetImage in Directory.GetFiles(group, "*.png"))
                        {
                            var duplicate = data.tilesets.Find(t => t.Compare(tilesetImage));
                            if (duplicate != null)
                            {
                                duplicate.duplicates.Add(tilesetImage);
                            }
                            else
                            {
                                data.tilesets.Add(new TilesetAsset(tilesetImage));
                            }
                        }
                    }
                }
                doneProcess++;
                //Animations, Fx, Screens
            }
            am.data = data;
            IOManager saveManager = IOManager.GetInstance();
            saveManager.SaveAssets(am.data);
        }
        // ThingBin to ThingText
        private void ExtractThingBin(string thingBinPath)
        {
            ReportProgress(0, "Extracting Thing_bin");
            var configManager = ConfigManager.GetInstance();
            string pythonPath = configManager.GetConfigurations().pythonPath + @"\python.exe";
            string filename = new DirectoryInfo(thingBinPath).Name + System.IO.Path.GetFileNameWithoutExtension(thingBinPath);
            string sourcePath = thingBinPath;
            string targetPath = new DirectoryInfo(thingBinPath).Name + System.IO.Path.GetFileNameWithoutExtension(thingBinPath)+".thing_text";
            string pythonScriptPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetEntryAssembly().Location) + "\\Python\\map_decode.py";

            if (!File.Exists(pythonPath))
            {
                throw (new Exception());
            }
            var process = new Process
            {
                StartInfo = {
                    FileName = pythonPath,
                    Arguments = string.Format("\"{0}\" \"{1}\" \"{2}\"", pythonScriptPath, filename, filename),
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    LoadUserProfile = true,
                    CreateNoWindow = true
                },
                EnableRaisingEvents = true
            };

            process.Start();
            /*process.Exited += (sender, args) =>
            {
                //process.Dispose();
            };*/
        }
        // FETCH JOB
        private void FetchAssetsFromGameAsync(List<string> paths)
        {
            Dictionary<string, bool> hasManifest = new Dictionary<string, bool>();
            string resourcesPath = configManager.GetConfigurations().resourcesPath;
            foreach (var path in paths)
            {
                RunProcess(path);
                string packageName = System.IO.Path.GetFileNameWithoutExtension(path);
                string targetPath = resourcesPath + @"\" + packageName;
                hasManifest.Add(targetPath, false);
            }
                bool runningScripts = true;
                while (runningScripts)
                {
                    foreach (var path in hasManifest.ToList()) {
                        string manifest = path.Key +"\\manifest";
                        if (!path.Value)
                        {
                            if (Directory.Exists(manifest)){
                                hasManifest[path.Key] = true;
                            }
                        }
                    }
                    var doneProcess = hasManifest.Where(p => { return p.Value; }).ToList().Count;
                    double percent = ((double) doneProcess / (double)paths.Count);
                    ReportProgress((int)(percent * 100), "Processed:" + doneProcess + "/" + hasManifest.Count);
                    runningScripts = doneProcess != hasManifest.Count;
                    Thread.Sleep(15000);
            }
        }

        private Process RunProcess(string packagePath)
        {
            string resourcesPath = configManager.GetConfigurations().resourcesPath;
            string pythonPath = configManager.GetConfigurations().pythonPath + @"\python.exe";
            string packageName = System.IO.Path.GetFileNameWithoutExtension(packagePath);
            string sourcePath = packagePath;
            string targetPath = resourcesPath + @"\" + packageName;
            string pythonScriptPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetEntryAssembly().Location) + "\\Python\\assets_extract.py";
            if (Directory.Exists(targetPath))
            {
                Directory.Delete(targetPath, true);
            }
            Directory.CreateDirectory(targetPath);

            if(!File.Exists(pythonPath))
            {
                throw (new Exception());
            }
            var process = new Process
            {
                StartInfo = {
                    FileName = pythonPath,
                    Arguments = string.Format("\"{0}\" \"{1}\" \"{2}\"", pythonScriptPath, sourcePath, targetPath),
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    LoadUserProfile = true,
                    CreateNoWindow = true
                },
                EnableRaisingEvents = true
            };

            process.Start();
            /*process.Exited += (sender, args) =>
            {
                //process.Dispose();
            };*/
            return process;
        }
    }
    public class CompileAssetWorker : BackgroundWorker{
        AssetsManager am;
        int doneProcess, maxProcess;
        public CompileAssetWorker() : base()
        {
            am = AssetsManager.GetInstance();
            DoWork += CompileAsset;
            RunWorkerCompleted += RunWorkerCompletedFunc;
        }
        private void RunWorkerCompletedFunc(object sender, RunWorkerCompletedEventArgs e)
        {
            FormManager formManager = FormManager.GetInstance();
            formManager.EndLoading();
        }
        private void CompileAsset(object sender, DoWorkEventArgs e)
        {
            doneProcess = 0;
            maxProcess = 0;
            //FormManager formManager = FormManager.GetInstance();
            ConfigManager configManager = ConfigManager.GetInstance();
            string resourcesPath = configManager.GetConfigurations().resourcesPath;
            var directories = Directory.GetDirectories(resourcesPath);
            
            foreach (var fulldirectory in directories)
            {
                string manifestPath = fulldirectory + @"\manifest";
                if (!Directory.Exists(manifestPath))
                {
                    continue;
                }
                string directory = System.IO.Path.GetFileName(fulldirectory);
                var assetFiles = Directory.GetFiles(manifestPath);

                var newBiome = new BiomeData();
                maxProcess += assetFiles.Length;
                foreach (var assetFile in assetFiles)
                {
                    using (StreamReader r = new StreamReader(assetFile))
                    {
                        string json = r.ReadToEnd();
                        var asset = JsonConvert.DeserializeObject<RawAtlasJson>(json);
                        //asset.AppendAssets(newBiome[directory]);
                    }
                    UpdateDialogMessage(0, directory +"["+ System.IO.Path.GetFileNameWithoutExtension(assetFile).Split('.')[0] + "]");
                }
                //am.AddBiome(directory, newBiome);
            }
            IOManager saveManager = IOManager.GetInstance();
            //saveManager.SaveAssets(am.);
            //am.SetAssets(assets);
        }
        private void UpdateDialogMessage(int percent, string message)
        {
            doneProcess += 1;
            FormManager formManager = FormManager.GetInstance();
            formManager.ChangeLoadingStatus(percent, message);
        }
    }

    public class MapEncodeWorker : BackgroundWorker
    {
        AssetsManager am;
        int doneProcess, maxProcess;
        GameVersion version;
        ConfigManager configManager;
        public MapEncodeWorker(GameVersion version) : base()
        {
            am = AssetsManager.GetInstance();
            configManager = ConfigManager.GetInstance();
            this.version = version;
            DoWork += DoWorkFunc;
            RunWorkerCompleted += RunWorkerCompletedFunc;
        }
        private void DoWorkFunc(object sender, DoWorkEventArgs e)
        {
            FetchAssetsFromGameAsync();
        }
        private void RunWorkerCompletedFunc(object sender, RunWorkerCompletedEventArgs e)
        {
            //FormManager.GetInstance().EndLoading();
        }
        private async void FetchAssetsFromGameAsync()
        {
            try
            {
                doneProcess = 0;
                FormManager formManager = FormManager.GetInstance();
                //formManager.GetBottomMenu().SetStatuts("Fetch assets...");

                DirectoryInfo di = new DirectoryInfo(((true) ? "\\Content\\Win\\Packages" : "\\Content\\Packages\\1080p"));
                FileInfo[] packages = di.GetFiles("*.pkg");
                maxProcess = packages.Length;
                List<Task> tasks = new List<Task>();
                foreach (FileInfo fi in packages)
                {
                    string packageName = System.IO.Path.GetFileNameWithoutExtension(fi.Name);
                    tasks.Add(RunProcessAsync(version, packageName).ContinueWith(taskid => { UpdateDialogMessage(0, packageName); }));

                    Task task = Task.WhenAll(tasks);
                    await task.ContinueWith(allTask =>
                    {
                        formManager.EndLoading();
                    });
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.ToString()); }

        }
        private void UpdateDialogMessage(int percent, string packageName)
        {
            doneProcess += 1;
            FormManager formManager = FormManager.GetInstance();
            formManager.ChangeLoadingStatus(percent, packageName);
        }


        private Task<int> RunProcessAsync(GameVersion hadesVersion, string packageName)
        {
            string hadesPath = configManager.GetConfigurations().hadesPath;
            string resourcesPath = configManager.GetConfigurations().resourcesPath + "\\" + hadesVersion.ToString();
            if (!Directory.Exists(resourcesPath + @"\" + packageName))
            {
                Directory.CreateDirectory(resourcesPath + @"\" + packageName);
            }
            else
            {
                Directory.Delete(resourcesPath + @"\" + packageName, true);
                Directory.CreateDirectory(resourcesPath + @"\" + packageName);
            }
            string pythonScriptPath = (hadesVersion == GameVersion.Hades) ? "\\Python\\assets_extract_h1.py\"" : "\\Python\\assets_extract_h2.py\"";
            if (!File.Exists(configManager.GetConfigurations().pythonPath + @"\python.exe"))
            {
                throw (new Exception());
            }
            var tcs = new TaskCompletionSource<int>();
            var process = new Process
            {
                StartInfo = {
                    FileName = configManager.GetConfigurations().pythonPath+@"\python.exe",
                    Arguments = string.Format("{0} {1} {2} {3}", "\"" + System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetEntryAssembly().Location) + pythonScriptPath, "\""+packageName+"\"", "\""+hadesPath+"\"", "\""+resourcesPath+"\""),
                    UseShellExecute = false,
                    RedirectStandardOutput = true
                },
                EnableRaisingEvents = true
            };
            process.Exited += (sender, args) =>
            {
                process.WaitForExit();
                tcs.SetResult(process.ExitCode);
                process.Dispose();
            };

            process.Start();

            return tcs.Task;
        }
    }
}
