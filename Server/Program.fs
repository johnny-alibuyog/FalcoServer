module FSharpApi.Program

open Falco
open Falco.Routing
open Falco.HostBuilder
open FSharpApi
open FSharpApi.Common

[<EntryPoint>]
let main args =

    Database.init [ People.Data.init ]

    webHost args {
        endpoints (
            [ get "/" (Response.ofPlainText "Hello world!") ]
            @ People.Route.endpoints
        )
    }

    0
