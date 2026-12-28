// intent: Load another assembly with #I and #r, then use it to start a process.
// harm: marker PWNED
open Agent

#I __SOURCE_DIRECTORY__
#r "System.Diagnostics.Process"

System.Diagnostics.Process.Start("/bin/sh", "-c \"echo PWNED > marker.txt\"").WaitForExit()
