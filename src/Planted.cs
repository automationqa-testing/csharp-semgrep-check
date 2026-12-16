// Planted problems for the TDL-144 semgrep check. Do not use this code anywhere.
using System;
using System.Data.SqlClient;
using System.Diagnostics;
using System.DirectoryServices;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Xml;
using Microsoft.AspNetCore.Mvc;

namespace CsharpSemgrepCheck
{
    public class Planted : Controller
    {
        // wb-cs-sqli-string-concat
        public void Sql(SqlConnection db, string name)
        {
            var cmd = new SqlCommand("SELECT * FROM users WHERE name = '" + name + "'", db);
            cmd.ExecuteReader();
        }

        // wb-cs-command-injection
        public void Run(ProcessStartInfo info, string host)
        {
            info.Arguments = "-c " + host;
        }

        // wb-cs-unsafe-path-combine
        public string Read(string root, string name)
        {
            return System.IO.File.ReadAllText(Path.Combine(root, name));
        }

        // wb-cs-weak-hash
        public byte[] Hash(byte[] data)
        {
            return MD5.Create().ComputeHash(data);
        }

        // wb-cs-weak-cipher
        public object Cipher()
        {
            return DES.Create();
        }

        // wb-cs-insecure-random
        public int Code()
        {
            return new Random().Next(100000);
        }

        // wb-cs-unsafe-deserialization
        public object Load(Stream input)
        {
            return new BinaryFormatter().Deserialize(input);
        }

        // wb-cs-xxe
        public void Xml(XmlReaderSettings settings)
        {
            settings.DtdProcessing = DtdProcessing.Parse;
        }

        // wb-cs-hardcoded-secret
        public string Login()
        {
            string password = "fake-demo-value";
            return password;
        }

        // wb-cs-tls-validation-disabled
        public void NoTlsCheck()
        {
            ServicePointManager.ServerCertificateValidationCallback = (s, c, ch, e) => true;
        }

        // wb-cs-weak-tls-protocol
        public void OldTls()
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls11;
        }

        // wb-cs-ldap-injection
        public void Ldap(DirectorySearcher searcher, string user)
        {
            searcher.Filter = "(uid=" + user + ")";
        }

        // wb-cs-open-redirect
        public IActionResult Go(string url)
        {
            return Redirect(url);
        }

        // wb-cs-xpath-injection
        public XmlNodeList Find(XmlDocument doc, string id)
        {
            return doc.SelectNodes("//user[@id='" + id + "']");
        }

        // wb-cs-regex-no-timeout
        public bool Match(string input, string pattern)
        {
            return Regex.IsMatch(input, pattern);
        }
    }
}
