using FluentFTP;
using STM_AnNinh;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

public class FTPService
{
    private AsyncFtpClient client;

    public FTPService(string ftpServer, string username, string password)
    {
        client = new AsyncFtpClient(ftpServer, username, password);
        //client.AutoConnect();
    }

    public async Task StartAsync()
    {
        try
        {
            await client.Connect();

            client.Config.ConnectTimeout = 30000; // 30 giây
            client.Config.DataConnectionConnectTimeout = 30000;
            client.Config.ReadTimeout = 30000;
            client.Config.SocketKeepAlive = true;
            client.Config.DataConnectionType = FtpDataConnectionType.AutoActive;
            StaticPool.SaveToLogFile("Kết nối FTP thành công!");
            Console.WriteLine("✅ Kết nối FTP thành công!");
        }
        catch (Exception ex)
        {
            StaticPool.SaveToLogFile($"Lỗi kết nối FTP: {ex.Message}");
        }
    }

    public async Task StopAsync()
    {
        try
        {
            await client.Disconnect();
            StaticPool.SaveToLogFile("Đã ngắt kết nối FTP!");
        }
        catch (Exception ex)
        {
            StaticPool.SaveToLogFile($"Lỗi ngắt kết nối FTP: {ex.Message}");
        }
    }

    public async Task UploadFilesAsync(List<string> filePaths)
    {
        try
        {
            if (!client.IsConnected)
            {
                await client.Disconnect();
                await client.Connect();
            }

            List<Task> uploadTasks = new List<Task>();

            foreach (var file in filePaths)
            {
                uploadTasks.Add(Task.Run(async () =>
                {
                    try
                    {
                        string relativePath = file.Replace(Configuration.imageFolder, "").TrimStart('\\').Replace(@"\", "/");
                        string ftpFullPath = "/" + relativePath;
                        string ftpDirectory = ftpFullPath.Substring(0, ftpFullPath.LastIndexOf('/'));
                        Console.WriteLine(ftpFullPath);
                        Console.WriteLine(file);

                        using (FileStream fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                        {
                            byte[] fileData;
                            using (var ms = new MemoryStream())
                            {
                                fs.CopyTo(ms);
                                fileData = ms.ToArray();
                            }
                            await client.UploadBytes(fileData, ftpFullPath, FtpRemoteExists.Skip, true);
                            Console.WriteLine("Upload thanh cong: " + ftpFullPath);
                        }    
                            
                        
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"❌ Lỗi upload {file}: {ex}");
                    }
                }));
            }

            await Task.WhenAll(uploadTasks);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Lỗi UploadFilesAsync: {ex}");
        }
    }
    /// <summary>
    /// Đọc file vào MemoryStream, retry tối đa 5 lần nếu file bị khóa
    /// </summary>
    private async Task<byte[]> ReadFileToMemoryAsync(string filePath)
    {
        int retryCount = 5;
        while (retryCount > 0)
        {
            try
            {
                using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (MemoryStream ms = new MemoryStream())
                {
                    await fs.CopyToAsync(ms);
                    return ms.ToArray();
                }
            }
            catch (IOException)
            {
                Console.WriteLine($"⚠ File {filePath} đang bị sử dụng. Chờ 2 giây rồi thử lại...");
                await Task.Delay(2000);
                retryCount--;
            }
        }

        Console.WriteLine($"❌ File {filePath} vẫn bị khóa sau 5 lần thử.");
        return null;
    }
}
