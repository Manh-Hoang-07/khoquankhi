using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core.Common;

namespace STM_Shared.Import
{
    /// <summary>Tải file Excel mẫu (nằm trong SampleFile cạnh file exe) ra chỗ người dùng chọn.</summary>
    public static class TemplateDownload
    {
        public static void Save(IWin32Window owner, string fileName, bool english)
        {
            string title = english ? "Template" : "File mẫu";
            string source = Path.Combine(Application.StartupPath, "SampleFile", fileName);
            if (!File.Exists(source))
            {
                MessageBox.Show(owner, (english ? "Template file not found:\n" : "Không tìm thấy file mẫu:\n") + source,
                                title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "Excel (*.xlsx)|*.xlsx";
                dialog.FileName = fileName;
                if (dialog.ShowDialog(owner) != DialogResult.OK) return;

                try
                {
                    if (!string.Equals(Path.GetFullPath(dialog.FileName), Path.GetFullPath(source), StringComparison.OrdinalIgnoreCase))
                        File.Copy(source, dialog.FileName, true);
                    Process.Start("explorer.exe", "/select,\"" + dialog.FileName + "\"");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(owner, (english ? "Could not save the template:\n" : "Không lưu được file mẫu:\n") + UserError.Text(ex),
                                    title, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
