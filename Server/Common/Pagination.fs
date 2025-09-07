module FSharpApi.Common.Pagination

type PageRequest = {
    number: int
    size: int
}

module PageRequest =
    open Falco
    open Microsoft.AspNetCore.Http

    let skip page = (page.number - 1) * page.size

    let take page = page.size

    let offset page = (page.number - 1) * page.size

    let size page = page.size

    let getSkipTake page =
        let skip = skip page
        let take = take page
        (skip, take)

    let bind (ctx: HttpContext) =
        let query = Request.getQuery ctx

        {
            number = query.GetInt "page[number]"
            size = query.GetInt "page[size]"
        }

type PageResponse<'T> = {
    items: 'T list
    total: int
}

module PageResponse =
    let create items total = {
        items = items
        total = total
    }
