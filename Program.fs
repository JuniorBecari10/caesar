open Extra
open Util
open Functions

[<EntryPoint>]
let main = function
    | [| "encrypt"; s; offset |] -> encrypt (convertInt offset) s
    | [| "decrypt"; s; offset |] -> decrypt (convertInt offset) s
    | [| "brute" | "bf" | "bruteforce"; s |] -> brute s
    
    | [| "h" | "help" |] -> help ()
    | [| "v" | "version" |] -> version ()

    | [||] -> usage ()
    | _ -> invalid ()
