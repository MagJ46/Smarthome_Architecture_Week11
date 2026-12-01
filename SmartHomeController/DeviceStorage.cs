using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace SmartHomeController
{
    public class DeviceStorage
    {
        private string filePath;


        public string FilePath
        {
            get { return filePath; }
            set { filePath = value; }
        }


        //Constructor
        public DeviceStorage(string csv_filePath)
        {
            this.FilePath = csv_filePath;
        }


        //Check if file exists
        public bool FileExists()
        {
            return File.Exists(FilePath);
        }

    }
}
