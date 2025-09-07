module FSharpApi.Common.Pagination

type PageRequest = {
    number: int
    size: int
}

module PageRequest =
    let skip page = (page.number - 1) * page.size

    let take page = page.size

    let getSkipTake page =
        let skip = skip page
        let take = take page
        (skip, take)

type PageResponse<'T> = {
    items: 'T list
    total: int
}

module PageResponse =
    let create items total = {
        items = items
        total = total
    }
