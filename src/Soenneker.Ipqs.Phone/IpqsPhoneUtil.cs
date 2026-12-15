using Soenneker.Ipqs.Phone.Abstract;
using Soenneker.Utils.Json;
using System.Net.Http;
using System.Threading.Tasks;
using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Soenneker.Extensions.Configuration;
using Soenneker.Ipqs.Client.Abstract;
using Soenneker.Ipqs.Phone.Dtos;
using Soenneker.Extensions.HttpClient;
using System.Threading;

namespace Soenneker.Ipqs.Phone;

/// <inheritdoc cref="IIpqsPhoneUtil" />
public sealed class IpqsPhoneUtil: IIpqsPhoneUtil
{
    private readonly IIpqsClientUtil _ipqsClientUtil;
    private readonly ILogger<IpqsPhoneUtil> _logger;

    private readonly string _apiKey;
    private const string _baseUrl = "https://www.ipqualityscore.com/api/json/phone/";

    public IpqsPhoneUtil(IIpqsClientUtil ipqsClientUtil, IConfiguration config, ILogger<IpqsPhoneUtil> logger)
    {
        _apiKey = config.GetStringStrict("Ipqs:ApiKey");
        _ipqsClientUtil = ipqsClientUtil;
        _logger = logger;
    }

    public async ValueTask<PhoneDetailsDto?> GetPhoneDetails(string number, CancellationToken cancellationToken = default)
    {
        string escapedApiKey = Uri.EscapeDataString(_apiKey);
        string escapedNumber = Uri.EscapeDataString(number);
        var url = $"{_baseUrl}{escapedApiKey}/{escapedNumber}?country[]=US";

        return await (await _ipqsClientUtil.Get(cancellationToken)).SendToType(IpqsPhoneJsonContext.Default.PhoneDetailsDto, url, _logger, cancellationToken: cancellationToken);
    }
}
