using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Platform.Storage;
using FileBrowserDesktopApp.Model;
using FileBrowserDesktopApp.Model.UIModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace FileBrowserDesktopApp.Services.Impl
{
    public class FileBrowserService : IFileBrowserService
    {
        private const string _userAgent = "FileBrowserDesktopApp";
        private const string _login = "/api/login";
        private const string _resources = "/api/resources";
        private string _token = string.Empty;
        private DateTime _tokenExpiration;

        private async Task<MenuNode> BuildMenuNode(Item item, Settings settings) { 
            var node  = new MenuNode(item.Name, new Bitmap(AssetLoader.Open(new Uri("avares://FileBrowserDesktopApp/Assets/Icons/folder.png"))));
            node.Path = item.Path;
            var items = await GetResources(settings, item.Path);
            var list  = new List<MenuNode>();
            if (items != null && items.Items.Any(x => x.IsDir == true)) {
                foreach (var folder in items.Items.Where(x=>x.IsDir == true))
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
            foreach (var item in resources.Items.Where(x=>x.IsDir==true))
            {
                list.Add( await BuildMenuNode(item, settings));
            }
            return list;
        }

        public async Task<ResourcesResponseModel?> GetResources(Settings settings, string? path = null)
        {
            if (settings == null)
            {
                return null;
            }
            if (!IsAutenticated()) {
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
                return JsonSerializer.Deserialize<ResourcesResponseModel>(jsonString,options);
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

        public async Task<bool> SaveFileDialog(Visual sender, Item item)
        {

            var topLevel = TopLevel.GetTopLevel(sender);
            if (topLevel == null)
                return false;


            var file = await topLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "save File",
                SuggestedFileName = $"{item.Name}"

            });

            if (file is not null)
            {
                Console.WriteLine($"File picked: {file.Path}");

                return true;

            }
            return false;
        }
    }
}
