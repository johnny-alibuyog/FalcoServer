module FSharpApi.People.Models

open System
open Dapper
open Falco
open FSharpApi.Common.Json
open FSharpApi.Common.Result
open Microsoft.AspNetCore.Http

type Gender =
    | Male
    | Female
    | Others of value: string
    | Unspecified

type PersonId = private | PersonId of int64

module PersonId =
    let create id = PersonId id

    let fromContext (ctx: HttpContext) =
        let route = Request.getRoute ctx
        route.GetInt64 "id" |> PersonId

type PersonIdTypeHandler() =
    inherit SqlMapper.TypeHandler<PersonId>()

    override __.SetValue(parameter, value) =
        let (PersonId id) = value
        parameter.Value <- id

    override __.Parse(value) =
        match box value with
        | :? int64 as id -> PersonId id
        | _ -> raise <| ArgumentException ("Invalid person id", "value")

[<CLIMutable>]
type Person = {
    id: PersonId
    name: string
    birthDate: DateTime
    age: int option
    gender: Gender
}

module Person =
    let bind (ctx: HttpContext) = getJson<Person> ctx

    let asGetResult person =
        match person with
        | Some _ -> Success person
        | None -> Failure [ "Person not found" ]

    let asDeleteResult id affectedItems =
        match affectedItems with
        | 1 -> Success id
        | _ -> Failure [ $"Unable to delete person {id}" ]

    let asUpdateResult id affectedItems =
        match affectedItems with
        | 1 -> Success id
        | _ -> Failure [ $"Unable to update person {id}" ]

    let asInsertResult id =
        match id with
        | 1 -> Success id
        | _ -> Failure [ $"Unable to insert person {id}" ]
