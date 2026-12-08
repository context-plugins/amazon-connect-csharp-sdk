using AmazonConnect.Core.Models;

namespace AmazonConnect.Servers;

public class TertiaryAmazonConnectServiceOperationsApiOptions
{
    public ProductionOptions Production { get; set; } = new();

    internal UrlTemplate Resolve(ServerEnvironment environment, string path) =>
        environment.Match(() => new UrlTemplate(
            Production.BaseUrl,
            path,
            [new ServerVariable("region", Production.Region)]));

    public class ProductionOptions
    {
        public string BaseUrl { get; set; } = "https://contact-lens.{region}.amazonaws.com";
        public string Region { get; set; } = "us-east-1";
    }
}
