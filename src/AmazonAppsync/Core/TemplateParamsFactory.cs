using System;
using System.Collections.Generic;
using System.Linq;
using AmazonAppsync.Core.Models;

namespace AmazonAppsync.Core;

internal sealed class TemplateParamsFactory
{
    private readonly IReadOnlyCollection<TemplateParam> _defaultParams;

    public TemplateParamsFactory(IReadOnlyCollection<TemplateParam> defaultParams) => _defaultParams = defaultParams;

    public string Create(string subUrlPath, IReadOnlyCollection<TemplateParam> templateParams)
    {
        foreach (var (key, value) in templateParams.Concat(_defaultParams))
        {
            var replacement = string.Join(",", ParameterFlattener.Flatten(value).Select(Uri.EscapeDataString));
            subUrlPath = subUrlPath.Replace($"{{{key}}}", replacement);
        }

        return subUrlPath.TrimStart('/');
    }
}
