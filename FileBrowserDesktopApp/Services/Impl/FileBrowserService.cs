using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Platform.Storage;
using FileBrowserDesktopApp.Model;
using FileBrowserDesktopApp.Model.UIModel;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace FileBrowserDesktopApp.Services.Impl
{
    public class FileBrowserService : IFileBrowserService
    {
        private const string _userAgent = "FileBrowserDesktopApp";
        private const string _login = "/api/login";
        private const string _resources = "/api/resources";
        private const string _raw = "/api/raw";
        private string _token = string.Empty;
        private DateTime _tokenExpiration;
        private readonly IServiceProvider _serviceProvider;
        private object _lock = new object();
        private Queue<DownloadModel> StorageFiles = new Queue<DownloadModel>();
        private int _currentDownland = 0;
        private int _queCountDownland = 0;
        private Task _dowlandTask;

        public FileBrowserService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }
        private async Task<MenuNode> BuildMenuNode(Item item, Settings settings)
        {
            var node = new MenuNode(item.Name, new Bitmap(AssetLoader.Open(new Uri("avares://FileBrowserDesktopApp/Assets/Icons/folder.png"))));
            node.Path = item.Path;
            var items = await GetResources(settings, item.Path);
            var list = new List<MenuNode>();
            if (items != null && items.Items.Any(x => x.IsDir == true))
            {
                foreach (var folder in items.Items.Where(x => x.IsDir == true))
                {
                    var subNode = await BuildMenuNode(folder, settings);
                    list.Add(subNode);
                }
            }
            node.SubNodes = new ObservableCollection<MenuNode>(list);
            return node;
        }
        public async Task<List<MenuNode>> GetMenuNodes(Settings settings)
        {
            var resources = await GetResources(settings);
            if (resources == null)
            {
                return new List<MenuNode>();
            }
            var list = new List<MenuNode>();
            foreach (var item in resources.Items.Where(x => x.IsDir == true))
            {
                list.Add(await BuildMenuNode(item, settings));
            }
            return list;
        }

        public async Task<ResourcesResponseModel?> GetResources(Settings settings, string? path = null)
        {
            if (settings == null)
            {
                return null;
            }
            if (!IsAutenticated())
            {
                await Login(settings);
            }
            using (var http = new HttpClient())
            {
                var request = new HttpRequestMessage(HttpMethod.Get, settings.ServerUrl + _resources + path);
                request.Headers.Add("User-Agent", _userAgent);
                request.Headers.Add("X-Auth", _token);

                foreach (var item in settings.AdditionalHeaders)
                {
                    request.Headers.Add(item.Key, item.Value);
                }
                var response = await http.SendAsync(request);
                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }

                var jsonString = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                };
                return JsonSerializer.Deserialize<ResourcesResponseModel>(jsonString, options);
            }
        }

        public bool IsAutenticated()
        {
            return !string.IsNullOrEmpty(_token) && _tokenExpiration > DateTime.UtcNow;
        }

        public async Task<bool> Login(Settings settings)
        {

            if (settings == null)
            {
                return false;
            }
            using (var http = new HttpClient())
            {
                var request = new HttpRequestMessage(HttpMethod.Post, settings.ServerUrl + _login);
                request.Headers.Add("User-Agent", _userAgent);
                foreach (var item in settings.AdditionalHeaders)
                {
                    request.Headers.Add(item.Key, item.Value);
                }

                var loginData = new
                {
                    username = settings.UserName,
                    password = settings.Password
                };
                var jsonString = JsonSerializer.Serialize(loginData);
                request.Content = new StringContent(jsonString, Encoding.UTF8, "application/json");
                var response = await http.SendAsync(request);
                if (!response.IsSuccessStatusCode)
                {
                    return false;
                }
                _token = await response.Content.ReadAsStringAsync();
                var handler = new JwtSecurityTokenHandler();
                var jwt = handler.ReadJwtToken(_token);
                _tokenExpiration = jwt.ValidTo;

                return true;
            }

        }

        private async Task<bool> DownloadFile(DownloadModel downloadModel,PopupNotyfication popup)
        {
            var security = _serviceProvider.GetRequiredService<ISecurityService>();
            //var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            if (security == null)
                return false;

            var settings =  security.CurrentSetings;

            if (settings == null)
            {
                return false;
            }

            if (!IsAutenticated())
            {
                await Login(settings);
            }

            using (var http = new HttpClient())
            {
                var request = new HttpRequestMessage(HttpMethod.Get, settings.ServerUrl + _raw + downloadModel.Item.Path);
                request.Headers.Add("User-Agent", _userAgent);
                request.Headers.Add("X-Auth", _token);
                using var response = await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);
                if (!response.IsSuccessStatusCode)
                {
                    
                    var body = await response.Content.ReadAsStringAsync();

                    return false;
                }
                // to do dopisanie możłiwość zmiany rozmiaru bytów porzy zpaisie na razie na sztywno 80 kb na pętle
                using var contentStream = await response.Content.ReadAsStreamAsync();
                using var fileStream =  downloadModel.StorageFile.OpenWriteAsync().Result;
                const int BufferSize = 81920;
                byte[] buffer = new byte[BufferSize];
                int bytesRead;
                int totalBytesRead = 0;
                int i =0;
             
                while ((bytesRead = await contentStream.ReadAsync(buffer, 0, BufferSize)) > 0)
                {
                    
                    await fileStream.WriteAsync(buffer, 0, bytesRead);
                    totalBytesRead += bytesRead;
                    double progres =  (double)totalBytesRead / downloadModel.Item.Size * 100;
                    await popup.UpdateProgrsBar(progres);
                    
                    i++;
                }
                await popup.UpdateProgrsBar(100.0f);


            }
            return true;
        }

        private async Task OnDownloadFile(PopupNotyfication popup)
        {
            int count = StorageFiles.Count;
            DownloadModel? file ;
            while (count > 0) {
                lock (_lock)
                {
                    file = StorageFiles.Dequeue();
                    
                }
                await DownloadFile(file,popup);
                lock (_lock)
                {
                    count = StorageFiles.Count;
                    _currentDownland++;
                    
                }
                await popup.UpdatePopUpMessage($"Download file {_currentDownland}/{_queCountDownland}");

            }

            await popup.UpdatePopUpMessage($"Total downloaded files {_currentDownland-1}!");
            await popup.ClosePopup();
        }
        public async Task<bool> SaveFileDialog(Visual sender, Item item)
        {
            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            var dialogManager = _serviceProvider.GetRequiredService<IDialogManager>();
            var topLevel = TopLevel.GetTopLevel(sender);
            if (topLevel == null)
                return false;

            var sugestedFileName = item.Name;
            if (item.IsDir == true)
            {
                sugestedFileName += ".zip";
            }

            var file = await topLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Save File",
                SuggestedFileName = $"{sugestedFileName}"

            });

            if (file is not null)
            {
                lock (_lock)
                {
                    
                    StorageFiles.Enqueue(new DownloadModel { StorageFile = file, Item = item }); 
     
                }
                var popUp  = dialogManager.GetPopupNotyfication(PopupReasonEnum.Download);
                if (!popUp.IsOpen) {
                    await popUp.ShowPopup();
                    _currentDownland = 1;  
                    _queCountDownland = 0;
                    _dowlandTask = Task.Run(() => OnDownloadFile(popUp));
                    
                }
                _queCountDownland++;
                await popUp.UpdatePopUpMessage($"Download file {_currentDownland}/{_queCountDownland}");  
                return true;
            }
            return false;
        }
    }
}
