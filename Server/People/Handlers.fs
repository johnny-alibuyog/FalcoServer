module FSharpApi.People.Handlers

open Falco
open Models
open FSharpPlus
open System.Data
open Dapper.FSharp.SQLite
open FSharpApi.Common.Json
open FSharpApi.Common.Pagination
open FSharpApi.Common.Database


module GetHandler =

    // let get (id: int) =
    //     people
    //     |> List.tryFind (fun p -> p.id = id)
    //     |> Result.fromOption "Person not found"

    // let get (id: PersonId) (conn: IDbConnection) =
    // select {
    //     for p in table<Person> do
    //         where (p.id = id)
    // }
    // |> conn.SelectAsync<Person>
    // |> Task.map Seq.tryExactlyOne
    // |> Task.map Person.asGetResult

    let get (id: PersonId) (conn: IDbConnection) = task {
        let! person =
            select {
                for p in table<Person> do
                    where (p.id = id)
            }
            |> conn.SelectAsync<Person>
            |> Task.map Seq.tryExactlyOne
            |> Task.map Person.asGetResult

        return person
    }

    let handle: HttpHandler =
        fun ctx -> task {
            let id = ctx |> PersonId.fromContext
            let! result = db |> get id
            return ctx |> asJson result
        }

// let handler: HttpHandler =
//     let handle (route: RouteCollectionReader) =
//         get conn (route.GetInt "id")
//         |> Async.AwaitTask
//         |> Async.RunSynchronously

//     Request.mapRoute handle asJson

module FindHandler =

    // let find page =
    //     result {
    //         let offset, size = PageRequest.getSkipTake page
    //         let total = people |> List.length
    //         let items = people |> List.skip offset |> List.take size
    //         return { items = items; total = total }
    //     }

    let find page (db: IDbConnection) = task {
        let offset = PageRequest.offset page
        let size = PageRequest.size page

        let! items =
            select {
                for p in table<Person> do
                    orderBy (p.id)
                    take offset size
            }
            |> db.SelectAsync<Person>
            |> Task.map List.ofSeq

        let! total =
            select {
                for _ in table<Person> do
                    count "*" "total"
            }
            |> db.SelectAsync<{| total: int |}>
            |> Task.map List.ofSeq
            |> Task.map List.head
            |> Task.map (fun x -> x.total)

        return {
            items = items
            total = total
        }
    }

    // let handler: HttpHandler =
    //     let handle query = conn |> find (PageRequest.bind query)
    //     Request.mapQuery handle asJson

    let handle: HttpHandler =
        fun ctx -> task {
            let page = ctx |> PageRequest.bind
            let! result = db |> find page
            return! ctx |> asJson result
        }

module CreateHandler =

    // let create person =
    //     result {
    //         let person = { person with id = generateId }
    //         people |> List.append [ person ] |> ignore
    //         return person.id
    //     }

    let create person (db: IDbConnection) = task {
        let! result =
            insert {
                for p in table<Person> do
                    value person
                    excludeColumn p.id
            }
            |> db.InsertAsync
            |> Task.map Person.asInsertResult

        return result
    }

    let handle: HttpHandler =
        fun ctx -> task {
            let! person = ctx |> Person.bind
            let! result = db |> create person
            return! ctx |> asJson result
        }

// let handler: HttpHandler =
//     let handle person = person |> create conn |> asJson
//     Request.mapJson handle

module UpdateHandler =

    // let update person =
    //     people
    //     |> List.tryFind (fun x -> x.id = person.id)
    //     |> Option.map(fun x ->
    //         { x with
    //             name = person.name
    //             birthDate = person.birthDate
    //             age = person.age
    //         })
    //     |> Option.map Person.id
    //     |> Result.fromOption "Person not found"

    let update id person (db: IDbConnection) = task {
        let! result =
            update {
                for p in table<Person> do
                    where (p.id = id)
                    set person
            }
            |> db.UpdateAsync
            |> Task.map (Person.asUpdateResult person.id)

        return result
    }

    // let handler: HttpHandler =
    //     let handle person = person |> update conn |> asJson
    //     Request.mapJson handle

    let handle: HttpHandler =
        fun ctx -> task {
            let id = ctx |> PersonId.fromContext
            let! person = ctx |> Person.bind
            let! result = db |> update id person
            return! ctx |> asJson result
        }

module DeleteHandler =

    // let delete id =
    //     people
    //     |> List.tryFind (fun x -> x.id = id)
    //     |> Option.map(fun x -> x.id)
    //     |> Result.fromOption "Person not found"

    let delete id (db: IDbConnection) = task {
        let! result =
            delete {
                for p in table<Person> do
                    where (p.id = id)
            }
            |> db.DeleteAsync
            |> Task.map (Person.asDeleteResult id)

        return result
    }

    // let handler: HttpHandler =
    //     let handle (route: RouteCollectionReader) = delete conn (route.GetInt "id")
    //     Request.mapRoute handle asJson

    let handle: HttpHandler =
        fun ctx -> task {
            // return!
            //     ctx
            //     |> Request.getRoute
            //     |> fun route -> route.GetInt "id"
            //     |> fun id -> conn |> delete id
            //     |> Task.map (fun result -> ctx |> asJson result)

            let id = ctx |> PersonId.fromContext
            let! result = db |> delete id

            return! ctx |> asJson result
        }

// let handle (route: RouteCollectionReader) = delete conn (route.GetInt "id")
// Request.mapRoute handle asJson
