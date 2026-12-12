using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace cw4_wpf_lb.Models
{
    public class FileRepo
    {
        private string _filePath="Contacts.txt";
        public List<string> Contacts { get; set; }
        public FileRepo(string filePath="Contacts.txt")
        {
            _filePath = filePath;
            Contacts = File.ReadAllLines(_filePath).ToList();
        }
        public void SaveContacts()
        {
            File.WriteAllLines(_filePath, Contacts);
        }
    }
}
