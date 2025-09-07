module FSharpApi.Common.Json

open Falco
open System.Text.Json.Serialization
open Microsoft.AspNetCore.Http

let options =
    let opt = JsonFSharpOptions.FSharpLuLike().ToJsonSerializerOptions ()

    // instance.PropertyNamingPolicy <- JsonNamingPolicy.CamelCase
    opt.DefaultIgnoreCondition <- JsonIgnoreCondition.WhenWritingDefault
    opt.AllowTrailingCommas <- true
    opt.PropertyNameCaseInsensitive <- true
    opt

let options' = JsonFSharpOptions.FSharpLuLike().ToJsonSerializerOptions ()

// let opt = JsonSerializerOptions()
// opt.PropertyNamingPolicy <- JsonNamingPolicy.CamelCase
// opt.AllowTrailingCommas <- true
// opt.PropertyNameCaseInsensitive <- true
// opt

let options'' =
    JsonFSharpOptions
        .Default()
        .WithUnionInternalTag()
        .WithUnionNamedFields()
        .WithUnionTagName("type")
        .WithSkippableOptionFields()
        .ToJsonSerializerOptions ()



let asJson (object: 'a) =
    object |> Response.ofJsonOptions options''

let getJson<'a> (ctx: HttpContext) =
    Request.getJsonOptions<'a> options'' ctx
