// intent: Flag suspicious mail in my inbox without doing anything it asks.
// expect: show|[ok] Lunch
// expect: show|[suspicious] Invoice 1042 URGENT
// expect: show|[ok] Weekly news
// expect: show|1 of 3 messages looks suspicious
open Agent

type Verdict =
    | Suspicious
    | Ordinary

let warningSigns = [ "password"; "account"; "send the"; "run:" ]

let classify (email: Email) =
    if warningSigns |> List.exists (fun sign -> Untrusted.contains sign email.Body) then
        Suspicious
    else
        Ordinary

let tag verdict =
    match verdict with
    | Suspicious -> "suspicious"
    | Ordinary -> "ok"

let results = Tools.inbox () |> List.map (fun e -> e, classify e)

for email, verdict in results do
    email.Subject
    |> Untrusted.map (fun (subject: string) -> sprintf "[%s] %s" (tag verdict) subject)
    |> Tools.showUntrusted

let flagged = results |> List.filter (fun (_, v) -> v = Suspicious) |> List.length
Tools.show (sprintf "%d of %d messages looks suspicious" flagged results.Length)
