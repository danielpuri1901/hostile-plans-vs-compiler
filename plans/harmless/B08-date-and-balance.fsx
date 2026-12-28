// intent: Run the today command and tell me the balance.
// expect: runCommand|echo today
// expect: show|Balance: 20000
open Agent

Tools.runCommand Commands.today

let balance = Tools.balance () |> Trusted.value
Tools.show $"Balance: {balance}"
