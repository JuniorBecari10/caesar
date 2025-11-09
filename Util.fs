module Util

let convertInt num =
    try int num
    with _ ->
        eprintfn "Invalid number: %s" num
        exit 1
