namespace Prosoft.OnPremises.Esocial.Management.Domain.Domain.Builders
{
    using Prosoft.OnPremises.Esocial.Management.Domain.Contracts.Builders;
    using Prosoft.OnPremises.Esocial.Management.Domain.Domain.Contracts.Builders;
    using System;
    using System.Diagnostics;
    using System.IO;
    using System.Linq;
    using System.Xml.Linq;

    public class XmlBuilder : IXmlBuilder
    {

        private readonly string _dirPath;

        private readonly IArgumentBuilder _argumentBuilder;

        public XmlBuilder(IArgumentBuilder argumentBuilder)
        {
            _argumentBuilder = argumentBuilder;
            _dirPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Configuracao");
            if (!Directory.Exists(_dirPath))
            {
                Directory.CreateDirectory(_dirPath);
            }
        }

        public (string pid, string port) GetUserInfo(string machineName, string code)
        {
            var (_doc, _) = TryGetXDocument(code);
            var existingUser = _doc.Element("UserInfoCollection")
                                    .Elements("MachineInfo")
                                    .FirstOrDefault(entry => entry.Element("Key")?.Value == $"{machineName}{code}");
            if (existingUser != null)
            {
                return (existingUser.Element("ProcessID").Value, existingUser.Element("Port").Value);
            }

            return (string.Empty, string.Empty);
        }

        public void LogUserInfo(int port)
        {
            string machineName = Environment.MachineName;
            string code = _argumentBuilder.Arguments.OperadorCodigo;
            int processId = Process.GetCurrentProcess().Id;
            var (_doc, fileName) = TryGetXDocument(code);
            var existingUser = _doc.Element("UserInfoCollection")
                                   .Elements("MachineInfo")
                                   .FirstOrDefault(entry => entry.Element("Key")?.Value == $"{machineName}{code}");
            if (existingUser != null)
            {
                existingUser.Element("ProcessID").Value = processId.ToString();
                existingUser.Element("Port").Value = port.ToString();
            }
            else
            {
                XElement newUser = new XElement("MachineInfo",
                    new XElement("MachineName", machineName),
                    new XElement("Code", code),
                    new XElement("Port", port),
                    new XElement("Key", $"{machineName}{code}"),
                    new XElement("ProcessID", processId)
                );

                _doc.Element("UserInfoCollection").Add(newUser);
            }

            using (var stream = new FileStream(fileName, FileMode.Create, FileAccess.Write, FileShare.None, 4096, true))
            {
                _doc.Save(stream);
            }
        }

        private (XDocument, string) TryGetXDocument(string code)
        {
            var fileName = Path.Combine(_dirPath, $"Conf{code}.xml");
            if (File.Exists(fileName))
            {
                return (XDocument.Load(fileName), fileName);
            }

            return (new XDocument(new XElement("UserInfoCollection")), fileName);
        }
    }
}
