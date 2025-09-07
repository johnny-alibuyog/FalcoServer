module FSharpApi.Common.Result

type Result<'TSuccess, 'TError> =
    | Success of 'TSuccess
    | Failure of 'TError list

module Result =
    let fromOption error =
        function
        | Some value -> Success value
        | None -> Failure [ error ]

    let success value = Success value
    let failure error = Failure [ error ]

type ResultBuilder() =
    member __.Bind(m: Result<'T, 'TError>, f: 'T -> Result<'U, 'TError>) =
        match m with
        | Success value -> f value
        | Failure errors -> Failure errors

    member __.Return(value) = Success value
    member __.Zero() = Failure [ "failed" ]

let result = ResultBuilder ()

type OptionResultBuilder() =
    member __.Bind(opt, f) =
        match opt with
        | Some value -> f value
        | None -> Success None

    member __.Return(value) = Success (Some value)
    member __.ReturnFrom(result) = result
    member __.Zero() = Result.Ok None

let optionResult = OptionResultBuilder ()
