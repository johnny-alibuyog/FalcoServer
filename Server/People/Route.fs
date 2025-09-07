module FSharpApi.People.Route

open Falco.Routing
open FSharpApi.People.Handlers

let endpoints = [
    get "/people/{id}" GetHandler.handle
    get "/people" FindHandler.handle
    post "/people" CreateHandler.handle
    put "/people/{id}" UpdateHandler.handle
    delete "/people/{id}" DeleteHandler.handle
]
