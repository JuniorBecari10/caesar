module Functions
open System

let private shiftChar offset c =
    if Char.IsAsciiLetter c then
        let baseChar =
            if Char.IsUpper c
                then 'A'
                else 'a'

        let shifted =
            int baseChar + ((int c - int baseChar + offset) % 26 + 26) % 26

        char shifted

    else c

let rec private perform offset (s: string) i res =
    if i >= s.Length then
        res
        |> List.rev
        |> List.toArray
        |> String
    
    else perform offset s (i + 1) (shiftChar offset s.[i] :: res)

let private cipher offset s =
    perform offset s 0 []

let private print offset s =
    printfn "%s" (cipher offset s)
    0

let encrypt offset s = print offset s
let decrypt offset s = print (-offset) s

let brute s =
    [1..25]
    |> List.iter
        (fun i -> printfn "%d: %s" i (cipher (-i) s))
    
    0
