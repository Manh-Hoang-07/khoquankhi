using System;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using RestSharp;
using RestSharp.Authenticators;
using STM_AnNinh;

public class FileUploader2
{
    public FileUploader2()
    {
        ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, sslPolicyErrors) => true;
    }

    public bool UploadFile(string localFilePath)
    {
        try
        {
            //if (File.Exists(localFilePath))
            {
                using (FileStream fs = new FileStream(localFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    var client = new RestClient($"https://{Configuration.ipSyncImageServer}:{Configuration.portSyncImage}")
                    {
                        Timeout = 20000,
                    };
                    var request = new RestRequest("/upload", Method.POST);
                    request.AddHeader("x-api-key", Configuration.tokenSyncImage);
                    request.AddHeader("Content-Type", "multipart/form-data");
                    request.AlwaysMultipartFormData = true;
                    //request.AddFile("file", localFilePath);
                    // ✅ Upload file từ Stream (hỗ trợ file bị khóa)
                    byte[] fileData;
                    using (var ms = new MemoryStream())
                    {
                        fs.CopyTo(ms);
                        fileData = ms.ToArray();
                    }
                    request.AddFile("file", fileData, Path.GetFileName(localFilePath));

                    request.AddParameter("path", localFilePath);
                    var response = client.Execute(request);
                    //Console.WriteLine(response.StatusCode + " " + response.Content);
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        return true;
                    }
                }
                
            }
            
            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Loi exception: {ex}");
            return false;
        }
    }
    public bool UploadFileToFaceServer(string localFilePath, string remotePath)
    {
        try
        {
            //if (File.Exists(localFilePath))
            {
                using (FileStream fs = new FileStream(localFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    //Console.WriteLine("Start copy: " + remotePath);
                    var client = new RestClient($"https://{Configuration.IPMayChu}:{Configuration.portSyncImage}")
                    {
                        Timeout = 20000,
                    };
                    var request = new RestRequest("/upload", Method.POST);
                    request.AddHeader("x-api-key", Configuration.tokenSyncImage);
                    request.AddHeader("Content-Type", "multipart/form-data");
                    request.AlwaysMultipartFormData = true;
                    //request.AddFile("file", localFilePath);
                    // ✅ Upload file từ Stream (hỗ trợ file bị khóa)
                    byte[] fileData;
                    using (var ms = new MemoryStream())
                    {
                        fs.CopyTo(ms);
                        fileData = ms.ToArray();
                    }
                    request.AddFile("file", fileData, Path.GetFileName(localFilePath));

                    request.AddParameter("path", remotePath);
                    var response = client.Execute(request);
                    //Console.WriteLine(response.StatusCode + " " + response.Content);
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        return true;
                    }
                }

            }

            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Loi exception: {ex}");
            return false;
        }
    }
    public bool CheckAIServiceHttps()
    {
        try
        {
            var client = new RestClient($"https://{Configuration.ipSyncImageServer}:{Configuration.portSyncImage}");
            client.Timeout = 2000;

            var request = new RestRequest("/", Method.GET);

            var response = client.Execute(request);

            return response.IsSuccessful;
        }
        catch
        {
        }
        return false;
    }
}