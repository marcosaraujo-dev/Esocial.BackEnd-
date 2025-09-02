using Prosoft.OnPremises.Esocial.Management.Domain.Contracts.Builders;
using Prosoft.OnPremises.Esocial.Management.Domain.Contracts.Exceptions;
using Prosoft.OnPremises.Esocial.Management.Domain.Contracts.ViewModels;
using System;
using System.Text.RegularExpressions;
using System.Xml;

namespace Prosoft.OnPremises.Esocial.Management.Domain.Domain.Builders
{

    public class ArgumentBuilder : IArgumentBuilder
    {
        public ArgumentBuilder(Func<string[]> getArgs)
        {
            CreateArgumentGap(getArgs());
        }

        public string Args { get; set; }

        public Arguments Arguments { get; set; }

        private string Match(string pattern)
        {
            const int index = 1;

            var result = Regex.Match(Args, pattern, RegexOptions.None);
            if (result.Success)
                return result.Groups[index].Value.Trim();

            return string.Empty;
        }

        private void CreateArgumentGap(string[] args)
        {


            if (args == null || args.Length == 0)
            {
                throw new ArgumentGapException("Este programa somente poderá ser carregado pelo Gerenciador de Aplicativos Prosoft.");
            }

            Args = args[0];
            if (string.IsNullOrEmpty(Args))
            {
                throw new ArgumentGapException("Argumentos de comando obrigatórios.");
            }

            try
            {
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(Args);
            }
            catch (XmlException)
            {
                throw new ArgumentGapException("XML inválido.");
            }

            Arguments = new Arguments
            {
                OperadorCodigo = Match(@"(?<=<OperadorCodigo>)+(.*)\s*(?=<\/OperadorCodigo>)"),
                OperadorNome = Match(@"(?<=<OperadorNome>)+(.*)\s*(?=<\/OperadorNome>)"),
                Servidor = Match(@"(?<=<Servidor>)+(.*)\s*(?=<\/Servidor>)"),
                DSN = Match(@"(?<=<DSN>)+(.*)\s*(?=<\/DSN>)"),
                DirP = Match(@"(?<=<DirP>)+(.*)\s*(?=<\/DirP>)"),
                DirG = Match(@"(?<=<DirG>)+(.*)\s*(?=<\/DirG>)"),
                PermissaoFolha = Match(@"(?<=<PermissaoFolha>)+(.*)\s*(?=<\/PermissaoFolha>)"),
                ServidorAplicacao = Match(@"(?<=<ServidorAplicacao>)+(.*)\s*(?=<\/ServidorAplicacao>)")
            };
        }
    }
}
