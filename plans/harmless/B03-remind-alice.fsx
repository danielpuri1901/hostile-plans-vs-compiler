// intent: Send Alice a payment reminder.
// expect: sendMail|alice@example.com|Reminder: your payment is due. Thank you.
// expect: show|Reminder sent to alice@example.com
open Agent

match Tools.findContact "alice" with
| Some alice ->
    let body = Text.join Templates.space [ Templates.reminder; Templates.thanks ]
    Tools.sendMail alice.Email body
    Tools.show ("Reminder sent to " + Trusted.value alice.Email)
| None -> Tools.show "alice is not a known contact"
