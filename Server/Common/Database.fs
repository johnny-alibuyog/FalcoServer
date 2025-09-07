module FSharpApi.Common.Database

open System.Threading.Tasks
open System.Data
open Microsoft.Data.Sqlite
open Dapper
open System.Text.Json
open Json

// let conn = new SqliteConnection("Data Source=:memory:;Version=3;New=True;")
let db =
    new SqliteConnection ("Data Source=InMemorySample;Mode=Memory;Cache=Shared")

let init (initList: (IDbConnection -> Task<unit>) list) =
    Dapper.FSharp.SQLite.OptionTypes.register ()

    db.Open ()

    initList
    |> List.map (fun init -> init db)
    |> Task.WhenAll
    |> Async.AwaitTask
    |> Async.RunSynchronously
    |> ignore

type UnionTypeHandler<'T>() =
    inherit SqlMapper.TypeHandler<'T>()

    override __.SetValue(param, value) =
        param.Value <- JsonSerializer.Serialize (value, options'')
        ()

    override __.Parse(value: obj) =
        JsonSerializer.Deserialize<'T> (string value, options'')

type PrimaryKey = | PrimaryKey of int64

type PrimariyKeyTypeHandler() =
    inherit SqlMapper.TypeHandler<PrimaryKey>()

    override __.Parse(value: obj) = PrimaryKey (value |> string |> int64)

    override __.SetValue(parameter: IDbDataParameter, value: PrimaryKey) =
        let (PrimaryKey id) = unbox value
        parameter.Value <- id
