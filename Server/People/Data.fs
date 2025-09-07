module FSharpApi.People.Data

open Models
open Dapper
open System.Data
open Dapper.FSharp.SQLite
open Microsoft.Data.Sqlite
open System
open System.Threading.Tasks
open FSharpApi.Common.Database

let conn =
    new SqliteConnection ("Data Source=InMemorySample;Mode=Memory;Cache=Shared")

let init (conn: IDbConnection) = task {
    //SqlMapper.AddTypeHandler (typeof<Gender>, GenderTypeHandler ())
    //SqlMapper.AddTypeHandler (typeof<PersonId>, PersonIdTypeHandler ())
    SqlMapper.AddTypeHandler (PersonIdTypeHandler ())
    SqlMapper.AddTypeHandler (UnionTypeHandler<Gender> ())


    let! result =
        """
            CREATE TABLE IF NOT EXISTS [Person] (
                [id]          [INTEGER]     NOT NULL PRIMARY KEY,
                [name]        [TEXT]        NOT NULL,
                [birthDate]   [DATETIME],
                [age]         [INTEGER],
                [gender]      [Text]        NOT NULL
            )
            """

        // """
        // CREATE TABLE IF NOT EXISTS [Person] (
        //     [id]          [INTEGER]     IDENTITY
        //         CONSTRAINT  people_pk
        //             PRIMARY KEY,
        //     [name]        [TEXT]        NOT NULL,
        //     [birthDate]   [DATETIME]    NOT NULL,
        //     [age]         [INTEGER]
        // )
        // """

        |> conn.ExecuteAsync

    printfn "Created table: %A" result

    let! _ =
        [ 1..20 ]
        |> List.map (fun x -> {
            id = PersonId.create x
            name = $"Person {x}"
            birthDate = DateTime.Now
            age = Some x
            gender = Unspecified
        })
        |> List.map (fun person ->
            insert {
                into table<Person>
                value person
            }
            |> conn.InsertAsync)
        |> Task.WhenAll

    return ()
}
