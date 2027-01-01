using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace CercleRoyalEscrimeTournaisien.Mappers
{
    [Serializable]
    public class NosCoursDBMapper
    {
        private string ftpServer = "ftp://cercleroyalescrimetournaisien.be/Pour tous/";
        private string ftpServerPourLeTireur = "ftp://cercleroyalescrimetournaisien.be/";
        private string ftpUser = "comptetireur";
        private string ftpPassword = "be#LA#1975";
        
        public List<Fichier> GetListDesFichiersPourTireurSelectionne(TableListeTireursData tireurSelectionne)
        {
            List<Fichier> listDesFichiersPourTireurSelectionne = new List<Fichier>() { };
            listDesFichiersPourTireurSelectionne.AddRange(GetListDesFichiersGeneraux(tireurSelectionne));
            listDesFichiersPourTireurSelectionne.AddRange(GetListDesFichiersPersonnels(tireurSelectionne));

            System.Web.HttpContext.Current.Session.Add("GetListDesFichiersPourTireurSelectionne", listDesFichiersPourTireurSelectionne);
            return listDesFichiersPourTireurSelectionne.OrderByDescending(x => x.Date).ToList();
        }
        public void GetFile(Uri fileUrl, Stream targetStream)
        {
            if (fileUrl == null) throw new ArgumentNullException(nameof(fileUrl));
            if (targetStream == null) throw new ArgumentNullException(nameof(targetStream));

            var request = (FtpWebRequest)WebRequest.Create(fileUrl);
            request.Method = WebRequestMethods.Ftp.DownloadFile;
            request.Credentials = new NetworkCredential(ftpUser, ftpPassword);
            request.UsePassive = true;
            request.KeepAlive = false;
            request.Timeout = 120000;
            request.ReadWriteTimeout = 600000;

            try
            {
                using (var response = (FtpWebResponse)request.GetResponse())
                using (var ftpStream = response.GetResponseStream())
                {
                    const int bufferSize = 2062144; // 256 Ko (à comparer avec 81920 et 1048576)
                    var buffer = new byte[bufferSize];
                    int bytesRead;

                    while ((bytesRead = ftpStream.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        targetStream.Write(buffer, 0, bytesRead);
                    }
                    targetStream.Flush();
                }
            }
            catch (WebException ex)
            {
                var ftpResp = ex.Response as FtpWebResponse;
                // Logguer ex.Status, ftpResp?.StatusCode, ftpResp?.StatusDescription, ex.InnerException?.Message, fileUrl
                throw;
            }
        }
     

        private List<Fichier> GetListDesFichiersGeneraux(TableListeTireursData tireurSelectionne)
        {
            List<Fichier> listDesFichiersGenerauxPourTireurSelectionne = new List<Fichier>() { };

            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpServer);
            request.Method = WebRequestMethods.Ftp.ListDirectory;
            request.Credentials = new NetworkCredential(ftpUser, ftpPassword);
            request.UsePassive = true;
            request.UseBinary = true;
            request.KeepAlive = false;

            var response = (FtpWebResponse)request.GetResponse();
            var reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8);
            string directoryListing = reader.ReadToEnd();

            string[] listFiles = directoryListing.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string entry in listFiles)
            {
                Task.Run(() =>
                {
                    CopyToServerInternal(ftpServer, entry);
                });

                Uri itemUri = new Uri(ftpServer + entry);
                var mapped = System.Web.Hosting.HostingEnvironment.MapPath("~/App_Data/ftp-cache/" + ftpServer.Replace("ftp://cercleroyalescrimetournaisien.be", ""));

                listDesFichiersGenerauxPourTireurSelectionne.Add(new Fichier()
                {
                    GuidId = Guid.NewGuid(),
                    NomFichier = entry,
                    Url1Fichier = new Uri(mapped + entry),
                    Url2Fichier = null,
                    Date = GetDateFile(itemUri)
                });
            }
            return listDesFichiersGenerauxPourTireurSelectionne;
        }

        private void CopyToServerInternal(string ftpBaseUrl, string entry)
        {
            if (string.IsNullOrWhiteSpace(entry)) return;

            // Garde uniquement le nom de fichier (sans sous-dossier ni ../)
            var safeFileName = Path.GetFileName(entry.Trim());
            if (string.IsNullOrWhiteSpace(safeFileName)) return;

            var baseUri = new Uri(ftpBaseUrl.EndsWith("/") ? ftpBaseUrl : ftpBaseUrl + "/");
            var fileUri = new Uri(baseUri, entry.Trim());

            var cacheDir = GetCacheDirectory(ftpBaseUrl.Replace("ftp://cercleroyalescrimetournaisien.be",""));
            var finalPath = Path.Combine(cacheDir, entry);
            var tempPath = finalPath + ".tmp";

            // Déjà présent et non vide : on ne retélécharge pas
            if (File.Exists(finalPath) && new FileInfo(finalPath).Length > 0)
            {
                return;
            }

            try
            {
                using (var fileStream = new FileStream(
                    tempPath,
                    FileMode.Create,
                    FileAccess.Write,
                    FileShare.None,
                    bufferSize: 262144,
                    useAsync: false))
                {
                    GetFile(fileUri, fileStream);
                }

                if (File.Exists(finalPath))
                {
                    File.Delete(finalPath);
                }
                File.Move(tempPath, finalPath);
            }
            catch
            {
                if (File.Exists(tempPath))
                {
                    try { File.Delete(tempPath); } catch { }
                }
                throw;
            }
        }
        private string GetCacheDirectory(string ftpBaseUrl)
        {
            var mapped = System.Web.Hosting.HostingEnvironment.MapPath("~/App_Data/ftp-cache/" + ftpBaseUrl);
            if (string.IsNullOrWhiteSpace(mapped))
            {
                mapped = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data", "ftp-cache");
            }

            Directory.CreateDirectory(mapped);
            return mapped;
        }
        private List<Fichier> GetListDesFichiersPersonnels(TableListeTireursData tireurSelectionne)
        {
            string ftpServerTireur = ftpServerPourLeTireur + tireurSelectionne.Prenom + " " + tireurSelectionne.Nom + "/";
            List<Fichier> listDesFichiersGenerauxPourTireurSelectionne = new List<Fichier>() { };

            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpServerTireur);
            request.Method = WebRequestMethods.Ftp.ListDirectory;
            request.Credentials = new NetworkCredential(ftpUser, ftpPassword);
            request.UsePassive = true;
            request.UseBinary = true;
            request.KeepAlive = false;

            try
            {
                var response = (FtpWebResponse)request.GetResponse();
                var reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8);
                string directoryListing = reader.ReadToEnd();

                string[] listFiles = directoryListing.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

                foreach (string entry in listFiles)
                {
                    Uri itemUri = new Uri(ftpServerTireur + entry);

                    Task.Run(() =>
                    {
                            CopyToServerInternal(ftpServerTireur, entry);
                    });

                    string rawName = Path.GetFileName(itemUri.AbsolutePath);
                    string fileName = Uri.UnescapeDataString(rawName ?? string.Empty);
                    string ext = Path.GetExtension(fileName);
                    string nomFichierWithoutExtension = entry.Replace(ext, "");

                    if (ext != ".srt")
                    {
                        var mapped = System.Web.Hosting.HostingEnvironment.MapPath("~/App_Data/ftp-cache/" + ftpServerTireur.Replace("ftp://cercleroyalescrimetournaisien.be", ""));

                        listDesFichiersGenerauxPourTireurSelectionne.Add(new Fichier()
                        {
                            GuidId = Guid.NewGuid(),
                            NomFichier = entry,
                            Url1Fichier = new Uri(mapped + entry),
                            Url2Fichier = null,
                            NomFichierWithoutExtension = nomFichierWithoutExtension,
                            Date = GetDateFile(itemUri)
                        });
                    }
                }

                foreach (string entry in listFiles)
                {
                    Uri itemUri = new Uri(ftpServerTireur + entry);

                    string rawName = Path.GetFileName(itemUri.AbsolutePath);
                    string fileName = Uri.UnescapeDataString(rawName ?? string.Empty);
                    string ext = Path.GetExtension(fileName);
                    string nomFichierWithoutExtension = entry.Replace(ext, "");

                    if (ext == ".srt")
                    {
                        var mapped = System.Web.Hosting.HostingEnvironment.MapPath("~/App_Data/ftp-cache/" + ftpServerTireur.Replace("ftp://cercleroyalescrimetournaisien.be", ""));

                        listDesFichiersGenerauxPourTireurSelectionne
                            .FirstOrDefault(x => x.NomFichierWithoutExtension == nomFichierWithoutExtension)
                            .Url2Fichier = new Uri(mapped + entry);
                    }
                }

                return listDesFichiersGenerauxPourTireurSelectionne;
            }
            catch
            {
                return new List<Fichier>() { };
            }
        }

        private DateTime GetDateFile(Uri itemUri)
        {
            var req = (FtpWebRequest)WebRequest.Create(itemUri);
            req.Method = WebRequestMethods.Ftp.GetDateTimestamp;
            req.Credentials = new NetworkCredential(ftpUser, ftpPassword);
            req.UsePassive = true;
            req.UseBinary = true;
            req.KeepAlive = false;
            req.Timeout = 15000;
            var resp = (FtpWebResponse)req.GetResponse();
            return resp.LastModified;
        }
    }
}