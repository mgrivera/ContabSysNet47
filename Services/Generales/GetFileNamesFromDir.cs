using System;
using System.Collections.Generic;
using System.IO;

namespace ContabSysNet_Web.Services.Generales
{
    public static class GetFileNamesFromDir
    {
        // ===================================================================================================================
        // para obtener una lista de nombres de archivo en un directorio
        public static dynamic GetFiles(string folderPath, string searchPattern)
        {
            var fileNames_list = new List<FileInfo_model>();

            // ------------------------------------------------------------------------------
            // primero nos aseguramos de crear el directorio si no existe
            try
            {
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
            }
            catch (Exception ex)
            {
                return new { error = true, message = ex.Message };
            }

            try
            {
                string[] filePaths = Directory.GetFiles(folderPath, searchPattern);

                if (filePaths.Length > 0)
                {
                    Console.WriteLine("Found {0} .docx files:", filePaths.Length);
                    foreach (string filePath in filePaths)
                    {
                        // Extract file name without path
                        string fileName = Path.GetFileName(filePath);
                        fileNames_list.Add(new FileInfo_model() { FileName = fileName });
                    }
                }
            }
            catch (Exception ex)
            {
                return new { error = true, message = ex.Message };
            }

            return new { error = false, fileNames_list };
        }
    }

    public class FileInfo_model
    {
        public string FileName { get; set; } = string.Empty;
    }
}
