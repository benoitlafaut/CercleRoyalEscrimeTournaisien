using CercleRoyalEscrimeTournaisien.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using WebGrease.Configuration;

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
        
        public FtpFileDownload GetFile(Uri fileUrl)
        {
            if (fileUrl == null || !string.Equals(fileUrl.Scheme, Uri.UriSchemeFtp, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("L'URI doit utiliser le schéma ftp://", nameof(fileUrl));

            var request = (FtpWebRequest)WebRequest.Create(fileUrl);
            request.Method = WebRequestMethods.Ftp.DownloadFile;
            request.Credentials = new NetworkCredential(ftpUser, ftpPassword);
            request.UsePassive = true;
            request.UseBinary = true;
            request.KeepAlive = false;
            request.EnableSsl = false;
            request.Timeout = 15000;
            request.ReadWriteTimeout = 30000;

            var ms = new MemoryStream();

            using (var response = (FtpWebResponse)request.GetResponse())
            using (var ftpStream = response.GetResponseStream())
            {
                ftpStream.CopyTo(ms);
            }

            ms.Position = 0;

            string rawName = Path.GetFileName(fileUrl.AbsolutePath);
            string fileName = Uri.UnescapeDataString(rawName ?? string.Empty);
            if (string.IsNullOrWhiteSpace(fileName))
                fileName = "download.bin";

            return new FtpFileDownload(ms, fileName);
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
                Uri itemUri = new Uri(ftpServer + entry);
                listDesFichiersGenerauxPourTireurSelectionne.Add(new Fichier()
                {
                    GuidId = Guid.NewGuid(),
                    NomFichier = entry,
                    Url1Fichier = itemUri,
                    Url2Fichier = null,
                    Date = GetDateFile(itemUri)
                });
            }
            return listDesFichiersGenerauxPourTireurSelectionne;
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

                    string rawName = Path.GetFileName(itemUri.AbsolutePath);
                    string fileName = Uri.UnescapeDataString(rawName ?? string.Empty);
                    string ext = Path.GetExtension(fileName);
                    string nomFichierWithoutExtension = entry.Replace(ext, "");

                    if (ext != ".srt")
                    {
                        listDesFichiersGenerauxPourTireurSelectionne.Add(new Fichier()
                        {
                            GuidId = Guid.NewGuid(),
                            NomFichier = entry,
                            Url1Fichier = itemUri,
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
                        listDesFichiersGenerauxPourTireurSelectionne
                            .FirstOrDefault(x => x.NomFichierWithoutExtension == nomFichierWithoutExtension)
                            .Url2Fichier = itemUri;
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

    public class FtpFileDownload
    {
        public FtpFileDownload(MemoryStream stream, string fileName)
        {
            Stream = stream;
            FileName = fileName;
        }
        public MemoryStream Stream { get; }
        public string FileName { get; }        
    }

    