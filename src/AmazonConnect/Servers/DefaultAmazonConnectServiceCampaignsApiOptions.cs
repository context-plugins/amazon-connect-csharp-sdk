using System;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Servers;

public class DefaultAmazonConnectServiceCampaignsApiOptions
{
    public ProductionOptions Production { get; set; } = new();

    internal UrlTemplate Resolve(ServerEnvironment environment, string path) =>
        environment switch
        {
            ServerEnvironment.Production => new UrlTemplate(
                Production.BaseUrl,
                path,
                [new ServerVariable("region", Production.Region)]),
            _ => throw new ArgumentOutOfRangeException(
                nameof(environment),
                environment,
                $"{nameof(ServerEnvironment)} holds no known value.")
        };

    public class ProductionOptions
    {
        public string BaseUrl { get; set; } = "https://connect-campaigns.{region}.amazonaws.com";
        public string Region { get; set; } = "us-east-1";
    }
}
