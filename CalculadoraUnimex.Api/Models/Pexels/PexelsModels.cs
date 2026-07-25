/*Autor: Pablo Fecha: 25/07/2026*/
using System.Text.Json.Serialization;

namespace CalculadoraUnimex.Api.Models.Pexels;

public sealed class PexelsSearchResponse
{
    [JsonPropertyName("page")]
    public int Page { get; set; }

    [JsonPropertyName("per_page")]
    public int PerPage { get; set; }

    [JsonPropertyName("photos")]
    public List<PexelsPhoto> Photos { get; set; } = [];
}

public sealed class PexelsPhoto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("width")]
    public int Width { get; set; }

    [JsonPropertyName("height")]
    public int Height { get; set; }

    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;

    [JsonPropertyName("photographer")]
    public string Photographer { get; set; } = string.Empty;

    [JsonPropertyName("photographer_url")]
    public string PhotographerUrl { get; set; } = string.Empty;

    [JsonPropertyName("alt")]
    public string Alt { get; set; } = string.Empty;

    [JsonPropertyName("src")]
    public PexelsPhotoSources Src { get; set; } = new();
}

public sealed class PexelsPhotoSources
{
    [JsonPropertyName("original")]
    public string Original { get; set; } = string.Empty;

    [JsonPropertyName("large")]
    public string Large { get; set; } = string.Empty;

    [JsonPropertyName("large2x")]
    public string Large2X { get; set; } = string.Empty;

    [JsonPropertyName("medium")]
    public string Medium { get; set; } = string.Empty;

    [JsonPropertyName("small")]
    public string Small { get; set; } = string.Empty;

    [JsonPropertyName("portrait")]
    public string Portrait { get; set; } = string.Empty;

    [JsonPropertyName("landscape")]
    public string Landscape { get; set; } = string.Empty;

    [JsonPropertyName("tiny")]
    public string Tiny { get; set; } = string.Empty;
}