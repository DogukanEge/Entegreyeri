using Microsoft.AspNetCore.Hosting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Util.Loggers
{
    public class FileLogger
    {
        private readonly string logPath;
        private readonly string logFileName;

        public FileLogger(string fileName)
        {
            logFileName = fileName;
            logPath = System.IO.Directory.GetCurrentDirectory() + @"\pazaryerilogs\";
            if (!Directory.Exists(logPath))
            {
                Directory.CreateDirectory(logPath);
            }

            Console.WriteLine(logPath);
        }

        private void Log(string msg)
        {
            string[] msgs = new string[] { msg };
            try
            {
                File.AppendAllLines(logPath + '/' + logFileName + DateTime.Now.ToShortDateString() + ".txt", msgs);
            }
            catch (Exception) { }
        }

        public void Info(string msg)
        {
            Log("INFO: " + msg);
        }

        public void Error(string msg)
        {
            Log("ERROR: " + msg);
        }

        public void Fatal(string msg)
        {
            Log("FATAL: " + msg);
        }
    }
}

