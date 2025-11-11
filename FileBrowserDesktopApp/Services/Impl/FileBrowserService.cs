using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using FileBrowserDesktopApp.Model;
using FileBrowserDesktopApp.Model.UIModel;
using Microsoft.Extensions.DependencyInjection;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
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
        private const string _raw = "/api/raw";
        private string _token = string.Empty;
        private DateTime _tokenExpiration;
        private readonly IServiceProvider _serviceProvider;


        public FileBrowserService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task<List<MenuNode>> GetMenuNodes(Settings settings, string path)
        {
            if (path != null && path.Contains(" "))
                path = path.Replace(" ", "%20");

            var resources = await GetResources(settings, path);
            var list = new List<MenuNode>();
            if (resources == null)
            {
                return list;
            }

            foreach (var item in resources.Items.Where(x => x.IsDir == true))
            {
                var res = await GetResources(settings, "/" + item.Path + "/");
                var node = new MenuNode(item.Name, new Bitmap(AssetLoader.Open(new Uri("avares://FileBrowserDesktopApp/Assets/Icons/folder.png"))));
                node.Path = item.Path;
                if (res?.NumDirs > 0)
                    node.AddDummy();
                list.Add(node);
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
                if (path != null && path.Contains(" "))
                    path = path.Replace(" ", "%20");

                if (path != null && !path.StartsWith("/"))
                    path = "/" + path;



                var reqpath = settings.ServerUrl + _resources + path;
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

        public async Task<bool> CreateFolder(string path, string folderName)
        {
            var security = _serviceProvider.GetRequiredService<ISecurityService>();

            if (security == null)
                return false;

            var settings = security.CurrentSetings;

            if (settings == null)
            {
                return false;
            }

            if (!IsAutenticated())
            {
                await Login(settings);
            }

            if (!path.EndsWith("/"))
            {
                path += "/";
            }
            using (var http = new HttpClient())
            {

                var request = new HttpRequestMessage(HttpMethod.Post, settings.ServerUrl + _resources + path + folderName + "/");
                request.Headers.Add("User-Agent", _userAgent);
                request.Headers.Add("X-Auth", _token);

                foreach (var item in settings.AdditionalHeaders)
                {
                    request.Headers.Add(item.Key, item.Value);
                }
                var response = await http.SendAsync(request);
                if (!response.IsSuccessStatusCode)
                {

                    throw new Exception($"Error creating folder: {(int)response.StatusCode} {response.RequestMessage}");
                }
                else
                {
                    return true;

                }

            }
        }

        #region Download
        public async Task<bool> DownloadFile(DownloadModel downloadModel, PopupNotyfication popup)
        {
            var security = _serviceProvider.GetRequiredService<ISecurityService>();

            if (security == null)
                return false;

            var settings = security.CurrentSetings;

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
                foreach (var item in settings.AdditionalHeaders)
                {
                    request.Headers.Add(item.Key, item.Value);
                }
                using var response = await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);
                if (!response.IsSuccessStatusCode)
                {

                    var body = await response.Content.ReadAsStringAsync();

                    return false;
                }
                // to do dopisanie możłiwość zmiany rozmiaru bytów porzy zpaisie na razie na sztywno 80 kb na pętle
                using var contentStream = await response.Content.ReadAsStreamAsync();
                using var fileStream = downloadModel.StorageFile.OpenWriteAsync().Result;
                const int BufferSize = 81920;
                byte[] buffer = new byte[BufferSize];
                int bytesRead;
                int totalBytesRead = 0;
                int i = 0;

                while ((bytesRead = await contentStream.ReadAsync(buffer, 0, BufferSize)) > 0)
                {
                    popup.cancelationToken.ThrowIfCancellationRequested();
                    await fileStream.WriteAsync(buffer, 0, bytesRead);
                    totalBytesRead += bytesRead;
                    double progres = (double)totalBytesRead / downloadModel.Item.Size * 100;
                    await popup.UpdateProgrsBar(progres);

                    i++;
                }
                await popup.UpdateProgrsBar(100.0f);


            }
            return true;
        }

        public async Task<bool> IsFolderExist(string path)
        {
            if (path != null && path.Contains(" "))
                path = path.Replace(" ", "%20");
            var isExist = await GetResources(_serviceProvider.GetRequiredService<ISecurityService>().CurrentSetings!, path);
            if (isExist == null)
                return false;

            if (!isExist.IsDir)
                return false;

            return true;
        }

        #endregion

        #region Upload
        public async Task<bool> OnUploadFileTask(string path, string destinationPath, PopupNotyfication popup)
        {

            int chunkSize = 5 * 1024 * 1024;
            var name = System.IO.Path.GetFileName(path);
            var security = _serviceProvider.GetRequiredService<ISecurityService>();
            if (security == null)
                return false;

            var settings = security.CurrentSetings;

            if (settings == null)
            {
                return false;
            }

            if (!IsAutenticated())
            {
                await Login(settings);
            }
            StreamContent? streamContent = null;

            var fileStream = System.IO.File.OpenRead(path);
            streamContent = new StreamContent(fileStream);

            if (streamContent == null)
                return false;



            var baseUrl = settings.ServerUrl;
            var fileName = destinationPath + "/" + name;

            using (var http = new HttpClient())
            {
                // note : FileBrowser API tus trzeba urzyć request jest do tworzneia plików .
                http.DefaultRequestHeaders.Add("Tus-Resumable", "1.0.0");
                http.DefaultRequestHeaders.Add("X-Auth", _token);
                foreach (var item in settings.AdditionalHeaders)
                {
                    http.DefaultRequestHeaders.Add(item.Key, item.Value);
                }
                var fileInfo = new FileInfo(path);
                var fileSize = fileInfo.Length;
                var meta = Convert.ToBase64String(Encoding.UTF8.GetBytes(fileName));

                var createReq = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl.TrimEnd('/')}/api/tus{fileName}");
                createReq.Headers.Add("Tus-Resumable", "1.0.0");
                createReq.Headers.Add("Upload-Length", fileSize.ToString());
                createReq.Headers.Add("Upload-Metadata", $"filename {meta}");
                createReq.Headers.Add("X-Auth", _token);

                var createResp = await http.SendAsync(createReq);
                if (!createResp.IsSuccessStatusCode)
                {

                    throw new Exception($"Create failed: {(int)createResp.StatusCode} {createResp.ReasonPhrase} ");

                }


                var location = createResp.Headers.Location?.ToString();
                if (string.IsNullOrEmpty(location))
                {

                    if (createResp.Headers.TryGetValues("Location", out var locs))
                        location = locs.FirstOrDefault();
                }
                if (!string.IsNullOrEmpty(location) && !location.StartsWith("http"))
                {
                    location = $"{baseUrl.TrimEnd('/')}{location}";
                }

                long offset = 0;
                var headReq = new HttpRequestMessage(HttpMethod.Head, location);
                headReq.Headers.Add("Tus-Resumable", "1.0.0");
                headReq.Headers.Add("X-Auth", _token);
                var headResp = await http.SendAsync(headReq);
                if (headResp.IsSuccessStatusCode && headResp.Headers.Contains("Upload-Offset"))
                {
                    var val = headResp.Headers.GetValues("Upload-Offset").FirstOrDefault();
                    if (long.TryParse(val, out var parsed)) offset = parsed;
                }

                using var fs = System.IO.File.OpenRead(path);
                fs.Seek(offset, SeekOrigin.Begin);

                var buffer = new byte[chunkSize];
                while (offset < fileSize)
                {
                    popup.cancelationToken.ThrowIfCancellationRequested();
                    var toRead = (int)Math.Min(chunkSize, fileSize - offset);
                    var read = await fs.ReadAsync(buffer, 0, toRead);
                    if (read == 0) break;

                    var patchReq = new HttpRequestMessage(new HttpMethod("PATCH"), location)
                    {
                        Content = new ByteArrayContent(buffer, 0, read)
                    };
                    patchReq.Content.Headers.ContentType = new MediaTypeHeaderValue("application/offset+octet-stream");
                    patchReq.Headers.Add("Tus-Resumable", "1.0.0");
                    patchReq.Headers.Add("Upload-Offset", offset.ToString());
                    patchReq.Headers.Add("X-Auth", _token);

                    var patchResp = await http.SendAsync(patchReq);
                    if (!patchResp.IsSuccessStatusCode)
                    {

                        var error = await patchResp.Content.ReadAsStringAsync();
                        throw new Exception($"PATCH failed at offset {offset}: {(int)patchResp.StatusCode} {patchResp.ReasonPhrase} {error}");
                    }


                    if (patchResp.Headers.Contains("Upload-Offset"))
                    {
                        var newOffStr = patchResp.Headers.GetValues("Upload-Offset").FirstOrDefault();
                        if (long.TryParse(newOffStr, out var newOff)) offset = newOff;
                        else offset += read;
                    }
                    else
                    {
                        offset += read;
                    }

                    double progres = (double)offset / fileSize * 100;
                    await popup.UpdateProgrsBar(progres);
                }
                await popup.UpdateProgrsBar(100.0f);



            }
            return true;
        }


        public async Task<bool> OnUploadFileTask(string path, string destinationPath)
        {

            int chunkSize = 5 * 1024 * 1024;
            var name = System.IO.Path.GetFileName(path);
            var security = _serviceProvider.GetRequiredService<ISecurityService>();
            if (security == null)
                return false;

            var settings = security.CurrentSetings;

            if (settings == null)
            {
                return false;
            }

            if (!IsAutenticated())
            {
                await Login(settings);
            }
            StreamContent? streamContent = null;

            var fileStream = System.IO.File.OpenRead(path);
            streamContent = new StreamContent(fileStream);

            if (streamContent == null)
                return false;





            var baseUrl = settings.ServerUrl;
            var fileName = destinationPath + "/" + name;

            using (var http = new HttpClient())
            {
                // note : FileBrowser API tus trzeba urzyć request jest do tworzneia plików .
                http.DefaultRequestHeaders.Add("Tus-Resumable", "1.0.0");
                http.DefaultRequestHeaders.Add("X-Auth", _token);
                foreach (var item in settings.AdditionalHeaders)
                {
                    http.DefaultRequestHeaders.Add(item.Key, item.Value);
                }
                var fileInfo = new FileInfo(path);
                var fileSize = fileInfo.Length;
                var meta = Convert.ToBase64String(Encoding.UTF8.GetBytes(fileName));

                var createReq = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl.TrimEnd('/')}/api/tus{fileName}");
                createReq.Headers.Add("Tus-Resumable", "1.0.0");
                createReq.Headers.Add("Upload-Length", fileSize.ToString());
                createReq.Headers.Add("Upload-Metadata", $"filename {meta}");
                createReq.Headers.Add("X-Auth", _token);

                var createResp = await http.SendAsync(createReq);
                if (!createResp.IsSuccessStatusCode)
                {

                    var error = await createResp.Content.ReadAsStringAsync();

                    throw new Exception($"Create failed: {(int)createResp.StatusCode} {createResp.ReasonPhrase} {error}");

                }


                var location = createResp.Headers.Location?.ToString();
                if (string.IsNullOrEmpty(location))
                {

                    if (createResp.Headers.TryGetValues("Location", out var locs))
                        location = locs.FirstOrDefault();
                }
                if (!string.IsNullOrEmpty(location) && !location.StartsWith("http"))
                {
                    location = $"{baseUrl.TrimEnd('/')}{location}";
                }

                long offset = 0;
                var headReq = new HttpRequestMessage(HttpMethod.Head, location);
                headReq.Headers.Add("Tus-Resumable", "1.0.0");
                headReq.Headers.Add("X-Auth", _token);
                var headResp = await http.SendAsync(headReq);
                if (headResp.IsSuccessStatusCode && headResp.Headers.Contains("Upload-Offset"))
                {
                    var val = headResp.Headers.GetValues("Upload-Offset").FirstOrDefault();
                    if (long.TryParse(val, out var parsed)) offset = parsed;
                }

                using var fs = System.IO.File.OpenRead(path);
                fs.Seek(offset, SeekOrigin.Begin);

                var buffer = new byte[chunkSize];
                while (offset < fileSize)
                {
                    var toRead = (int)Math.Min(chunkSize, fileSize - offset);
                    var read = await fs.ReadAsync(buffer, 0, toRead);
                    if (read == 0) break;

                    var patchReq = new HttpRequestMessage(new HttpMethod("PATCH"), location)
                    {
                        Content = new ByteArrayContent(buffer, 0, read)
                    };
                    patchReq.Content.Headers.ContentType = new MediaTypeHeaderValue("application/offset+octet-stream");
                    patchReq.Headers.Add("Tus-Resumable", "1.0.0");
                    patchReq.Headers.Add("Upload-Offset", offset.ToString());
                    patchReq.Headers.Add("X-Auth", _token);

                    var patchResp = await http.SendAsync(patchReq);
                    if (!patchResp.IsSuccessStatusCode)
                    {

                        var error = await patchResp.Content.ReadAsStringAsync();
                        throw new Exception($"PATCH failed at offset {offset}: {(int)patchResp.StatusCode} {patchResp.ReasonPhrase} {error}");
                    }


                    if (patchResp.Headers.Contains("Upload-Offset"))
                    {
                        var newOffStr = patchResp.Headers.GetValues("Upload-Offset").FirstOrDefault();
                        if (long.TryParse(newOffStr, out var newOff)) offset = newOff;
                        else offset += read;
                    }
                    else
                    {
                        offset += read;
                    }
                    // to upodate progress bar or log

                    double progres = (double)offset / fileSize * 100;

                }




            }
            return true;
        }
        #endregion
        public async Task<bool> RenameFile(Item item, string destinationPath, bool overwrite = false)
        {
            var security = _serviceProvider.GetRequiredService<ISecurityService>();

            if (security == null)
                return false;


            var settings = security.CurrentSetings;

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
                var path = !item.Path.StartsWith("/") ? "/" + item.Path : item.Path;
                string encodedDst = Uri.EscapeDataString(destinationPath);
                var url = settings.ServerUrl + _resources + path + $"?action=rename&destination={destinationPath}&override={overwrite.ToString().ToLower()}";
                var request = new HttpRequestMessage(HttpMethod.Patch, url);
                request.Headers.Add("User-Agent", _userAgent);
                request.Headers.Add("X-Auth", _token);

                foreach (var items in settings.AdditionalHeaders)
                {
                    request.Headers.Add(items.Key, items.Value);
                }

                var resp = await http.SendAsync(request);
                if (resp.IsSuccessStatusCode)
                {
                    return true;
                }


                if (resp.StatusCode == HttpStatusCode.Conflict)
                {
                    throw new Exception("Name conflict");
                }
                else if (resp.StatusCode == HttpStatusCode.Forbidden)
                {
                    throw new Exception("You dont have presmision to rename this file");
                }
            }
            return true;
        }

        public async Task<bool> DeleteFile(Item item)
        {
            var security = _serviceProvider.GetRequiredService<ISecurityService>();



            if (security == null)
                return false;

            var settings = security.CurrentSetings;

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
                var path = item.Path.StartsWith("/") ? item.Path : "/" + item.Path;

                if (path != null && path.Contains(" "))
                    path = path.Replace(" ", "%20");


                var request = new HttpRequestMessage(HttpMethod.Delete, settings.ServerUrl + _resources + item.Path);
                request.Headers.Add("User-Agent", _userAgent);
                request.Headers.Add("X-Auth", _token);

                foreach (var items in settings.AdditionalHeaders)
                {
                    request.Headers.Add(items.Key, items.Value);
                }
                var response = await http.SendAsync(request);

                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
                else
                {
                    throw new Exception("Faild to delete item" + response.ReasonPhrase);
                }
            }

        }

        public async Task<bool> DeleteFile(string path)
        {
            var security = _serviceProvider.GetRequiredService<ISecurityService>();

            if (security == null)
                return false;

            if (path != null && path.Contains(" "))
                path = path.Replace(" ", "%20");


            var settings = security.CurrentSetings;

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
                var request = new HttpRequestMessage(HttpMethod.Delete, settings.ServerUrl + _resources + path);
                request.Headers.Add("User-Agent", _userAgent);
                request.Headers.Add("X-Auth", _token);

                foreach (var items in settings.AdditionalHeaders)
                {
                    request.Headers.Add(items.Key, items.Value);
                }
                var response = await http.SendAsync(request);

                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }


        }
    }
}
