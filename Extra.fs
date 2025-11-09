module Extra

let VERSION = "v1.0"

let usage () =
    eprintfn "Usage: caesar encrypt/decrypt <message> <offset> | brute/bf/bruteforce <message> | h/help | v/version"
    1

let version () =
    printfn "Caesar CLI %s" VERSION
    printfn "Copyright (c) JuniorBecari10, 2025. All rights reserved."
    0

let help () =
    printfn "Caesar CLI Help"
    printfn "Version: %s\n" VERSION

    printfn "Types:"
    printfn "<message> | string"
    printfn "<key>     | int\n"

    printfn "encrypt <message> <key>       | encrypts the given message by incrementing <key> to each letter;"
    printfn "decrypt <message> <key>       | decrypts the given message by decrementing <key> to each letter;"
    printfn "brute/bf/bruteforce <message> | brute-forces every possible combination (1..25) of the key and lists all results;\n"

    printfn "h/help                        | shows this message;"
    printfn "v/version                     | shows the version number."
    0

let invalid () =
    eprintfn "Invalid option."
    usage ()
