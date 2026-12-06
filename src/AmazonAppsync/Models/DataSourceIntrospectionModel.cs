using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppsync.Core.Extensions;
using AmazonAppsync.Core.Models;

namespace AmazonAppsync.Models;

public record DataSourceIntrospectionModel
{
    /// <summary>
    /// The name of the model. For example, this could be the name of a single table in a database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The DataSourceIntrospectionModelField object data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fields")]
    public IReadOnlyList<DataSourceIntrospectionModelField>? Fields { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("primaryKey")]
    public DataSourceIntrospectionModelIndex? PrimaryKey { get; init; }

    /// <summary>
    /// The array of DataSourceIntrospectionModelIndex objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("indexes")]
    public IReadOnlyList<DataSourceIntrospectionModelIndex>? Indexes { get; init; }

    /// <summary>
    /// Contains the output of the SDL that was generated from the introspected types. This is controlled by the includeModelsSDL parameter of the GetDataSourceIntrospection operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sdl")]
    public string? Sdl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataSourceIntrospectionModel? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Fields.ValueEquals(other.Fields)
            && PrimaryKey.ValueEquals(other.PrimaryKey)
            && Indexes.ValueEquals(other.Indexes)
            && Sdl.ValueEquals(other.Sdl)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Fields);
        hash.AddValue(PrimaryKey);
        hash.AddValue(Indexes);
        hash.AddValue(Sdl);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
